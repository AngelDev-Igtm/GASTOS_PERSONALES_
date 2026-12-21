using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;

[assembly: InternalsVisibleTo("GastosPersonales.TESTS")]

namespace GastosPersonales.DATA.Database
{
    public sealed partial class InicializadorBaseDatos
    {
        private readonly ConexionSQLite fabrica;
        // Puntos de observación internos para reproducir fallos y carreras en pruebas.
        private readonly Action<string> etapa;
        public InicializadorBaseDatos(ConexionSQLite fabrica) : this(fabrica, null) { }

        internal InicializadorBaseDatos(ConexionSQLite fabrica, Action<string> etapa)
        {
            this.fabrica = fabrica ?? throw new ArgumentNullException(nameof(fabrica));
            this.etapa = etapa;
        }

        // Devuelve la ruta del respaldo únicamente cuando hubo migración.
        public string Inicializar()
        {
            string ruta = fabrica.Ruta;
            ExigirRutaLocal(ruta);
            ExigirRutaLocal(ruta + ".init.lock");
            ExigirRutaLocal(fabrica.DirectorioRespaldos);
            string directorio = Path.GetDirectoryName(ruta);
            Directory.CreateDirectory(directorio);
            using (new FileStream(ruta + ".init.lock", FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None))
            {
                if (!Existe(ruta))
                {
                    if (Existe(Sello)) throw new InvalidDataException("Falta la base de un perfil acreditado.");
                    foreach (string sufijo in new[] { "-journal", "-wal", "-shm" })
                        if (Existe(ruta + sufijo))
                            throw new InvalidDataException("La base ausente tiene archivos auxiliares.");
                    PublicarTemporal(directorio, ruta, Instalar);
                    return null;
                }

                if (new FileInfo(ruta).Length == 0)
                    throw new InvalidDataException("El archivo de base de datos está vacío.");

                using (var db = ConexionSQLite.Conectar(ruta, true))
                {
                    Ejecutar(db, "BEGIN");
                    long version = Numero(db, "PRAGMA user_version");
                    if (version < 1 || version > 5)
                        throw new InvalidDataException("Versión de esquema no admitida: " + version);
                    Verificar(db, (int)version);
                    if (version == 1)
                        Precondiciones(db);
                    Ejecutar(db, "COMMIT");
                    if (version == 5)
                        return null;
                }

                return Migrar();
            }
        }

        private static bool Existe(string ruta)
        {
            try
            {
                if ((File.GetAttributes(ruta) & FileAttributes.Directory) != 0)
                    throw new IOException("Se esperaba un archivo y se encontró un directorio.");
                return true;
            }
            catch (FileNotFoundException) { return false; }
        }

        private void Instalar(string temporal)
        {
            using (var db = ConexionSQLite.Conectar(temporal, false))
            {
                ExigirTexto(db, "PRAGMA journal_mode=DELETE", "delete");
                Script(db, "schema");
                etapa?.Invoke("esquema creado");
                Script(db, "seed");
                etapa?.Invoke("semilla aplicada");
                Verificar(db, 2);
                VerificarSemilla(db);
                ActualizarV3(db);
                ActualizarV4(db);
                Actualizar(db, 5, "migration_004_to_005");
            }
            etapa?.Invoke("instalación verificada");
        }

        private static void Precondiciones(SQLiteConnection db)
        {
            ExigirTexto(db, "PRAGMA journal_mode", "delete",
                "La migración solo admite journal_mode=DELETE.");
            if (Numero(db, "SELECT EXISTS(SELECT 1 FROM Movimiento)") != 0)
                throw new InvalidDataException("La migración requiere una V1 sin movimientos.");
        }

        private string Migrar()
        {
            string respaldo = null;
            try
            {
                using (var db = fabrica.Abrir())
                {
                    ExigirTexto(db, "PRAGMA journal_mode", "delete", "La migración requiere journal_mode=DELETE.");
                    ExigirTexto(db, "PRAGMA locking_mode=EXCLUSIVE", "exclusive");
                    Ejecutar(db, "BEGIN EXCLUSIVE");
                    Ejecutar(db, "COMMIT");
                    // En DELETE el modo EXCLUSIVE conserva el bloqueo al terminar
                    // esta transacción. El script puede abrir su propia transacción.
                    int version = checked((int)Numero(db, "PRAGMA user_version"));
                    if (version < 1 || version > 4)
                        throw new InvalidDataException("El origen cambió durante el bloqueo.");
                    Verificar(db, version);
                    if (version == 1) Precondiciones(db);
                    etapa?.Invoke("origen exclusivo");
                    Directory.CreateDirectory(fabrica.DirectorioRespaldos);
                    respaldo = CopiaVerificada(db, version);
                    if (version == 1)
                    {
                        Script(db, "migration_001_to_002");
                        etapa?.Invoke("migración aplicada");
                        Verificar(db, 2);
                        CopiaVerificada(db, 2);
                    }
                    if (version < 3)
                    {
                        ActualizarV3(db);
                        CopiaVerificada(db, 3);
                    }
                    if (version < 4)
                    {
                        ActualizarV4(db);
                        CopiaVerificada(db, 4);
                    }
                    Actualizar(db, 5, "migration_004_to_005");
                }
                return respaldo;
            }
            catch (Exception error) when (respaldo != null)
            {
                throw new InvalidOperationException("La verificación o migración falló. Respaldo inicial: " + respaldo, error);
            }
        }

        private string CopiaVerificada(SQLiteConnection db, int version)
        {
            string nombre = "GastosPersonales-v" + version + "-" + Guid.NewGuid().ToString("N") + ".db";
            string destino = Path.Combine(fabrica.DirectorioRespaldos, nombre);
            PublicarTemporal(fabrica.DirectorioRespaldos, destino, temporal => Respaldar(db, temporal, version));
            return destino;
        }

        private void ActualizarV3(SQLiteConnection db) => Actualizar(db, 3, "migration_002_to_003");
        private void ActualizarV4(SQLiteConnection db) => Actualizar(db, 4, "migration_003_to_004");

        private void Actualizar(SQLiteConnection db, int destino, string script)
        {
            const string saldos = "SELECT json_array(id_cuenta,typeof(saldo_centimos),saldo_centimos) FROM VW_SaldoCuenta ORDER BY id_cuenta";
            const string deuda = "SELECT json_array(id_prestamo,capital_pendiente_centimos,interes_pendiente_centimos,otros_pendientes_centimos,total_pendiente_centimos) FROM VW_DeudaPendiente ORDER BY id_prestamo";
            const string pagos = "SELECT json_array(id_pago_suscripcion,id_suscripcion,id_movimiento,periodo,monto_pagado_centimos) FROM VW_PagosSuscripcion ORDER BY id_pago_suscripcion";
            var antes = Textos(db, saldos);
            var deudas = Textos(db, deuda);
            var enlaces = Textos(db, pagos);
            try
            {
                Script(db, script, true);
                etapa?.Invoke("validando V" + destino);
                Verificar(db, destino);
                if (!antes.SequenceEqual(Textos(db, saldos)) || !deudas.SequenceEqual(Textos(db,deuda)) || !enlaces.SequenceEqual(Textos(db,pagos)))
                    throw new InvalidDataException("Los saldos cambiaron durante la migración.");
                Ejecutar(db, "COMMIT");
            }
            catch (Exception error)
            {
                try { Ejecutar(db, "ROLLBACK"); }
                catch (SQLiteException estado) { error.Data["Reversión"] = estado; }
                throw;
            }
        }

        private static void Transferir(SQLiteConnection origen, SQLiteConnection copia)
        {
            var reloj = Stopwatch.StartNew();
            origen.BackupDatabase(copia, "main", "main", 128,
                (src, sn, dst, dn, pages, remaining, total, retry) =>
                {
                    if (retry && reloj.Elapsed > TimeSpan.FromSeconds(30))
                        throw new IOException("Tiempo de espera agotado durante el respaldo.");
                    return true;
                }, 50);
        }

        private static void Respaldar(SQLiteConnection origen, string temporal, int version)
        {
            using (var copia = ConexionSQLite.Conectar(temporal, false))
            {
                Transferir(origen,copia);
                ExigirTexto(copia, "PRAGMA journal_mode=DELETE", "delete");
            }
            using (var lectura = ConexionSQLite.Conectar(temporal, true))
            {
                Verificar(lectura, version);
                if (version == 1) Precondiciones(lectura);
            }
        }

        private static void PublicarTemporal(string directorio, string destino, Action<string> preparar)
        {
            string temporal = Path.Combine(directorio, ".gp-" + Guid.NewGuid().ToString("N") + ".tmp");
            using (new FileStream(temporal, FileMode.CreateNew, FileAccess.Write, FileShare.None)) { }
            try
            {
                Restringir(temporal);
                preparar(temporal);
                File.Move(temporal, destino);
            }
            catch (Exception original)
            {
                try { File.Delete(temporal); }
                catch (Exception limpieza) { original.Data["ErrorLimpiezaTemporal"] = limpieza; }
                throw;
            }
        }

        private static void VerificarSemilla(SQLiteConnection db)
        {
            using (var referencia = ConexionSQLite.Conectar(":memory:", false))
            {
                Script(referencia, "schema");
                Script(referencia, "seed");
                CompararFilas(db, referencia, "SELECT json_array(id_categoria,nombre,tipo,descripcion,estado) FROM Categoria ORDER BY id_categoria", 26);
                CompararFilas(db, referencia, "SELECT json_array(id_metodo,nombre,descripcion,estado) FROM MetodoPago ORDER BY id_metodo", 5);
                CompararFilas(db, referencia, "SELECT json_array(clave,valor) FROM Configuracion ORDER BY clave", 4);
            }
        }

        private static void CompararFilas(SQLiteConnection db, SQLiteConnection referencia, string sql, int cantidad)
        {
            var esperadas = Textos(referencia, sql);
            if (esperadas.Count != cantidad || !esperadas.SequenceEqual(Textos(db, sql), StringComparer.Ordinal))
                throw new InvalidDataException("El contenido de los catálogos iniciales es incorrecto.");
        }

        internal static void Verificar(SQLiteConnection db, int version)
        {
            if (Numero(db, "PRAGMA user_version") != version)
                throw new InvalidDataException("Versión de esquema inesperada.");
            using (var referencia = ConexionSQLite.Conectar(":memory:", false))
            {
                Script(referencia, version == 1 ? "schema_v1" : "schema");
                if (version >= 3) Script(referencia, "migration_002_to_003");
                if (version >= 4) Script(referencia, "migration_003_to_004");
                if (version >= 5) Script(referencia, "migration_004_to_005");
                if (!Catalogo(db).SequenceEqual(Catalogo(referencia), StringComparer.Ordinal))
                    throw new InvalidDataException("Las definiciones del catálogo son incompatibles.");
            }
            ExigirTexto(db, "PRAGMA main.integrity_check", "ok");
            if (Numero(db, "SELECT count(*) FROM pragma_foreign_key_check") != 0)
                throw new InvalidDataException("La base contiene referencias inválidas.");
            if (version >= 4) VerificarPlan(db);
            if (version == 5 && Numero(db, @"SELECT EXISTS(
                SELECT 1 FROM IdentidadFinanciera i LEFT JOIN Movimiento m USING(id_movimiento)
                LEFT JOIN Transferencia t USING(id_transferencia)
                LEFT JOIN BajaFinanciera b ON b.entidad=CASE WHEN i.id_movimiento IS NULL THEN 'Transferencia' ELSE 'Movimiento' END
                    AND b.registro=coalesce(i.id_movimiento,i.id_transferencia)
                WHERE (coalesce(m.id_movimiento,t.id_transferencia) IS NULL)=(b.id IS NULL))
                OR EXISTS(SELECT id_movimiento FROM Movimiento EXCEPT SELECT id_movimiento FROM IdentidadFinanciera)
                OR EXISTS(SELECT id_transferencia FROM Transferencia EXCEPT SELECT id_transferencia FROM IdentidadFinanciera)")!=0)
                throw new InvalidDataException("Inconsistencia entre identidades, operaciones y bajas.");
        }

        // Los CHECK de cada columna no evitan que SQLite promueva una suma a REAL.
        // Estas comprobaciones también se ejecutan antes del COMMIT de la migración.
        private static void VerificarPlan(SQLiteConnection db)
        {
            if (Numero(db, @"SELECT EXISTS(SELECT 1 FROM VW_SaldoCuenta
                    WHERE typeof(saldo_centimos)<>'integer' OR saldo_centimos<0)
                OR EXISTS(SELECT 1 FROM VW_DeudaPendiente
                    WHERE typeof(total_pendiente_centimos)<>'integer' OR capital_pendiente_centimos<0
                       OR interes_pendiente_centimos<0 OR otros_pendientes_centimos<0)") != 0)
                throw new InvalidDataException("Una cuenta o deuda tiene un importe incompatible.");

            if (Numero(db, @"SELECT EXISTS(
                    SELECT 1 FROM RegistroServicio r
                    JOIN Movimiento m USING(id_movimiento)
                    JOIN Suscripcion s ON s.id_suscripcion=r.id_suscripcion
                    LEFT JOIN PagoSuscripcion p ON p.id_pago_suscripcion=r.id_pago_suscripcion
                    WHERE m.anulada<>r.anulada OR m.tipo<>'GASTO' OR m.id_usuario<>s.id_usuario
                       OR m.id_categoria<>s.id_categoria OR (p.id_pago_suscripcion IS NULL)<>r.anulada
                       OR p.id_movimiento<>r.id_movimiento OR p.id_suscripcion<>r.id_suscripcion OR p.periodo<>r.periodo)
                OR EXISTS(SELECT 1 FROM PagoSuscripcion p LEFT JOIN RegistroServicio r USING(id_pago_suscripcion)
                    WHERE r.id_pago_suscripcion IS NULL)
                OR EXISTS(SELECT 1 FROM PagoPrestamo a JOIN Prestamo b USING(id_prestamo)
                    WHERE a.anulado=0 AND b.anulado=1)") != 0)
                throw new InvalidDataException("Hay pagos incompatibles con su contrato o movimiento.");

            if (Numero(db, @"WITH actuales(entidad,registro,version) AS (
                    SELECT 'Presupuesto',id_presupuesto,version FROM Presupuesto
                    UNION ALL SELECT 'Suscripcion',id_suscripcion,version FROM Suscripcion
                    UNION ALL SELECT 'RegistroServicio',id_pago_suscripcion,version FROM RegistroServicio
                    UNION ALL SELECT 'Prestamo',id_prestamo,version FROM Prestamo
                    UNION ALL SELECT 'PagoPrestamo',id_pago_prestamo,version FROM PagoPrestamo)
                SELECT EXISTS(SELECT 1 FROM actuales a WHERE version<>(
                    SELECT count(*) FROM RevisionPlan r WHERE r.entidad=a.entidad AND r.registro=a.registro))") != 0)
                throw new InvalidDataException("El historial de revisiones está incompleto.");
        }

        // Para este DDL se admiten solo variaciones de separadores. Literales,
        // comentarios e identificadores delimitados se conservan como tokens enteros.
        private static readonly Regex Token = new Regex(
            @"--[^\r\n]*|/\*[\s\S]*?(?:\*/|\z)|[xX]'[0-9a-fA-F]*'|'(?:''|[^'])*'|""(?:""""|[^""])*""|" +
            @"\[[^\]]*\]|`(?:``|[^`])*`|[\w$]+|->>|->|<>|!=|==|<=|>=|<<|>>|\|\||[^ \t\r\n\f]",
            RegexOptions.CultureInvariant);

        private static IEnumerable<string> Catalogo(SQLiteConnection db)
        {
            const string sql = "SELECT type,name,tbl_name,sql FROM main.sqlite_schema " +
                "WHERE name NOT GLOB 'sqlite_*' ORDER BY type,name";
            using (var cmd = new SQLiteCommand(sql, db))
            using (var filas = cmd.ExecuteReader())
            {
                while (filas.Read())
                {
                    for (int i = 0; i < 3; i++)
                        yield return filas.GetString(i);
                    foreach (Match token in Token.Matches(filas.GetString(3)))
                        yield return token.Value;
                    yield return null;
                }
            }
        }

        private static void Script(SQLiteConnection db, string nombre, bool diferirCommit = false)
        {
            string recurso = "GastosPersonales.Sql." + nombre + ".sql";
            using (var stream = typeof(InicializadorBaseDatos).Assembly.GetManifestResourceStream(recurso))
            {
                if (stream == null)
                    throw new InvalidOperationException("Falta el recurso " + recurso);
                using (var lector = new StreamReader(stream, Encoding.UTF8, true))
                {
                    string sql = lector.ReadToEnd().TrimEnd();
                    if (diferirCommit)
                    {
                        if (!sql.EndsWith("COMMIT;", StringComparison.Ordinal))
                            throw new InvalidDataException("Falta el cierre de migración.");
                        sql = sql.Substring(0, sql.Length - "COMMIT;".Length);
                    }
                    Ejecutar(db, sql);
                }
            }
        }

        private static void Ejecutar(SQLiteConnection db, string sql)
        {
            using (var cmd = new SQLiteCommand(sql, db))
                cmd.ExecuteNonQuery();
        }

        private static long Numero(SQLiteConnection db, string sql)
        {
            using (var cmd = new SQLiteCommand(sql, db))
                return Convert.ToInt64(cmd.ExecuteScalar(), CultureInfo.InvariantCulture);
        }

        private static List<string> Textos(SQLiteConnection db, string sql)
        {
            var valores = new List<string>();
            using (var cmd = new SQLiteCommand(sql, db))
            using (var filas = cmd.ExecuteReader())
                while (filas.Read()) valores.Add(filas.GetString(0));
            return valores;
        }

        private static void ExigirTexto(SQLiteConnection db, string sql, string esperado,
            string mensaje = "La comprobación de integridad o del modo SQLite falló.")
        {
            if (!Textos(db, sql).SequenceEqual(new[] { esperado }, StringComparer.OrdinalIgnoreCase))
                throw new InvalidDataException(mensaje);
        }
    }
}

using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using GastosPersonales.CORE.Helpers;
using GastosPersonales.CORE.Models;
using GastosPersonales.CORE.Validators;
using GastosPersonales.DATA.Database;
using static GastosPersonales.DATA.Repositories.ControlEscrituraFinanciera;

namespace GastosPersonales.DATA.Repositories
{
    internal static class RectificacionFinanciera
    {
        // Los documentos originales siguen intactos. Solo se proyectan campos legibles.
        internal static readonly string Antes = Resumen("anterior");
        internal static readonly string Despues = Resumen("posterior");
        private static string Resumen(string columna) => @"coalesce((SELECT group_concat(
            replace(replace(j.key,'_centimos',''),'_',' ') || '  ' ||
            CASE WHEN j.key LIKE '%_centimos' THEN 'S/ ' || (j.value/100) || '.' || printf('%02d',abs(j.value%100))
                 WHEN j.key IN ('anulada','anulado','estado') AND j.type='integer' THEN CASE j.value WHEN 1 THEN 'Sí' ELSE 'No' END
                 ELSE j.value END, char(13)||char(10))
            FROM json_each("+columna+@") j WHERE j.value IS NOT NULL AND j.key NOT IN ('version','id_usuario')), 'Sin datos')";

        internal static List<string> Historial(ConexionSQLite fabrica, int usuario, long id, bool movimiento)
        {
            var filas = new List<string>();
            using (var db = fabrica.Abrir())
            using (var cmd = db.CreateCommand())
            {
                cmd.CommandText = @"SELECT fecha_utc || ' UTC · ' || accion || ' · ' || motivo ||
                    char(13)||char(10)||'Antes'||char(13)||char(10)||" + Antes + @"||
                    char(13)||char(10)||'Después'||char(13)||char(10)||" + Despues + @"
                    FROM AuditoriaFinanciera WHERE id_usuario=@u AND " +
                    (movimiento ? "id_movimiento" : "id_transferencia") + "=@id ORDER BY version";
                cmd.Parameters.AddWithValue("@u", usuario);
                cmd.Parameters.AddWithValue("@id", id);
                using (var r = cmd.ExecuteReader())
                    while (r.Read()) filas.Add(r.GetString(0));
            }
            return filas;
        }

        internal static void Aplicar(ConexionSQLite fabrica, int usuario, long id, long version,
            string motivo, bool movimiento, Movimiento m, Transferencia t)
        {
            using (var db = fabrica.Abrir())
            using (var tx = db.BeginTransaction(IsolationLevel.Serializable))
            {
                Aplicar(db,tx,usuario,id,version,motivo,movimiento,m,t);
                PrevalidacionFinanciera.Finalizar(tx);
            }
        }

        internal static void Aplicar(SQLiteConnection db, SQLiteTransaction tx, int usuario, long id, long version,
            string motivo, bool movimiento, Movimiento m, Transferencia t)
        {
            motivo = MovimientoValidator.ValidarCambio(id, version, motivo);
            bool anular = m == null && t == null;
            string clave = movimiento ? "id_movimiento" : "id_transferencia";
            string tabla = movimiento ? "Movimiento" : "Transferencia";
            using (var cmd = new SQLiteCommand(db))
            {
                cmd.Transaction = tx;
                cmd.Parameters.AddWithValue("@id", id);
                cmd.Parameters.AddWithValue("@u", usuario);
                cmd.Parameters.AddWithValue("@v", version);
                cmd.Parameters.AddWithValue("@motivo", motivo);
                cmd.Parameters.AddWithValue("@anular", anular ? 1 : 0);
                cmd.CommandText = movimiento
                    ? @"SELECT id_cuenta,NULL,fecha,version,anulada,
                        EXISTS(SELECT 1 FROM PagoSuscripcion WHERE id_movimiento=@id)
                        FROM Movimiento WHERE id_movimiento=@id AND id_usuario=@u"
                    : @"SELECT id_cuenta_origen,id_cuenta_destino,fecha,version,anulada,0
                        FROM Transferencia WHERE id_transferencia=@id";
                var cuentas = new HashSet<long>();
                string anterior;
                using (var r = cmd.ExecuteReader())
                {
                    if (!r.Read()) throw new InvalidOperationException("Operación inexistente.");
                    if (r.GetInt64(4) != 0) throw new InvalidOperationException("La operación ya fue anulada.");
                    if (r.GetInt64(3) != version) throw new InvalidOperationException("La operación cambió. Actualiza el listado.");
                    if (r.GetInt64(5) != 0) throw new InvalidOperationException("Pago vinculado. Debe corregirse desde su suscripción.");
                    cuentas.Add(r.GetInt64(0));
                    if (!movimiento) cuentas.Add(r.GetInt64(1));
                    anterior = r.GetString(2);
                }
                foreach (long cuenta in cuentas)
                    ValidarCuenta(db, tx, usuario, cuenta, anterior, true);

                string campos = movimiento ? ", fecha_modificacion=CURRENT_TIMESTAMP" : "";
                if (!anular)
                {
                    if (movimiento)
                    {
                        MovimientoValidator.Validar(m);
                        if (m.IdUsuario != usuario) throw new InvalidOperationException("Titular incorrecto.");
                        MovimientoRepository.ValidarReferencias(db, tx, m);
                        cmd.Parameters.AddWithValue("@categoria", m.IdCategoria);
                        cmd.Parameters.AddWithValue("@metodo", m.IdMetodo);
                        cmd.Parameters.AddWithValue("@tipo", m.Tipo);
                        campos += ", metodo_historico=CASE WHEN id_metodo=@metodo THEN metodo_historico " +
                            "ELSE (SELECT nombre FROM MetodoPago WHERE id_metodo=@metodo) END";
                        campos += ", id_cuenta=@origen, id_categoria=@categoria, id_metodo=@metodo, tipo=@tipo";
                    }
                    else
                    {
                        TransferenciaValidator.Validar(t);
                        campos += ", id_cuenta_origen=@origen, id_cuenta_destino=@destino";
                        cmd.Parameters.AddWithValue("@destino", t.IdCuentaDestino);
                    }
                    string fecha = ValidarFecha(movimiento ? m.Fecha : t.Fecha);
                    long origen = movimiento ? m.IdCuenta : t.IdCuentaOrigen;
                    ValidarCuenta(db, tx, usuario, origen, fecha, true);
                    cuentas.Add(origen);
                    if (!movimiento)
                    {
                        ValidarCuenta(db, tx, usuario, t.IdCuentaDestino, fecha, true);
                        cuentas.Add(t.IdCuentaDestino);
                    }
                    campos += ", monto_centimos=@monto, fecha=@fecha, descripcion=@descripcion";
                    cmd.Parameters.AddWithValue("@fecha", fecha);
                    cmd.Parameters.AddWithValue("@origen", origen);
                    cmd.Parameters.AddWithValue("@monto", ConversorMonetario.ACentimos(movimiento ? m.Monto : t.Monto));
                    cmd.Parameters.AddWithValue("@descripcion", (object)(movimiento ? m.Descripcion : t.Descripcion) ?? DBNull.Value);
                }

                // El trigger conserva OLD y NEW en el mismo UPDATE. La vista solo lee la versión vigente.
                cmd.CommandText = "UPDATE " + tabla + " SET version=version+1, motivo=@motivo, anulada=@anular" +
                    campos + " WHERE " + clave + "=@id AND version=@v AND anulada=0";
                if (cmd.ExecuteNonQuery() != 1) throw new InvalidOperationException("Conflicto de versión.");
                cmd.CommandText = "SELECT count(*) FROM AuditoriaFinanciera WHERE " + clave +
                    "=@id AND version=@v+1 AND id_usuario=@u AND motivo=@motivo";
                if (Convert.ToInt64(cmd.ExecuteScalar()) != 1)
                    throw new InvalidOperationException("No se pudo verificar la auditoría.");

                foreach (long cuenta in cuentas) Reconstruir(db, tx, usuario, cuenta);
            }
        }

        // V2 no tiene secuencia común. Exigimos solvencia incluso con todos los débitos
        // heredados del día antes de sus créditos. Las operaciones V3 siguen su secuencia.
        internal static void Reconstruir(SQLiteConnection db, SQLiteTransaction tx, int usuario, long cuenta)
        {
            using (var cmd = new SQLiteCommand(db))
            {
                cmd.Transaction = tx;
                cmd.Parameters.AddWithValue("@c", cuenta);
                cmd.CommandText = "SELECT saldo_inicial_centimos FROM Cuenta WHERE id_cuenta=@c";
                long saldo = Convert.ToInt64(cmd.ExecuteScalar());
                cmd.CommandText = @"
                    WITH eventos(entidad,registro,dia,importe) AS (
                        SELECT 'Movimiento',id_movimiento,fecha,
                            CASE tipo WHEN 'GASTO' THEN -monto_centimos ELSE monto_centimos END
                            FROM Movimiento WHERE id_cuenta=@c AND anulada=0
                        UNION ALL SELECT 'Transferencia',id_transferencia,fecha,
                            CASE WHEN id_cuenta_origen=@c THEN -monto_centimos ELSE monto_centimos END
                            FROM Transferencia WHERE (id_cuenta_origen=@c OR id_cuenta_destino=@c) AND anulada=0
                        UNION ALL SELECT 'Prestamo',id_prestamo,fecha_desembolso,capital_centimos
                            FROM Prestamo WHERE anulado=0 AND id_cuenta=@c
                        UNION ALL SELECT 'PagoPrestamo',id_pago_prestamo,fecha_pago,
                            -capital_pagado_centimos-interes_pagado_centimos-otros_costos_centimos
                            FROM PagoPrestamo WHERE anulado=0 AND id_cuenta=@c
                    )
                    SELECT importe,typeof(importe),secuencia FROM eventos
                    LEFT JOIN OrdenFinanciero USING(entidad,registro)
                    ORDER BY dia, secuencia, importe";
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        if (r.GetString(1) != "integer") throw new OverflowException();
                        long previo=saldo;
                        saldo = checked(saldo + r.GetInt64(0));
                        if (saldo < 0)
                            throw new InvalidOperationException(r.IsDBNull(2)
                                ? "No se puede garantizar el saldo histórico de operaciones anteriores a V3."
                                : PrevalidacionFinanciera.Insuficiente(previo,-(decimal)r.GetInt64(0)).Message + " El cambio dejaría un saldo histórico negativo.");
                    }
                }
                if (saldo != ObtenerSaldo(db, tx, usuario, cuenta))
                    throw new InvalidOperationException("El saldo reconstruido no coincide con la vista.");
            }
        }
    }
}

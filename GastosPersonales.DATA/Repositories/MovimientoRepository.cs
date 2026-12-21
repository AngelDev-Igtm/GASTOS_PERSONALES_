using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.Globalization;
using GastosPersonales.CORE.Models;
using GastosPersonales.CORE.Interfaces;
using GastosPersonales.CORE.Helpers;
using GastosPersonales.DATA.Database;

namespace GastosPersonales.DATA.Repositories
{
    public class MovimientoRepository : IMovimientoRepository
    {
        private readonly ConexionSQLite _conexion;

        public MovimientoRepository(ConexionSQLite conexion)
        {
            _conexion = conexion ?? throw new ArgumentNullException(nameof(conexion));
        }

        public void Rectificar(int usuario, long id, long version, Movimiento nuevo, string motivo)
        {
            if (nuevo == null) throw new ArgumentNullException(nameof(nuevo));
            RectificacionFinanciera.Aplicar(_conexion, usuario, id, version, motivo, true, nuevo, null);
        }

        public void Eliminar(int usuario, long id, long version, string motivo) =>
            new PlanRepository(_conexion).EliminarOperacion(usuario, true, id, version, motivo);

        public void Anular(int usuario, long id, long version, string motivo) =>
            RectificacionFinanciera.Aplicar(_conexion, usuario, id, version, motivo, true, null, null);

        public List<string> Historial(int usuario, long id) =>
            RectificacionFinanciera.Historial(_conexion, usuario, id, true);

        public long Registrar(Movimiento movimiento)
        {
            using (var db = _conexion.Abrir())
            using (var tx = db.BeginTransaction(IsolationLevel.Serializable))
            {
                long id = Registrar(db, tx, movimiento);
                PrevalidacionFinanciera.Finalizar(tx);
                return id;
            }
        }

        internal static long Registrar(SQLiteConnection db, SQLiteTransaction transaccion, Movimiento movimiento)
        {
            if (movimiento == null)
                throw new ArgumentNullException(nameof(movimiento));

            if (movimiento.Tipo != "INGRESO" && movimiento.Tipo != "GASTO")
            {
                throw new ArgumentException("El tipo de movimiento no es válido.");
            }

            if (string.IsNullOrWhiteSpace(movimiento.Descripcion) || movimiento.Descripcion.Trim().Length > 250)
            {
                throw new ArgumentException("La descripción debe tener entre 1 y 250 caracteres.");
            }

            long monto = ConversorMonetario.ACentimos(movimiento.Monto);

            if (monto <= 0)
                throw new ArgumentException("El monto debe ser mayor a cero.");

            string fecha = ControlEscrituraFinanciera.ValidarFecha(movimiento.Fecha);

            {
                ControlEscrituraFinanciera.ValidarCuenta(db,transaccion,movimiento.IdUsuario,movimiento.IdCuenta,fecha);

                ValidarReferencias(db, transaccion, movimiento);

                long saldo = ControlEscrituraFinanciera.ObtenerSaldo(db,transaccion,movimiento.IdUsuario,movimiento.IdCuenta);

                if (movimiento.Tipo == "GASTO" && monto > saldo)
                {
                    throw PrevalidacionFinanciera.Insuficiente(saldo,monto);
                }

                long saldoEsperado = movimiento.Tipo == "INGRESO" ? checked(saldo + monto) : checked(saldo - monto);

                if (saldoEsperado < 0)
                {
                    throw new InvalidOperationException("La operación dejaría un saldo negativo.");
                }

                long idMovimiento;

                using (var cmd = db.CreateCommand())
                {
                    cmd.Transaction = transaccion;

                    cmd.CommandText = @"
                        INSERT INTO Movimiento
                        (
                            id_movimiento,
                            id_usuario,
                            id_cuenta,
                            id_categoria,
                            id_metodo, metodo_historico,
                            tipo,
                            monto_centimos,
                            fecha,
                            descripcion
                        )
                        VALUES
                        (
                            (SELECT coalesce(max(id_movimiento),0)+1 FROM IdentidadFinanciera),
                            @idUsuario,
                            @idCuenta,
                            @idCategoria,
                            @idMetodo, (SELECT nombre FROM MetodoPago WHERE id_metodo=@idMetodo),
                            @tipo,
                            @monto,
                            @fecha,
                            @descripcion
                        );";

                    cmd.Parameters.AddWithValue("@idUsuario", movimiento.IdUsuario);

                    cmd.Parameters.AddWithValue("@idCuenta", movimiento.IdCuenta);

                    cmd.Parameters.AddWithValue("@idCategoria", movimiento.IdCategoria);

                    cmd.Parameters.AddWithValue("@idMetodo", movimiento.IdMetodo);

                    cmd.Parameters.AddWithValue("@tipo", movimiento.Tipo);

                    cmd.Parameters.AddWithValue("@monto", monto);

                    cmd.Parameters.AddWithValue("@fecha", fecha);

                    cmd.Parameters.AddWithValue("@descripcion", movimiento.Descripcion.Trim());

                    cmd.ExecuteNonQuery();

                    cmd.Parameters.Clear();
                    cmd.CommandText = "SELECT last_insert_rowid();";

                    idMovimiento = Convert.ToInt64(cmd.ExecuteScalar());
                }

                long saldoFinal = ControlEscrituraFinanciera.ObtenerSaldo(db,transaccion,movimiento.IdUsuario,movimiento.IdCuenta);

                if (saldoFinal != saldoEsperado)
                {
                    throw new InvalidOperationException("El saldo resultante no coincide con el esperado.");
                }


                return idMovimiento;
            }
        }

        public List<Movimiento> Listar(int idUsuario)
        {
            return Consultar(idUsuario, "", null);
        }

        public Movimiento BuscarPorId(int idUsuario, long idMovimiento)
        {
            var movimientos = Consultar(idUsuario," AND id_movimiento = @idMovimiento",cmd => cmd.Parameters.AddWithValue("@idMovimiento", idMovimiento));

            return movimientos.Count > 0 ? movimientos[0] : null;
        }

        public List<Movimiento> ListarPorCuenta(int idUsuario, long idCuenta)
        {
            return Consultar(idUsuario," AND id_cuenta = @idCuenta",cmd => cmd.Parameters.AddWithValue("@idCuenta", idCuenta));
        }

        public List<Movimiento> ListarPorFecha(int idUsuario, DateTime desde, DateTime hasta)
        {
            if (desde.Date > hasta.Date)
            {
                throw new ArgumentException("El intervalo de fechas no es válido.");
            }

            return Consultar(idUsuario," AND fecha BETWEEN @desde AND @hasta",cmd =>
                {
                    cmd.Parameters.AddWithValue("@desde",desde.ToString("yyyy-MM-dd",CultureInfo.InvariantCulture));

                    cmd.Parameters.AddWithValue("@hasta",hasta.ToString("yyyy-MM-dd",CultureInfo.InvariantCulture));
                });
        }

        private List<Movimiento> Consultar(int idUsuario,string filtro,Action<SQLiteCommand> configurar)
        {
            var movimientos = new List<Movimiento>();

            using (var db = _conexion.Abrir())
            using (var cmd = db.CreateCommand())
            {
                cmd.CommandText = @"
                    SELECT
                        id_movimiento,
                        id_usuario,
                        id_cuenta,
                        id_categoria,
                        id_metodo,
                        tipo,
                        monto_centimos,
                        fecha,
                        descripcion,
                        fecha_registro,
                        fecha_modificacion, version, anulada,
                        EXISTS(SELECT 1 FROM PagoSuscripcion p WHERE p.id_movimiento=Movimiento.id_movimiento), metodo_historico
                    FROM Movimiento
                    WHERE id_usuario = @idUsuario"
                    + filtro +
                    " ORDER BY fecha DESC, id_movimiento DESC;";

                cmd.Parameters.AddWithValue("@idUsuario", idUsuario);

                configurar?.Invoke(cmd);

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        movimientos.Add(MapearMovimiento(reader));
                    }
                }
            }

            return movimientos;
        }

        internal static void ValidarReferencias(SQLiteConnection db,SQLiteTransaction transaccion,Movimiento movimiento)
        {
            using (var cmd = db.CreateCommand())
            {
                cmd.Transaction = transaccion;

                cmd.CommandText = @"
                    SELECT
                        EXISTS
                        (
                            SELECT 1
                            FROM Categoria
                            WHERE id_categoria = @idCategoria
                            AND tipo = @tipo
                            AND estado = 1
                        )
                        AND
                        EXISTS
                        (
                            SELECT 1
                            FROM MetodoPago
                            WHERE id_metodo = @idMetodo
                            AND estado = 1
                        );";

                cmd.Parameters.AddWithValue("@idCategoria", movimiento.IdCategoria);

                cmd.Parameters.AddWithValue("@tipo", movimiento.Tipo);

                cmd.Parameters.AddWithValue("@idMetodo", movimiento.IdMetodo);

                if (Convert.ToInt64(cmd.ExecuteScalar()) != 1)
                {
                    throw new InvalidOperationException("La categoría o el método de pago no es válido.");
                }
            }
        }

        private Movimiento MapearMovimiento(SQLiteDataReader reader)
        {
            return new Movimiento(reader.GetInt64(0),reader.GetInt32(1),reader.GetInt64(2),reader.GetInt64(3),reader.GetInt64(4),reader.GetString(5),ConversorMonetario.ASoles(reader.GetInt64(6)),DateTime.ParseExact(reader.GetString(7),"yyyy-MM-dd",CultureInfo.InvariantCulture),reader.GetString(8),LeerFechaUtc(reader.GetString(9)),reader.IsDBNull(10) ? (DateTime?)null: LeerFechaUtc(reader.GetString(10)),
                reader.GetInt64(11), reader.GetInt64(12) == 1, reader.GetInt64(13) == 1,
                reader.IsDBNull(14) ? null : reader.GetString(14));
        }

        private static DateTime LeerFechaUtc(string fecha)
        {
            return DateTime.ParseExact(fecha,"yyyy-MM-dd HH:mm:ss",CultureInfo.InvariantCulture,DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal);
        }
    }

    internal static class ControlEscrituraFinanciera
    {
        internal static string ValidarFecha(DateTime fecha)
        {
            if (fecha.Date > DateTime.Today)
            {
                throw new ArgumentException("No se permiten operaciones con fechas futuras.");
            }

            return fecha.ToString("yyyy-MM-dd",CultureInfo.InvariantCulture);
        }

        internal static void ValidarCuenta(SQLiteConnection db,SQLiteTransaction transaccion,int idUsuario,long idCuenta,string fecha, bool rectificando = false)
        {
            using (var cmd = db.CreateCommand())
            {
                cmd.Transaction = transaccion;

                cmd.CommandText = @"
                    SELECT EXISTS
                    (
                        SELECT 1
                        FROM Cuenta
                        WHERE id_cuenta = @idCuenta
                        AND id_usuario = @idUsuario
                        AND estado = 1
                        AND fecha_apertura <= @fecha
                    );";

                cmd.Parameters.AddWithValue("@idCuenta", idCuenta);

                cmd.Parameters.AddWithValue("@idUsuario", idUsuario);

                cmd.Parameters.AddWithValue("@fecha", fecha);

                if (Convert.ToInt64(cmd.ExecuteScalar()) != 1)
                {
                    throw new InvalidOperationException("La cuenta no existe, está inactiva, " + "no pertenece al titular o la fecha es inválida.");
                }

                if (rectificando) return;
                cmd.CommandText = @"
                    SELECT EXISTS
                    (
                        SELECT 1
                        FROM Movimiento
                        WHERE id_cuenta = @idCuenta
                        AND anulada = 0 AND fecha > @fecha

                        UNION ALL

                        SELECT 1
                        FROM Transferencia
                        WHERE
                        (
                            id_cuenta_origen = @idCuenta
                            OR id_cuenta_destino = @idCuenta
                        )
                        AND anulada = 0 AND fecha > @fecha

                        UNION ALL

                        SELECT 1
                        FROM Prestamo
                        WHERE id_cuenta = @idCuenta
                        AND anulado=0 AND fecha_desembolso > @fecha

                        UNION ALL

                        SELECT 1
                        FROM PagoPrestamo
                        WHERE id_cuenta = @idCuenta
                        AND anulado=0 AND fecha_pago > @fecha
                    );";

                cmd.Parameters.Clear();

                cmd.Parameters.AddWithValue("@idCuenta", idCuenta);

                cmd.Parameters.AddWithValue("@fecha", fecha);

                if (Convert.ToInt64(cmd.ExecuteScalar()) == 1)
                {
                    throw new InvalidOperationException("No se puede registrar una operación anterior " + "a otras operaciones de la cuenta.");
                }
            }
        }

        internal static long ObtenerSaldo(SQLiteConnection db,SQLiteTransaction transaccion,int idUsuario,long idCuenta)
        {
            using (var cmd = db.CreateCommand())
            {
                cmd.Transaction = transaccion;

                cmd.CommandText = @"
                    SELECT saldo_centimos
                    FROM VW_SaldoCuenta
                    WHERE id_usuario = @idUsuario
                    AND id_cuenta = @idCuenta;";

                cmd.Parameters.AddWithValue("@idUsuario", idUsuario);

                cmd.Parameters.AddWithValue("@idCuenta", idCuenta);

                object resultado = cmd.ExecuteScalar();

                if (resultado == null || resultado == DBNull.Value)
                {
                    throw new KeyNotFoundException("No se encontró la cuenta.");
                }

                if (!(resultado is long) && !(resultado is int))
                {
                    throw new InvalidOperationException("El saldo no tiene un formato entero válido.");
                }

                return Convert.ToInt64(resultado);
            }
        }
    }
}

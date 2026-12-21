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
    public class TransferenciaRepository : ITransferenciaRepository
    {
        private readonly ConexionSQLite _conexion;

        public TransferenciaRepository(ConexionSQLite conexion)
        {
            _conexion = conexion ?? throw new ArgumentNullException(nameof(conexion));
        }

        public void Rectificar(int usuario, long id, long version, Transferencia nuevo, string motivo)
        {
            if (nuevo == null) throw new ArgumentNullException(nameof(nuevo));
            RectificacionFinanciera.Aplicar(_conexion, usuario, id, version, motivo, false, null, nuevo);
        }

        public void Eliminar(int usuario, long id, long version, string motivo) =>
            new PlanRepository(_conexion).EliminarOperacion(usuario, false, id, version, motivo);

        public void Anular(int usuario, long id, long version, string motivo) =>
            RectificacionFinanciera.Aplicar(_conexion, usuario, id, version, motivo, false, null, null);

        public List<string> Historial(int usuario, long id) =>
            RectificacionFinanciera.Historial(_conexion, usuario, id, false);

        public long Registrar(int idUsuario, Transferencia transferencia)
        {
            if (transferencia == null)
            {
                throw new ArgumentNullException(nameof(transferencia));
            }

            if (transferencia.IdCuentaOrigen == transferencia.IdCuentaDestino)
            {
                throw new ArgumentException("Las cuentas de origen y destino deben ser diferentes.");
            }

            long monto = ConversorMonetario.ACentimos(transferencia.Monto);

            if (monto <= 0)
            {
                throw new ArgumentException("El monto debe ser mayor a cero.");
            }

            string fecha = ControlEscrituraFinanciera.ValidarFecha(transferencia.Fecha);

            using (var db = _conexion.Abrir())
            using (var transaccion = db.BeginTransaction(IsolationLevel.Serializable))
            {
                ControlEscrituraFinanciera.ValidarCuenta(db,transaccion,idUsuario,transferencia.IdCuentaOrigen,fecha);

                ControlEscrituraFinanciera.ValidarCuenta(db,transaccion,idUsuario,transferencia.IdCuentaDestino,fecha);

                long saldoOrigen = ControlEscrituraFinanciera.ObtenerSaldo(db,transaccion,idUsuario,transferencia.IdCuentaOrigen);

                long saldoDestino =ControlEscrituraFinanciera.ObtenerSaldo(db,transaccion,idUsuario,transferencia.IdCuentaDestino);

                if (monto > saldoOrigen)
                {
                    throw PrevalidacionFinanciera.Insuficiente(saldoOrigen,monto);
                }

                long esperadoOrigen = checked(saldoOrigen - monto);
                long esperadoDestino = checked(saldoDestino + monto);

                if (esperadoDestino < 0)
                {
                    throw new InvalidOperationException("La cuenta de destino quedaría con saldo negativo.");
                }

                long idTransferencia;

                using (var cmd = db.CreateCommand())
                {
                    cmd.Transaction = transaccion;

                    cmd.CommandText = @"
                        INSERT INTO Transferencia
                        (
                            id_transferencia,
                            id_cuenta_origen,
                            id_cuenta_destino,
                            monto_centimos,
                            fecha,
                            descripcion
                        )
                        VALUES
                        (
                            (SELECT coalesce(max(id_transferencia),0)+1 FROM IdentidadFinanciera),
                            @origen,
                            @destino,
                            @monto,
                            @fecha,
                            @descripcion
                        );";

                    cmd.Parameters.AddWithValue("@origen",transferencia.IdCuentaOrigen);

                    cmd.Parameters.AddWithValue("@destino",transferencia.IdCuentaDestino);

                    cmd.Parameters.AddWithValue("@monto", monto);

                    cmd.Parameters.AddWithValue("@fecha", fecha);

                    cmd.Parameters.AddWithValue("@descripcion",(object)transferencia.Descripcion ?? DBNull.Value);

                    cmd.ExecuteNonQuery();

                    cmd.Parameters.Clear();
                    cmd.CommandText = "SELECT last_insert_rowid();";

                    idTransferencia = Convert.ToInt64(cmd.ExecuteScalar());
                }

                long saldoFinalOrigen = ControlEscrituraFinanciera.ObtenerSaldo(db, transaccion,idUsuario,transferencia.IdCuentaOrigen);

                long saldoFinalDestino = ControlEscrituraFinanciera.ObtenerSaldo(db,transaccion,idUsuario,transferencia.IdCuentaDestino);

                if (saldoFinalOrigen != esperadoOrigen || saldoFinalDestino != esperadoDestino)
                {
                    throw new InvalidOperationException("Los saldos resultantes de la transferencia " + "no coinciden con los esperados.");
                }

                PrevalidacionFinanciera.Finalizar(transaccion);

                return idTransferencia;
            }
        }

        public List<Transferencia> Listar(int idUsuario)
        {
            return Consultar(idUsuario, "", null);
        }

        public Transferencia BuscarPorId(int idUsuario, long idTransferencia)
        {
            var transferencias = Consultar(idUsuario," AND t.id_transferencia = @idTransferencia", cmd => cmd.Parameters.AddWithValue("@idTransferencia", idTransferencia));

            return transferencias.Count > 0 ? transferencias[0] : null;
        }

        public List<Transferencia> ListarPorCuenta(int idUsuario, long idCuenta)
        {
            return Consultar(idUsuario,
                @" AND
                (
                    t.id_cuenta_origen = @idCuenta
                    OR t.id_cuenta_destino = @idCuenta
                )",
                cmd => cmd.Parameters.AddWithValue("@idCuenta", idCuenta));
        }

        private List<Transferencia> Consultar(int idUsuario,string filtro,Action<SQLiteCommand> configurar)
        {
            var transferencias = new List<Transferencia>();

            using (var db = _conexion.Abrir())
            using (var cmd = db.CreateCommand())
            {
                cmd.CommandText = @"
                    SELECT
                        t.id_transferencia,
                        t.id_cuenta_origen,
                        t.id_cuenta_destino,
                        t.monto_centimos,
                        t.fecha,
                        t.descripcion, t.version, t.anulada
                    FROM Transferencia t

                    INNER JOIN Cuenta origen
                        ON t.id_cuenta_origen = origen.id_cuenta

                    INNER JOIN Cuenta destino
                        ON t.id_cuenta_destino = destino.id_cuenta

                    WHERE origen.id_usuario = @idUsuario
                    AND destino.id_usuario = @idUsuario"
                    + filtro +
                    " ORDER BY t.fecha DESC, t.id_transferencia DESC;";

                cmd.Parameters.AddWithValue("@idUsuario", idUsuario);

                configurar?.Invoke(cmd);

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        transferencias.Add(MapearTransferencia(reader));
                    }
                }
            }

            return transferencias;
        }

        private Transferencia MapearTransferencia(SQLiteDataReader reader)
        {
            return new Transferencia(reader.GetInt64(0),reader.GetInt64(1),reader.GetInt64(2),ConversorMonetario.ASoles(reader.GetInt64(3)),DateTime.ParseExact(reader.GetString(4),"yyyy-MM-dd",CultureInfo.InvariantCulture),reader.IsDBNull(5 )? null : reader.GetString(5),
                reader.GetInt64(6), reader.GetInt64(7) == 1);
        }
    }
}

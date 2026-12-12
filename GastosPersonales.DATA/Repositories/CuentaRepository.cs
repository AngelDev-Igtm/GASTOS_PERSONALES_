using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Globalization;
using GastosPersonales.CORE.Models;
using GastosPersonales.CORE.Interfaces;
using GastosPersonales.CORE.Helpers;
using GastosPersonales.DATA.Database;

namespace GastosPersonales.DATA.Repositories
{
    public class CuentaRepository : ICuentaRepository
    {
        private readonly ConexionSQLite _conexion;

        public CuentaRepository(ConexionSQLite conexion)
        {
            _conexion = conexion ?? throw new ArgumentNullException(nameof(conexion));
        }

        public long Registrar(Cuenta cuenta)
        {
            if (cuenta == null)
                throw new ArgumentNullException(nameof(cuenta));

            using (var db = _conexion.Abrir())
            using (var cmd = db.CreateCommand())
            {
                cmd.CommandText = @"
                    INSERT INTO Cuenta
                    (
                        id_cuenta,
                        id_usuario,
                        nombre,
                        tipo,
                        saldo_inicial_centimos,
                        fecha_apertura,
                        descripcion,
                        estado
                    )
                    VALUES
                    (
                        (SELECT max(coalesce((SELECT max(id_cuenta) FROM Cuenta),0),
                        coalesce((SELECT max(registro) FROM CambioCatalogo WHERE entidad='Cuenta'),0))+1),
                        @idUsuario,
                        @nombre,
                        @tipo,
                        @saldoInicial,
                        @fechaApertura,
                        @descripcion,
                        @estado
                    );";

                cmd.Parameters.AddWithValue("@idUsuario", cuenta.IdUsuario);

                cmd.Parameters.AddWithValue("@nombre", cuenta.Nombre);

                cmd.Parameters.AddWithValue("@tipo", cuenta.Tipo);

                cmd.Parameters.AddWithValue("@saldoInicial",ConversorMonetario.ACentimos(cuenta.SaldoInicial));

                cmd.Parameters.AddWithValue("@fechaApertura",cuenta.FechaApertura.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));

                cmd.Parameters.AddWithValue("@descripcion",(object)cuenta.Descripcion ?? DBNull.Value);

                cmd.Parameters.AddWithValue("@estado", cuenta.Estado ? 1 : 0);

                cmd.ExecuteNonQuery();

                cmd.CommandText = "SELECT last_insert_rowid();";
                cmd.Parameters.Clear();

                return Convert.ToInt64(cmd.ExecuteScalar());
            }
        }

        public List<Cuenta> Listar(int idUsuario)
        {
            var cuentas = new List<Cuenta>();

            using (var db = _conexion.Abrir())
            using (var cmd = db.CreateCommand())
            {
                cmd.CommandText = @"
                    SELECT
                        id_cuenta,
                        id_usuario,
                        nombre,
                        tipo,
                        saldo_inicial_centimos,
                        fecha_apertura,
                        descripcion,
                        estado, revision,
                        EXISTS(SELECT 1 FROM VW_Dependencia WHERE entidad='Cuenta' AND registro=Cuenta.id_cuenta)
                    FROM Cuenta
                    WHERE id_usuario = @idUsuario
                    ORDER BY nombre;";

                cmd.Parameters.AddWithValue(
                    "@idUsuario", idUsuario);

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        cuentas.Add(MapearCuenta(reader));
                    }
                }
            }

            return cuentas;
        }

        public Cuenta BuscarPorId(int idUsuario, long idCuenta)
        {
            using (var db = _conexion.Abrir())
            using (var cmd = db.CreateCommand())
            {
                cmd.CommandText = @"
                    SELECT
                        id_cuenta,
                        id_usuario,
                        nombre,
                        tipo,
                        saldo_inicial_centimos,
                        fecha_apertura,
                        descripcion,
                        estado, revision,
                        EXISTS(SELECT 1 FROM VW_Dependencia WHERE entidad='Cuenta' AND registro=Cuenta.id_cuenta)
                    FROM Cuenta
                    WHERE id_usuario = @idUsuario
                    AND id_cuenta = @idCuenta;";

                cmd.Parameters.AddWithValue(
                    "@idUsuario", idUsuario);

                cmd.Parameters.AddWithValue(
                    "@idCuenta", idCuenta);

                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return MapearCuenta(reader);
                    }
                }

                return null;
            }
        }

        public bool ExisteNombre(int idUsuario, string nombre)
        {
            using (var db = _conexion.Abrir())
            using (var cmd = db.CreateCommand())
            {
                cmd.CommandText = @"
                    SELECT EXISTS
                    (
                        SELECT 1
                        FROM Cuenta
                        WHERE id_usuario = @idUsuario
                        AND nombre = @nombre
                    );";

                cmd.Parameters.AddWithValue(
                    "@idUsuario", idUsuario);

                cmd.Parameters.AddWithValue(
                    "@nombre", nombre);

                return Convert.ToInt32(cmd.ExecuteScalar()) == 1;
            }
        }

        private ControlCatalogo Catalogo => new ControlCatalogo(_conexion, "Cuenta", "id_cuenta");

        public void Actualizar(Cuenta valor)
        {
            if (valor == null) throw new ArgumentNullException(nameof(valor));
            Catalogo.Editar(valor.IdUsuario, valor.IdCuenta, valor.Revision, valor.Nombre, valor.Descripcion,
                valor.Tipo, ConversorMonetario.ACentimos(valor.SaldoInicial), valor.FechaApertura);
        }

        public void Desactivar(int usuario, long id, string revision) => Catalogo.Cambiar(usuario, id, revision, false);
        public void Reactivar(int usuario, long id, string revision) => Catalogo.Cambiar(usuario, id, revision, true);
        public void Eliminar(int usuario, long id, string revision) => Catalogo.Cambiar(usuario, id, revision, null);
        public List<string> Historial(int usuario, long id) => Catalogo.Historial(usuario, id);

        public decimal ObtenerSaldo(int idUsuario, long idCuenta)
        {
            using (var db = _conexion.Abrir())
            using (var cmd = db.CreateCommand())
            {
                cmd.CommandText = @"
                    SELECT saldo_centimos
                    FROM VW_SaldoCuenta
                    WHERE id_cuenta = @idCuenta
                    AND id_usuario = @idUsuario;";

                cmd.Parameters.AddWithValue("@idCuenta", idCuenta);

                cmd.Parameters.AddWithValue("@idUsuario", idUsuario);

                object resultado = cmd.ExecuteScalar();

                if (resultado == null || resultado == DBNull.Value)
                {
                    throw new KeyNotFoundException("No se encontró la cuenta.");
                }

                if (!(resultado is long) && !(resultado is int))
                {
                    throw new InvalidOperationException("El saldo no tiene un formato entero válido.");
                }

                return ConversorMonetario.ASoles(Convert.ToInt64(resultado));
            }
        }

        private Cuenta MapearCuenta(SQLiteDataReader reader)
        {
            return new Cuenta(
                reader.GetInt32(1),
                reader.GetString(2),
                reader.GetString(3),
                ConversorMonetario.ASoles(reader.GetInt64(4)),
                DateTime.ParseExact(reader.GetString(5),"yyyy-MM-dd",CultureInfo.InvariantCulture),
                reader.IsDBNull(6) ? null : reader.GetString(6),
                reader.GetInt64(0),
                reader.GetInt32(7) == 1, reader.GetString(8), reader.GetInt64(9) == 1);
        }
    }
}

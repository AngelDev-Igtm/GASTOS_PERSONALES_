using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.Globalization;
using GastosPersonales.DATA.Database;

namespace GastosPersonales.DATA.Repositories
{
    // Tabla y clave proceden únicamente de las constantes de los tres repositorios.
    internal sealed class ControlCatalogo
    {
        private readonly ConexionSQLite fabrica;
        private readonly string tabla, clave;
        private bool Cuenta => tabla == "Cuenta";
        private string Fila => clave + "=@id" + (Cuenta ? " AND id_usuario=@usuario" : " AND @usuario=1");
        private const string Dependencias = "SELECT 1 FROM VW_Dependencia WHERE entidad=@tabla AND registro=@id";

        internal ControlCatalogo(ConexionSQLite fabrica, string tabla, string clave)
        {
            this.fabrica = fabrica;
            this.tabla = tabla;
            this.clave = clave;
        }

        private void Escribir(int usuario, long id, string revision, Action<SQLiteCommand> preparar)
        {
            using (var db = fabrica.Abrir())
            using (var tx = db.BeginTransaction(IsolationLevel.Serializable))
            using (var cmd = new SQLiteCommand(db))
            {
                cmd.Transaction = tx;
                cmd.Parameters.AddWithValue("@usuario", usuario);
                cmd.Parameters.AddWithValue("@tabla", tabla);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.Parameters.AddWithValue("@rev", revision);
                preparar(cmd);
                cmd.CommandText += " AND revision=@rev";
                if (cmd.ExecuteNonQuery() != 1)
                    throw new InvalidOperationException("El registro cambió o ya no existe. Actualiza el listado.");
                tx.Commit();
            }
        }

        internal void Editar(int usuario, long id, string revision, string nombre, string descripcion,
            string tipo = null, long saldo = 0, DateTime apertura = default(DateTime))
        {
            Escribir(usuario, id, revision, cmd =>
            {
                cmd.Parameters.AddWithValue("@nombre", nombre);
                cmd.Parameters.AddWithValue("@descripcion", (object)descripcion ?? DBNull.Value);
                string campos = "nombre=@nombre, descripcion=@descripcion";
                if (Cuenta)
                {
                    cmd.Parameters.AddWithValue("@tipo", tipo);
                    cmd.Parameters.AddWithValue("@saldo", saldo);
                    cmd.Parameters.AddWithValue("@fecha", apertura.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
                    cmd.CommandText = "SELECT EXISTS(SELECT 1 FROM Cuenta WHERE " + Fila +
                        " AND (fecha_apertura<>@fecha OR saldo_inicial_centimos<>@saldo) AND EXISTS(" + Dependencias + "))";
                    if (Convert.ToInt64(cmd.ExecuteScalar()) != 0)
                        throw new InvalidOperationException("El historial protege la apertura y el saldo inicial.");
                    campos += ", tipo=@tipo, saldo_inicial_centimos=@saldo, fecha_apertura=@fecha";
                }
                cmd.CommandText = "UPDATE " + tabla + " SET " + campos + " WHERE " + Fila + " AND estado=1";
            });
        }

        internal void Cambiar(int usuario, long id, string revision, bool? activar)
        {
            Escribir(usuario, id, revision, cmd =>
            {
                if (!activar.HasValue)
                {
                    cmd.CommandText = "SELECT EXISTS(" + Dependencias + ")";
                    if (Convert.ToInt64(cmd.ExecuteScalar()) != 0)
                        throw new InvalidOperationException("El registro conserva referencias. Usa la desactivación.");
                }
                if (Cuenta && activar != true &&
                    ControlEscrituraFinanciera.ObtenerSaldo(cmd.Connection, cmd.Transaction, usuario, id) != 0)
                    throw new InvalidOperationException("La cuenta debe tener saldo cero. Regulariza los fondos primero.");

                cmd.Parameters.AddWithValue("@estado", activar == true ? 1 : 0);
                cmd.CommandText = activar.HasValue
                    ? "UPDATE " + tabla + " SET estado=@estado WHERE " + Fila + " AND estado<>@estado"
                    : "DELETE FROM " + tabla + " WHERE " + Fila;
            });
        }

        internal List<string> Historial(int usuario, long id)
        {
            var filas = new List<string>();
            using (var db = fabrica.Abrir())
            using (var cmd = db.CreateCommand())
            {
                cmd.Parameters.AddWithValue("@usuario", usuario);
                cmd.Parameters.AddWithValue("@tabla", tabla);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.CommandText = @"SELECT fecha_utc || ' UTC · ' || accion || char(13)||char(10)||" + RectificacionFinanciera.Antes +
                    @" || char(13)||char(10)||'→ '||" + RectificacionFinanciera.Despues + @"
                    FROM CambioCatalogo WHERE entidad=@tabla AND id_usuario=@usuario AND identidad IN
                    (SELECT identidad FROM " + tabla + " WHERE " + Fila + @")
                    UNION ALL SELECT origen || ' #' || referencia FROM VW_Dependencia
                    WHERE entidad=@tabla AND registro=@id AND @usuario=1";
                using (var reader = cmd.ExecuteReader())
                    while (reader.Read()) filas.Add(reader.GetString(0));
            }
            return filas;
        }
    }
}

using System;
using System.Collections.Generic;
using System.Data.SQLite;
using GastosPersonales.CORE.Models;
using GastosPersonales.CORE.Interfaces;
using GastosPersonales.DATA.Database;

namespace GastosPersonales.DATA.Repositories
{
    public class MetodoPagoRepository : IMetodoPagoRepository
    {
        private readonly ConexionSQLite _conexion;

        public MetodoPagoRepository(ConexionSQLite conexion)
        {
            _conexion = conexion ?? throw new ArgumentNullException(nameof(conexion));
        }

        public long Registrar(MetodoPago metodoPago)
        {
            if (metodoPago == null)throw new ArgumentNullException(nameof(metodoPago));

            using (var db = _conexion.Abrir())
            using (var cmd = db.CreateCommand())
            {
                cmd.CommandText = @"
                    INSERT INTO MetodoPago
                    (id_metodo, nombre, descripcion, estado)
                    VALUES
                    ((SELECT max(coalesce((SELECT max(id_metodo) FROM MetodoPago),0),
                        coalesce((SELECT max(registro) FROM CambioCatalogo WHERE entidad='MetodoPago'),0))+1), @nombre, @descripcion, @estado);";

                cmd.Parameters.AddWithValue("@nombre", metodoPago.Nombre);

                cmd.Parameters.AddWithValue("@descripcion",(object)metodoPago.Descripcion ?? DBNull.Value);

                cmd.Parameters.AddWithValue("@estado", metodoPago.Estado ? 1 : 0);

                cmd.ExecuteNonQuery();

                cmd.CommandText = "SELECT last_insert_rowid();";
                cmd.Parameters.Clear();

                return Convert.ToInt64(cmd.ExecuteScalar());
            }
        }

        public List<MetodoPago> Listar()
        {
            var metodos = new List<MetodoPago>();

            using (var db = _conexion.Abrir())
            using (var cmd = db.CreateCommand())
            {
                cmd.CommandText = @"
                    SELECT id_metodo, nombre, descripcion, estado, revision,
                        EXISTS(SELECT 1 FROM VW_Dependencia WHERE entidad='MetodoPago' AND registro=MetodoPago.id_metodo)
                    FROM MetodoPago
                    ORDER BY nombre;";

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        metodos.Add(MapearMetodoPago(reader));
                    }
                }
            }

            return metodos;
        }

        public MetodoPago BuscarPorId(long idMetodo)
        {
            using (var db = _conexion.Abrir())
            using (var cmd = db.CreateCommand())
            {
                cmd.CommandText = @"
                    SELECT id_metodo, nombre, descripcion, estado, revision,
                        EXISTS(SELECT 1 FROM VW_Dependencia WHERE entidad='MetodoPago' AND registro=MetodoPago.id_metodo)
                    FROM MetodoPago
                    WHERE id_metodo = @idMetodo;";

                cmd.Parameters.AddWithValue("@idMetodo", idMetodo);

                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return MapearMetodoPago(reader);
                    }
                }

                return null;
            }
        }

        public bool ExisteNombre(string nombre)
        {
            using (var db = _conexion.Abrir())
            using (var cmd = db.CreateCommand())
            {
                cmd.CommandText = @"
                    SELECT EXISTS
                    (
                        SELECT 1
                        FROM MetodoPago
                        WHERE nombre = @nombre
                    );";

                cmd.Parameters.AddWithValue("@nombre", nombre);

                return Convert.ToInt32(cmd.ExecuteScalar()) == 1;
            }
        }

        private ControlCatalogo Catalogo => new ControlCatalogo(_conexion, "MetodoPago", "id_metodo");

        public void Actualizar(MetodoPago valor)
        {
            if (valor == null) throw new ArgumentNullException(nameof(valor));
            Catalogo.Editar(1, valor.IdMetodo, valor.Revision, valor.Nombre, valor.Descripcion);
        }

        public void Desactivar(int usuario, long id, string revision) => Catalogo.Cambiar(usuario, id, revision, false);
        public void Reactivar(int usuario, long id, string revision) => Catalogo.Cambiar(usuario, id, revision, true);
        public void Eliminar(int usuario, long id, string revision) => Catalogo.Cambiar(usuario, id, revision, null);
        public List<string> Historial(int usuario, long id) => Catalogo.Historial(usuario, id);

        private MetodoPago MapearMetodoPago(SQLiteDataReader reader)
        {
            return new MetodoPago(
                reader.GetInt64(0),
                reader.GetString(1),
                reader.IsDBNull(2) ? null : reader.GetString(2),
                reader.GetInt64(3) == 1, reader.GetString(4), reader.GetInt64(5) == 1);
        }
    }
}

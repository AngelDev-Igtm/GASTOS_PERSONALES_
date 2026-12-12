using System;
using System.Collections.Generic;
using System.Data.SQLite;
using GastosPersonales.CORE.Models;
using GastosPersonales.CORE.Interfaces;
using GastosPersonales.DATA.Database;

namespace GastosPersonales.DATA.Repositories
{
    public class CategoriaRepository : ICategoriaRepository
    {
        private readonly ConexionSQLite _conexion;

        public CategoriaRepository(ConexionSQLite conexion)
        {
            _conexion = conexion ?? throw new ArgumentNullException(nameof(conexion));
        }

        public long Registrar(Categoria categoria)
        {
            if (categoria == null)
                throw new ArgumentNullException(nameof(categoria));

            using (var db = _conexion.Abrir())
            using (var cmd = db.CreateCommand())
            {
                cmd.CommandText = @"
                    INSERT INTO Categoria
                    (id_categoria, nombre, tipo, descripcion, estado)
                    VALUES
                    ((SELECT max(coalesce((SELECT max(id_categoria) FROM Categoria),0),
                        coalesce((SELECT max(registro) FROM CambioCatalogo WHERE entidad='Categoria'),0))+1), @nombre, @tipo, @descripcion, @estado);";

                cmd.Parameters.AddWithValue("@nombre", categoria.Nombre);

                cmd.Parameters.AddWithValue("@tipo", categoria.Tipo);

                cmd.Parameters.AddWithValue("@descripcion",(object)categoria.Descripcion ?? DBNull.Value);

                cmd.Parameters.AddWithValue("@estado", categoria.Estado ? 1 : 0);

                cmd.ExecuteNonQuery();

                cmd.CommandText = "SELECT last_insert_rowid();";
                cmd.Parameters.Clear();

                return Convert.ToInt64(cmd.ExecuteScalar());
            }
        }

        public List<Categoria> Listar()
        {
            var categorias = new List<Categoria>();

            using (var db = _conexion.Abrir())
            using (var cmd = db.CreateCommand())
            {
                cmd.CommandText = @"
                    SELECT id_categoria, nombre, tipo,
                           descripcion, estado, revision,
                        EXISTS(SELECT 1 FROM VW_Dependencia WHERE entidad='Categoria' AND registro=Categoria.id_categoria)
                    FROM Categoria
                    ORDER BY nombre;";

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        categorias.Add(MapearCategoria(reader));
                    }
                }
            }

            return categorias;
        }

        public List<Categoria> ListarPorTipo(string tipo)
        {
            var categorias = new List<Categoria>();

            using (var db = _conexion.Abrir())
            using (var cmd = db.CreateCommand())
            {
                cmd.CommandText = @"
                    SELECT id_categoria, nombre, tipo,
                           descripcion, estado, revision,
                        EXISTS(SELECT 1 FROM VW_Dependencia WHERE entidad='Categoria' AND registro=Categoria.id_categoria)
                    FROM Categoria
                    WHERE tipo = @tipo
                    ORDER BY nombre;";

                cmd.Parameters.AddWithValue("@tipo", tipo);

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        categorias.Add(MapearCategoria(reader));
                    }
                }
            }

            return categorias;
        }

        public Categoria BuscarPorId(long idCategoria)
        {
            using (var db = _conexion.Abrir())
            using (var cmd = db.CreateCommand())
            {
                cmd.CommandText = @"
                    SELECT id_categoria, nombre, tipo,
                           descripcion, estado, revision,
                        EXISTS(SELECT 1 FROM VW_Dependencia WHERE entidad='Categoria' AND registro=Categoria.id_categoria)
                    FROM Categoria
                    WHERE id_categoria = @idCategoria;";

                cmd.Parameters.AddWithValue("@idCategoria", idCategoria);

                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return MapearCategoria(reader);
                    }
                }

                return null;
            }
        }

        public bool ExisteNombre(string nombre, string tipo)
        {
            using (var db = _conexion.Abrir())
            using (var cmd = db.CreateCommand())
            {
                cmd.CommandText = @"
                    SELECT EXISTS
                    (
                        SELECT 1
                        FROM Categoria
                        WHERE nombre = @nombre
                        AND tipo = @tipo
                    );";

                cmd.Parameters.AddWithValue("@nombre", nombre);
                cmd.Parameters.AddWithValue("@tipo", tipo);

                return Convert.ToInt32(cmd.ExecuteScalar()) == 1;
            }
        }

        private ControlCatalogo Catalogo => new ControlCatalogo(_conexion, "Categoria", "id_categoria");

        public void Actualizar(Categoria valor)
        {
            if (valor == null) throw new ArgumentNullException(nameof(valor));
            Catalogo.Editar(1, valor.IdCategoria, valor.Revision, valor.Nombre, valor.Descripcion);
        }

        public void Desactivar(int usuario, long id, string revision) => Catalogo.Cambiar(usuario, id, revision, false);
        public void Reactivar(int usuario, long id, string revision) => Catalogo.Cambiar(usuario, id, revision, true);
        public void Eliminar(int usuario, long id, string revision) => Catalogo.Cambiar(usuario, id, revision, null);
        public List<string> Historial(int usuario, long id) => Catalogo.Historial(usuario, id);

        private Categoria MapearCategoria(SQLiteDataReader reader)
        {
            return new Categoria(reader.GetInt64(0),reader.GetString(1),reader.GetString(2),reader.IsDBNull(3) ? null : reader.GetString(3),reader.GetInt64(4) == 1, reader.GetString(5), reader.GetInt64(6) == 1);
        }
    }
}

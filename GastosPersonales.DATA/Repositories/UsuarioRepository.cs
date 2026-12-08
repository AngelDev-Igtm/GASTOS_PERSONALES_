using System;
using System.Globalization;
using System.IO;
using GastosPersonales.CORE.Models;
using GastosPersonales.CORE.Interfaces;
using GastosPersonales.DATA.Database;
using System.Data.SQLite;

namespace GastosPersonales.DATA.Repositories
{
    public class UsuarioRepository : IUsuarioRepository
    {
        private readonly ConexionSQLite _conexion;
        public UsuarioRepository(ConexionSQLite conexion)
        {
            _conexion = conexion ?? throw new ArgumentNullException(nameof(conexion));
        }
        public Usuario BuscarPorNombre(string nombre)
        {
            using (SQLiteConnection db = _conexion.Abrir())
            {
                using (SQLiteCommand cmd = db.CreateCommand())
                {
                    cmd.CommandText = @"
                SELECT
                    nombre_usuario,
                    password_hash,
                    password_salt,
                    iteraciones,
                    fecha_creacion,
                    estado
                    FROM Usuario
                    WHERE nombre_usuario = @nombre";

                    cmd.Parameters.AddWithValue("@nombre", nombre);

                    using (SQLiteDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            long iteraciones = reader.GetInt64(3);
                            if (iteraciones <= 0 || iteraciones > int.MaxValue)
                                return null;

                            if (!DateTime.TryParseExact(reader.GetString(4), "yyyy-MM-dd HH:mm:ss",
                                CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal,
                                out DateTime fecha))
                                throw new InvalidDataException("La fecha de creación del usuario es incompatible.");
                            return new Usuario(reader.GetString(0), reader.GetString(1), reader.GetString(2), (int)iteraciones)
                            {
                                fecha_creacion = fecha,
                                estado = reader.GetInt32(5) == 1
                            };
                        }

                        return null;
                    }
                }
            }
        }
        public bool ExisteUsuario()
        {
            using (SQLiteConnection db = _conexion.Abrir())
            {
                using (SQLiteCommand cmd = db.CreateCommand())
                {
                    cmd.CommandText = "SELECT EXISTS(SELECT 1 FROM Usuario)";

                    int resultado = Convert.ToInt32(cmd.ExecuteScalar());
                    return resultado == 1;
                }
            }
        }
        public void Registrar(Usuario usuario)
        {
            if (usuario == null)
                throw new ArgumentNullException(nameof(usuario));

            using (SQLiteConnection db = _conexion.Abrir())
            {
                using (SQLiteCommand cmd = db.CreateCommand())
                {
                    cmd.CommandText = @"
                INSERT INTO Usuario
                (
                    id_usuario,
                    nombre_usuario,
                    password_hash,
                    password_salt,
                    iteraciones,
                    estado
                )
                VALUES
                (
                    @id,
                    @nombre,
                    @hash,
                    @salt,
                    @iteraciones,
                    @estado
                ) ON CONFLICT(id_usuario) DO NOTHING";

                    cmd.Parameters.AddWithValue("@id", usuario.id_usuario);
                    cmd.Parameters.AddWithValue("@nombre", usuario.nombre_usuario);
                    cmd.Parameters.AddWithValue("@hash", usuario.password_hash);
                    cmd.Parameters.AddWithValue("@salt", usuario.password_salt);
                    cmd.Parameters.AddWithValue("@iteraciones", usuario.iteraciones);
                    cmd.Parameters.AddWithValue("@estado", usuario.estado ? 1 : 0);

                    if (cmd.ExecuteNonQuery() == 0)
                        throw new InvalidOperationException("Ya existe un usuario registrado.");
                }
            }
        }
    }
}

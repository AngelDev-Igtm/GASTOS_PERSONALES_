using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Globalization;
using System.IO;

namespace GastosPersonales.TESTS
{
    internal sealed class BaseSintetica : IDisposable
    {
        private readonly SQLiteConnection conexion = new SQLiteConnection("Data Source=:memory:;Pooling=False");

        public BaseSintetica()
        {
            try
            {
                conexion.Open();
                Ejecutar("PRAGMA foreign_keys=ON");
                if (Entero("PRAGMA foreign_keys") != 1)
                    throw new InvalidOperationException("Claves foráneas desactivadas.");
            }
            catch
            {
                conexion.Dispose();
                throw;
            }
        }

        public void Script(string nombre)
        {
            var ruta = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "database", nombre + ".sql");
            Ejecutar(File.ReadAllText(ruta));
        }

        private SQLiteCommand Comando(string sql, object[] valores)
        {
            var comando = new SQLiteCommand(sql, conexion);
            for (int i = 0; i < valores.Length; i++)
                comando.Parameters.AddWithValue("@p" + i, valores[i] ?? DBNull.Value);
            return comando;
        }

        public void Ejecutar(string sql, params object[] valores)
        {
            using (var comando = Comando(sql, valores))
                comando.ExecuteNonQuery();
        }

        public long Entero(string sql, params object[] valores)
        {
            using (var comando = Comando(sql, valores))
                return Convert.ToInt64(comando.ExecuteScalar(), CultureInfo.InvariantCulture);
        }

        public string[] Columna(string sql, params object[] valores)
        {
            var filas = new List<string>();
            using (var comando = Comando(sql, valores))
            using (var lector = comando.ExecuteReader())
                while (lector.Read())
                    filas.Add(lector.GetString(0));
            return filas.ToArray();
        }

        public void CrearUsuario()
        {
            Ejecutar("INSERT INTO Usuario(id_usuario,nombre_usuario,password_hash,password_salt,iteraciones) VALUES(@p0,@p1,@p2,@p3,@p4)",
                1, "usuario_prueba", "hash_ficticio", "salt_ficticio", 1000);
        }

        public void Dispose()
        {
            conexion.Dispose();
        }
    }
}

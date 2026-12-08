using System;
using System.Data.SQLite;
using System.IO;
using GastosPersonales.DATA.Database;

namespace GastosPersonales.TESTS
{
    internal sealed class EntornoSQLite : IDisposable
    {
        public string Directorio { get; } = Path.Combine(Path.GetTempPath(), "gp-prueba-" + Guid.NewGuid().ToString("N"));
        public ConexionSQLite Fabrica { get; }

        public EntornoSQLite()
        {
            Directory.CreateDirectory(Directorio);
            Fabrica = new ConexionSQLite(Path.Combine(Directorio, "Data", "prueba.db"), Path.Combine(Directorio, "Backups"));
        }

        public string Inicializar(Action<string> etapa = null) =>
            new InicializadorBaseDatos(Fabrica, etapa).Inicializar();

        public void PrepararV1()
        {
            Directory.CreateDirectory(Path.GetDirectoryName(Fabrica.Ruta));
            using (File.Create(Fabrica.Ruta)) { }
            using (var db = Fabrica.Abrir())
                Ejecutar(db, File.ReadAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "database", "schema_v1.sql")));
        }

        public static void Ejecutar(SQLiteConnection db, string sql, params object[] valores)
        {
            using (var cmd = new SQLiteCommand(sql, db))
            {
                for (int i = 0; i < valores.Length; i++)
                    cmd.Parameters.AddWithValue("@p" + i, valores[i]);
                cmd.ExecuteNonQuery();
            }
        }

        public static string Valor(SQLiteConnection db, string sql)
        {
            using (var cmd = new SQLiteCommand(sql, db))
                return Convert.ToString(cmd.ExecuteScalar(), System.Globalization.CultureInfo.InvariantCulture);
        }

        public void Dispose()
        {
            Directory.Delete(Directorio, true);
        }
    }
}

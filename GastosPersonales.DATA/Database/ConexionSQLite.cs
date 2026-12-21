using System;
using System.Data.SQLite;
using System.IO;

namespace GastosPersonales.DATA.Database
{
    public sealed class ConexionSQLite
    {
        public string Ruta { get; }
        public string DirectorioRespaldos { get; }

        public ConexionSQLite() : this(Path.Combine(DirectorioLocal(), "Data", "GastosPersonales.db"),
            Path.Combine(DirectorioLocal(), "Backups")) { }

        public ConexionSQLite(string ruta, string directorioRespaldos)
        {
            Ruta = Absoluta(ruta);
            DirectorioRespaldos = Absoluta(directorioRespaldos);
            if (string.IsNullOrEmpty(Path.GetFileName(Ruta)))
                throw new ArgumentException("Se requiere un archivo.", nameof(ruta));
        }

        public bool EsPrueba { get; private set; }

        public static ConexionSQLite ParaPruebas() =>
            PerfilPruebas(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData));

        internal static ConexionSQLite PerfilPruebas(string raiz)
        {
            string dir = Path.Combine(Absoluta(raiz), "FINANCE-Pruebas-V5");
            return new ConexionSQLite(Path.Combine(dir, "Data", "sintetica.db"),
                Path.Combine(dir, "Backups")) { EsPrueba = true };
        }

        private static string DirectorioLocal()
        {
            string raiz = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            if (string.IsNullOrWhiteSpace(raiz))
                throw new InvalidOperationException("No se pudo resolver LocalApplicationData.");
            return Path.Combine(raiz, "GastosPersonales");
        }

        private static string Absoluta(string ruta)
        {
            if (string.IsNullOrWhiteSpace(ruta) || (Path.GetPathRoot(ruta) ?? "").Length < 3)
                throw new ArgumentException("Se requiere una ruta absoluta.", nameof(ruta));
            return Path.GetFullPath(ruta);
        }

        public SQLiteConnection Abrir() => Conectar(Ruta, false);

        internal static SQLiteConnection Conectar(string ruta, bool lectura)
        {
            var opciones = new SQLiteConnectionStringBuilder
            {
                DataSource = ruta, FailIfMissing = ruta != ":memory:", ReadOnly = lectura,
                Pooling = false, DefaultTimeout = 5, SetDefaults = false
            };
            var db = new SQLiteConnection(opciones.ConnectionString);
            try
            {
                db.Open();
                using (var cmd = db.CreateCommand())
                {
                    cmd.CommandText = "PRAGMA busy_timeout=5000; PRAGMA foreign_keys=ON";
                    cmd.ExecuteNonQuery();
                    cmd.CommandText = "PRAGMA foreign_keys";
                    if (Convert.ToInt32(cmd.ExecuteScalar()) != 1)
                        throw new InvalidOperationException("Claves foráneas desactivadas.");
                }
                return db;
            }
            catch
            {
                db.Dispose();
                throw;
            }
        }
    }
}

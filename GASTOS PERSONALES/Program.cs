using System;
using System.Data.SQLite;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using GastosPersonales.DATA.Database;

namespace GASTOS_PERSONALES
{
    internal static class Program
    {
        [STAThread]
        static int Main(string[] args)
        {
            if (args.Length == 1 && args[0] == "--diagnostico-sqlite")
            {
                try { return Diagnosticar(); }
                catch (Exception error)
                {
                    Console.Error.WriteLine("Diagnóstico SQLite: " + error.Message);
                    return 1;
                }
            }
            if (args.Length != 0 && args[0] == "--diagnostico-sqlite")
                return 2;

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            using (var contexto = new ContextoAplicacion(new ConexionSQLite()))
                Application.Run(contexto);
            return 0;
        }

        private static int Diagnosticar()
        {
            string carpeta = Path.Combine(Path.GetTempPath(), "gp-diagnostico-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(carpeta);
            var fabrica = new ConexionSQLite(Path.Combine(carpeta, "sintetica.db"), Path.Combine(carpeta, "Backups"));
            try
            {
                new InicializadorBaseDatos(fabrica).Inicializar();
                using (var db = fabrica.Abrir())
                using (var cmd = new SQLiteCommand("SELECT sqlite_version(), " +
                    "(SELECT user_version FROM pragma_user_version), (SELECT foreign_keys FROM pragma_foreign_keys)", db))
                using (var filas = cmd.ExecuteReader())
                using (var proceso = Process.GetCurrentProcess())
                {
                    if (!filas.Read()) return 1;
                    var motor = Version.Parse(filas.GetString(0));
                    long version = filas.GetInt64(1);
                    long fk = filas.GetInt64(2);
                    string arquitectura = Environment.Is64BitProcess ? "x64" : "x86";
                    string nativo = proceso.Modules.Cast<ProcessModule>().Single(m =>
                        m.ModuleName.Equals("SQLite.Interop.dll", StringComparison.OrdinalIgnoreCase)).FileName;
                    string esperado = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, arquitectura, "SQLite.Interop.dll");
                    Console.WriteLine("SQLite={0} proceso={1} user_version={2} foreign_keys={3} modulo={4}",
                        motor, arquitectura, version, fk, nativo);
                    return motor >= new Version(3, 37, 0) && version == 4 && fk == 1 &&
                        string.Equals(esperado, nativo, StringComparison.OrdinalIgnoreCase) ? 0 : 1;
                }
            }
            finally
            {
                File.Delete(fabrica.Ruta);
                File.Delete(fabrica.Ruta + ".init.lock");
                Directory.Delete(carpeta);
            }
        }
    }
}

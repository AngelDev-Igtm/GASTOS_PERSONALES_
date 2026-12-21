using System;
using System.Data.SQLite;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using GastosPersonales.DATA.Database;
using GastosPersonales.DATA.Repositories;
using GastosPersonales.CORE.Services;

namespace GASTOS_PERSONALES
{
    internal static class Program
    {
        [STAThread]
        static int Main(string[] args)
        {
            if (args.Length == 1 && (args[0] == "--diagnostico-sqlite" || args[0] == "--diagnostico-candidato"))
            {
                try { return Diagnosticar(args[0] == "--diagnostico-candidato"); }
                catch (Exception error)
                {
                    Console.Error.WriteLine("No se pudo verificar SQLite. " + error.GetType().Name);
                    return 1;
                }
            }
            bool pruebas = args.Length == 1 && args[0] == "--pruebas";
            if (args.Length != 0 && !pruebas)
                return 2;

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            try
            {
                var fabrica = pruebas ? ConexionSQLite.ParaPruebas() : new ConexionSQLite();
                using (new InicializadorBaseDatos(fabrica).ReservarInstancia())
                using (var contexto = new ContextoAplicacion(fabrica))
                    Application.Run(contexto);
            }
            catch (Exception error)
            {
                Trace.TraceError("FINANCE · " + error.GetType().Name);
                MessageBox.Show("No se pudo iniciar FINANCE. Comprueba si ya está abierto este perfil y revisa los permisos de almacenamiento.",
                    pruebas ? "FINANCE · PRUEBAS" : "FINANCE", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return 1;
            }
            return 0;
        }

        private static int Diagnosticar(bool candidato)
        {
            string carpeta = Path.Combine(Path.GetTempPath(), "gp-diagnostico-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(carpeta);
            var fabrica = new ConexionSQLite(Path.Combine(carpeta, "sintetica.db"), Path.Combine(carpeta, "Backups"));
            try
            {
                new InicializadorBaseDatos(fabrica).Inicializar();
                if (candidato)
                {
                    if (Properties.Resources.iconofinal == null) return 1;
                    string clave = Guid.NewGuid().ToString("N");
                    var servicio = new AutenticacionService(new UsuarioRepository(fabrica), new PasswordHasher());
                    if (servicio.ExisteUsuario()) return 1;
                    servicio.Registrar("Diagnóstico", clave, clave);
                    new InicializadorBaseDatos(fabrica).Inicializar();
                    if (!servicio.IniciarSesion("Diagnóstico", clave)) return 1;
                    servicio.CerrarSesion();
                    Console.WriteLine("Perfil temporal, icono, registro, reapertura y autenticación correctos.");
                }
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
                    return motor >= new Version(3, 37, 0) && version == 5 && fk == 1 &&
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

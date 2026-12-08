using System;
using System.Diagnostics;
using System.IO;
using System.Text;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace GastosPersonales.TESTS
{
    // Un host distinto del ejecutor MSTest usa el mismo proveedor, en la misma arquitectura.
    internal static class ProcesoSQLite
    {
        public static Process Iniciar(EntornoSQLite entorno, string programa)
        {
            string codigo = @"
$ErrorActionPreference='Stop'
try {
  [void][Reflection.Assembly]::LoadFrom((Join-Path $env:GP_LIB 'System.Data.SQLite.dll'))
  [void][Reflection.Assembly]::LoadFrom((Join-Path $env:GP_LIB 'GastosPersonales.DATA.dll'))
  $f=[GastosPersonales.DATA.Database.ConexionSQLite]::new($env:GP_DB,$env:GP_BACKUPS)
" + programa + @"
} catch { [Console]::Error.WriteLine($_.Exception.ToString()); exit 7 }";
            string ps = Path.Combine(Environment.SystemDirectory, "WindowsPowerShell", "v1.0", "powershell.exe");
            var inicio = new ProcessStartInfo(ps, "-NoLogo -NoProfile -NonInteractive -EncodedCommand " +
                Convert.ToBase64String(Encoding.Unicode.GetBytes(codigo)))
            {
                UseShellExecute = false, CreateNoWindow = true, RedirectStandardError = true
            };
            inicio.EnvironmentVariables["GP_LIB"] = AppDomain.CurrentDomain.BaseDirectory;
            inicio.EnvironmentVariables["GP_DB"] = entorno.Fabrica.Ruta;
            inicio.EnvironmentVariables["GP_BACKUPS"] = entorno.Fabrica.DirectorioRespaldos;
            inicio.EnvironmentVariables["GP_LISTO"] = Path.Combine(entorno.Directorio, "listo");
            return Process.Start(inicio);
        }

        public static void EsperarMarca(Process proceso, EntornoSQLite e)
        {
            var reloj = Stopwatch.StartNew();
            while (!File.Exists(Path.Combine(e.Directorio, "listo")))
            {
                if (proceso.HasExited)
                    Assert.Fail("El proceso terminó antes de señalar su estado: " + proceso.StandardError.ReadToEnd());
                if (reloj.ElapsedMilliseconds > 20000)
                    Assert.Fail("El proceso no señaló su estado a tiempo.");
                System.Threading.Thread.Sleep(25);
            }
        }

        public static void Terminar(Process proceso)
        {
            if (!proceso.HasExited) proceso.Kill();
            Assert.IsTrue(proceso.WaitForExit(10000));
        }
    }
}

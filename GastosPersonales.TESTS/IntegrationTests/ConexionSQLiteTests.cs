using System;
using System.Data.SQLite;
using System.Diagnostics;
using System.IO;
using GastosPersonales.DATA.Database;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace GastosPersonales.TESTS
{
    [TestClass]
    public class ConexionSQLiteTests
    {
        public TestContext TestContext { get; set; }

        [TestMethod]
        public void AperturaOrdinariaNoCreaBase()
        {
            using (var e = new EntornoSQLite())
            {
                Directory.CreateDirectory(Path.GetDirectoryName(e.Fabrica.Ruta));
                Assert.ThrowsExactly<SQLiteException>(() => e.Fabrica.Abrir());
                Assert.IsFalse(File.Exists(e.Fabrica.Ruta));
                Assert.ThrowsExactly<ArgumentException>(() => new ConexionSQLite("relativa.db", e.Directorio));
            }
        }

        [TestMethod]
        public void ConexionesIndependientesAplicanFkYPermitenRollback()
        {
            using (var e = new EntornoSQLite())
            {
                e.Inicializar();
                using (var a = e.Fabrica.Abrir())
                using (var b = e.Fabrica.Abrir())
                {
                    EntornoSQLite.Ejecutar(a, "PRAGMA foreign_keys=OFF");
                    Assert.AreEqual("1", EntornoSQLite.Valor(b, "PRAGMA foreign_keys"));
                    using (var tx = b.BeginTransaction())
                    using (var cmd = new SQLiteCommand("DELETE FROM Configuracion", b, tx))
                    {
                        cmd.ExecuteNonQuery();
                        tx.Rollback();
                    }
                    Assert.AreEqual("4", EntornoSQLite.Valor(a, "SELECT count(*) FROM Configuracion"));
                }
                File.Move(e.Fabrica.Ruta, e.Fabrica.Ruta + ".cerrada");
            }
        }

        [TestMethod]
        public void DiagnosticoWinFormsUsaProveedorDeLaArquitecturaActual()
        {
            string arquitectura = Environment.Is64BitProcess ? "x64" : "x86";
            string raiz = AppDomain.CurrentDomain.BaseDirectory;
            while (raiz != null && !File.Exists(Path.Combine(raiz, "GASTOS PERSONALES.slnx")))
                raiz = Directory.GetParent(raiz)?.FullName;
            Assert.IsNotNull(raiz, "Se requiere la solución para localizar los ejecutables de diagnóstico.");
            string exe = Path.Combine(raiz, "GASTOS PERSONALES", "bin", "Diagnostico", arquitectura, "GASTOS PERSONALES.exe");
            var inicio = new ProcessStartInfo(exe, "--diagnostico-sqlite")
            {
                UseShellExecute = false, CreateNoWindow = true, RedirectStandardOutput = true, RedirectStandardError = true
            };
            using (var proceso = Process.Start(inicio))
            {
                if (!proceso.WaitForExit(30000))
                {
                    proceso.Kill();
                    Assert.Fail("Tiempo agotado en el diagnóstico de WinForms.");
                }
                string salida = proceso.StandardOutput.ReadToEnd();
                Assert.AreEqual(0, proceso.ExitCode, proceso.StandardError.ReadToEnd());
                TestContext.WriteLine(salida.Trim());
                StringAssert.Contains(salida, "proceso=" + arquitectura + " user_version=3 foreign_keys=1");
                StringAssert.Contains(salida, "SQLite.Interop.dll");
            }
        }
    }
}

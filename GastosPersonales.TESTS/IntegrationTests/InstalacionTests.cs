using System;
using System.Diagnostics;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace GastosPersonales.TESTS
{
    [TestClass]
    public class InstalacionTests
    {
        public TestContext TestContext { get; set; }

        [TestMethod]
        public void MotorNativoAdmiteStrict()
        {
            using (var db = new BaseSintetica())
            {
                string version = db.Columna("SELECT sqlite_version()").Single();
                Assert.IsTrue(Version.Parse(version) >= new Version(3, 37, 0));
                db.Ejecutar("CREATE TABLE Prueba(valor INTEGER) STRICT");
                Assert.AreEqual(1L, db.Entero("SELECT strict FROM pragma_table_list WHERE name='Prueba'"));
                var nativo = Process.GetCurrentProcess().Modules.Cast<ProcessModule>()
                    .Single(m => m.ModuleName.Equals("SQLite.Interop.dll", StringComparison.OrdinalIgnoreCase));
                TestContext.WriteLine("SQLite {0}; proceso {1} bits; módulo {2}", version, IntPtr.Size * 8, nativo.ModuleName);
            }
        }

        [TestMethod]
        public void InstalacionTieneInventarioEIntegridadEsperados()
        {
            using (var db = new BaseSintetica())
            {
                db.Script("schema");
                Assert.AreEqual(2L, db.Entero("PRAGMA user_version"));
                Assert.AreEqual(1L, db.Entero("PRAGMA foreign_keys"));
                Assert.AreEqual(12L, db.Entero("SELECT count(*) FROM pragma_table_list WHERE strict=1"));
                Inventario(db, "table", "Categoria Configuracion Cuenta MetodoPago Movimiento PagoPrestamo PagoSuscripcion Prestamo Presupuesto Suscripcion Transferencia Usuario");
                Inventario(db, "index", "IX_Movimiento_Categoria IX_Movimiento_Cuenta IX_Movimiento_Metodo IX_Movimiento_Usuario_Fecha IX_PagoPrestamo_Cuenta IX_PagoPrestamo_Prestamo IX_Prestamo_Cuenta IX_Presupuesto_Periodo IX_Transferencia_Destino IX_Transferencia_Origen");
                Inventario(db, "trigger", "TR_Categoria_Tipo TR_Cuenta_Identidad TR_Movimiento_Cuenta_Insert TR_Movimiento_Cuenta_Update TR_Movimiento_PagoSuscripcion TR_PagoPrestamo_Insert TR_PagoPrestamo_Update TR_PagoSuscripcion_Insert TR_PagoSuscripcion_Update TR_Prestamo_Historial TR_Prestamo_Insert TR_Prestamo_Update TR_Presupuesto_Insert TR_Presupuesto_Update TR_Suscripcion_Historial TR_Transferencia_Insert TR_Transferencia_Update");
                Inventario(db, "view", "VW_DeudaPendiente VW_FlujoIngresosGastos VW_PagosSuscripcion VW_SaldoCuenta");
                CollectionAssert.AreEqual(new[] { "ok" }, db.Columna("PRAGMA integrity_check"));
                Assert.AreEqual(0L, db.Entero("SELECT count(*) FROM pragma_foreign_key_check"));
            }
        }

        private static void Inventario(BaseSintetica db, string tipo, string nombres)
        {
            CollectionAssert.AreEquivalent(nombres.Split(' '),
                db.Columna("SELECT name FROM sqlite_schema WHERE type=@p0 AND name NOT GLOB 'sqlite_*'", tipo));
        }

        [TestMethod]
        public void SemillaTiene35FilasYSuRepeticionEsIdempotente()
        {
            using (var db = new BaseSintetica())
            {
                db.Script("schema");
                for (int pasada = 0; pasada < 2; pasada++)
                {
                    db.Script("seed");
                    Assert.AreEqual(21L, db.Entero("SELECT count(*) FROM Categoria WHERE tipo='GASTO'"));
                    Assert.AreEqual(5L, db.Entero("SELECT count(*) FROM Categoria WHERE tipo='INGRESO'"));
                    Assert.AreEqual(5L, db.Entero("SELECT count(*) FROM MetodoPago"));
                    Assert.AreEqual(4L, db.Entero("SELECT count(*) FROM Configuracion"));
                    long total = 0;
                    foreach (string tabla in "Categoria Configuracion Cuenta MetodoPago Movimiento PagoPrestamo PagoSuscripcion Prestamo Presupuesto Suscripcion Transferencia Usuario".Split(' '))
                        total += db.Entero("SELECT count(*) FROM " + tabla);
                    Assert.AreEqual(35L, total);
                }
            }
        }
    }
}

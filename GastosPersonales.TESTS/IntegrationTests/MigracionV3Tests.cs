using System;
using System.IO;
using System.Data.SQLite;
using GastosPersonales.DATA.Database;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using static GastosPersonales.TESTS.EntornoSQLite;

namespace GastosPersonales.TESTS
{
    [TestClass]
    public class MigracionV3Tests
    {
        private static void Preparar(EntornoSQLite e)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(e.Fabrica.Ruta));
            using (File.Create(e.Fabrica.Ruta)) { }
            using (var db = e.Fabrica.Abrir())
            {
                Ejecutar(db, File.ReadAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "database", "schema.sql")));
                Ejecutar(db, @"INSERT INTO Usuario VALUES(1,'Temporal','prueba','local',1,CURRENT_TIMESTAMP,1);
                    INSERT INTO Categoria VALUES(7,'Prueba','INGRESO',NULL,1);
                    INSERT INTO MetodoPago VALUES(9,'Prueba',NULL,1);
                    INSERT INTO Cuenta VALUES(4,1,'A','EFECTIVO',0,'2020-01-01',NULL,1),
                        (5,1,'B','BANCARIA',200,'2020-01-01',NULL,0);
                    INSERT INTO Movimiento(id_movimiento,id_usuario,id_categoria,id_metodo,id_cuenta,tipo,monto_centimos,fecha,descripcion)
                        VALUES(41,1,7,9,4,'INGRESO',700,'2020-01-01','Prueba');
                    INSERT INTO Transferencia VALUES(42,4,5,100,'2020-01-01','Prueba');");
            }
        }

        private static void VerificarDatos(SQLiteConnection db, string version)
        {
            Assert.AreEqual(version, Valor(db, "PRAGMA user_version"));
            Assert.AreEqual("1", Valor(db, "PRAGMA foreign_keys"));
            Assert.AreEqual("ok", Valor(db, "PRAGMA integrity_check"));
            Assert.AreEqual("0", Valor(db, "SELECT count(*) FROM pragma_foreign_key_check"));
            Assert.AreEqual("600", Valor(db, "SELECT saldo_centimos FROM VW_SaldoCuenta WHERE id_cuenta=4"));
            Assert.AreEqual("300", Valor(db, "SELECT saldo_centimos FROM VW_SaldoCuenta WHERE id_cuenta=5 AND estado=0"));
            Assert.AreEqual("Prueba", Valor(db, "SELECT descripcion FROM Movimiento WHERE id_movimiento=41 AND id_categoria=7 AND id_metodo=9 AND id_cuenta=4"));
            Assert.AreEqual("100", Valor(db, "SELECT monto_centimos FROM Transferencia WHERE id_transferencia=42 AND id_cuenta_origen=4 AND id_cuenta_destino=5"));
        }

        [TestMethod]
        public void ConservaV2VerificaCopiaYPermiteRegularizarCuentaHeredada()
        {
            using (var e = new EntornoSQLite())
            {
                Preparar(e);
                var copia = new ConexionSQLite(e.Inicializar(), e.Directorio);
                using (var db = copia.Abrir()) VerificarDatos(db, "2");
                using (var db = e.Fabrica.Abrir())
                {
                    VerificarDatos(db, "5");
                    Assert.AreEqual("0", Valor(db, "SELECT count(*) FROM OrdenFinanciero"));
                }
                var repo = new GastosPersonales.DATA.Repositories.CuentaRepository(e.Fabrica);
                repo.Reactivar(1, 5, repo.BuscarPorId(1, 5).Revision);
                Assert.AreEqual(3m, repo.ObtenerSaldo(1, 5));
                Assert.IsTrue(repo.BuscarPorId(1, 5).Estado);
                var movimientos = new GastosPersonales.DATA.Repositories.MovimientoRepository(e.Fabrica);
                var error = Assert.ThrowsExactly<InvalidOperationException>(() => movimientos.Rectificar(1, 41, 0,
                    new GastosPersonales.CORE.Models.Movimiento(1,4,7,9,"INGRESO",8,new DateTime(2020,1,1),"Cambio"),"Orden incierto"));
                StringAssert.Contains(error.Message, "anteriores a V3");
                Assert.IsEmpty(movimientos.Historial(1, 41));
                Assert.IsNull(e.Inicializar());
            }
        }

        [TestMethod]
        public void FalloAntesDeConfirmarRevierteV2YPermiteReintentar()
        {
            using (var e = new EntornoSQLite())
            {
                Preparar(e);
                var error = Assert.ThrowsExactly<InvalidOperationException>(() => e.Inicializar(fase =>
                {
                    if (fase == "validando V3") throw new IOException("Fallo controlado");
                }));
                Assert.IsInstanceOfType<IOException>(error.InnerException);
                using (var db = e.Fabrica.Abrir())
                {
                    VerificarDatos(db, "2");
                    Assert.AreEqual("0", Valor(db, "SELECT count(*) FROM sqlite_schema WHERE name='AuditoriaFinanciera'"));
                }
                Assert.IsNotNull(e.Inicializar());
                using (var db = e.Fabrica.Abrir()) VerificarDatos(db, "5");
            }
        }

        [TestMethod]
        public void CadenaDesdeV1RespaldaCadaEtapa()
        {
            using (var e = new EntornoSQLite())
            {
                e.PrepararV1();
                using (var db = e.Fabrica.Abrir()) Ejecutar(db, "INSERT INTO Configuracion VALUES('dato','heredado')");
                e.Inicializar();
                foreach (string v in new[] { "1", "2", "3", "4" })
                {
                    string ruta = Directory.GetFiles(e.Fabrica.DirectorioRespaldos, "*-v" + v + "-*.db")[0];
                    using (var db = new ConexionSQLite(ruta, e.Directorio).Abrir())
                    {
                        Assert.AreEqual(v, Valor(db, "PRAGMA user_version"));
                        Assert.AreEqual("heredado", Valor(db, "SELECT valor FROM Configuracion WHERE clave='dato'"));
                    }
                }
                using (var db = e.Fabrica.Abrir()) InicializadorBaseDatos.Verificar(db, 5);
            }
        }

        [TestMethod]
        public void EsquemaV3AdulteradoSeRechaza()
        {
            using (var e = new EntornoSQLite())
            {
                e.Inicializar();
                using (var db = e.Fabrica.Abrir()) Ejecutar(db,"DROP TRIGGER TR_Movimiento_Auditar");
                Assert.ThrowsExactly<InvalidDataException>(() => e.Inicializar());
            }
        }
    }
}

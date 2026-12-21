using System;
using System.IO;
using GastosPersonales.DATA.Database;
using GastosPersonales.DATA.Repositories;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using static GastosPersonales.TESTS.EntornoSQLite;

namespace GastosPersonales.TESTS
{
    [TestClass]
    public class MigracionDia4Tests
    {
        private static string Sql(string nombre) => File.ReadAllText(
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"database",nombre+".sql"));

        [TestMethod]
        public void ConservaV3ConPagosRespaldaRevierteYReintenta()
        {
            using (var e=new EntornoSQLite())
            {
                Directory.CreateDirectory(Path.GetDirectoryName(e.Fabrica.Ruta));
                using (File.Create(e.Fabrica.Ruta)) { }
                using (var db=e.Fabrica.Abrir())
                {
                    Ejecutar(db,Sql("schema"));
                    Ejecutar(db,Sql("migration_002_to_003"));
                    Ejecutar(db,@"INSERT INTO Usuario VALUES(1,'Temporal','prueba','local',1,CURRENT_TIMESTAMP,1);
                        INSERT INTO Categoria(id_categoria,nombre,tipo) VALUES(7,'Prueba','GASTO');
                        INSERT INTO MetodoPago(id_metodo,nombre) VALUES(9,'Prueba');
                        INSERT INTO Cuenta(id_cuenta,id_usuario,nombre,tipo,saldo_inicial_centimos,fecha_apertura)
                            VALUES(4,1,'A','EFECTIVO',10000,'2020-01-01');
                        INSERT INTO Movimiento(id_movimiento,id_usuario,id_categoria,id_metodo,id_cuenta,tipo,monto_centimos,fecha,descripcion)
                            VALUES(41,1,7,9,4,'GASTO',700,'2020-01-01','Prueba');
                        INSERT INTO Suscripcion(id_suscripcion,id_usuario,id_categoria,nombre,frecuencia,proximo_vencimiento)
                            VALUES(2,1,7,'Prueba','MENSUAL','2020-02-15');
                        INSERT INTO PagoSuscripcion(id_pago_suscripcion,id_suscripcion,id_movimiento,periodo)
                            VALUES(3,2,41,'2020-01');
                        INSERT INTO Prestamo(id_prestamo,id_usuario,id_cuenta,entidad,capital_centimos,fecha_desembolso)
                            VALUES(1,1,4,'Prueba',900,'2020-01-10');
                        INSERT INTO PagoPrestamo(id_prestamo,id_cuenta,id_metodo,fecha_pago,capital_pagado_centimos)
                            VALUES(1,4,9,'2020-01-15',200);");
                }
                var error=Assert.ThrowsExactly<InvalidOperationException>(()=>e.Inicializar(fase=>
                {
                    if (fase=="validando V4") throw new IOException("Interrupción sintética");
                }));
                Assert.IsInstanceOfType<IOException>(error.InnerException);
                using (var db=e.Fabrica.Abrir())
                {
                    Assert.AreEqual("3",Valor(db,"PRAGMA user_version"));
                    Assert.AreEqual("0",Valor(db,"SELECT count(*) FROM sqlite_schema WHERE name='RegistroServicio'"));
                }
                var copia=new ConexionSQLite(e.Inicializar(),e.Directorio);
                using (var db=copia.Abrir())
                {
                    Assert.AreEqual("3",Valor(db,"PRAGMA user_version"));
                    Assert.AreEqual("ok",Valor(db,"PRAGMA integrity_check"));
                    Assert.AreEqual("10000",Valor(db,"SELECT saldo_centimos FROM VW_SaldoCuenta"));
                }
                using (var db=e.Fabrica.Abrir())
                {
                    Assert.AreEqual("5",Valor(db,"PRAGMA user_version"));
                    Assert.AreEqual("1",Valor(db,"SELECT count(*) FROM RegistroServicio WHERE id_movimiento=41 AND vencimiento IS NULL"));
                    Assert.AreEqual("0",Valor(db,"SELECT count(*) FROM pragma_foreign_key_check"));
                    Ejecutar(db,Sql("verify"));
                }
                var f=new PlanRepository(e.Fabrica).Leer(1);
                Assert.HasCount(2,f.Pagos);
                Assert.AreEqual(100m,f.Disponible);
                Assert.AreEqual(7m,f.Deuda);
                Assert.IsNull(e.Inicializar());
            }
        }

        [TestMethod]
        public void CalidadDia4V3DesbordadaNoSePublicaComoV4()
        {
            using (var e=new EntornoSQLite())
            {
                Directory.CreateDirectory(Path.GetDirectoryName(e.Fabrica.Ruta));
                using (File.Create(e.Fabrica.Ruta)) { }
                using (var db=e.Fabrica.Abrir())
                {
                    Ejecutar(db,Sql("schema"));
                    Ejecutar(db,Sql("migration_002_to_003"));
                    Ejecutar(db,@"INSERT INTO Usuario VALUES(1,'Temporal','prueba','local',1,CURRENT_TIMESTAMP,1);
                        INSERT INTO Cuenta(id_cuenta,id_usuario,nombre,tipo,saldo_inicial_centimos,fecha_apertura)
                            VALUES(1,1,'Temporal','EFECTIVO',0,'2020-01-01');
                        INSERT INTO Prestamo(id_usuario,id_cuenta,entidad,capital_centimos,interes_total_centimos,fecha_desembolso)
                            VALUES(1,1,'Ensayo',1,9223372036854775807,'2020-01-01');");
                }
                var error=Assert.ThrowsExactly<InvalidOperationException>(()=>e.Inicializar());
                Assert.IsInstanceOfType<InvalidDataException>(error.InnerException);
                using (var db=e.Fabrica.Abrir())
                {
                    Assert.AreEqual("3",Valor(db,"PRAGMA user_version"));
                    Assert.AreEqual("0",Valor(db,"SELECT count(*) FROM sqlite_schema WHERE name='RevisionPlan'"));
                    Assert.AreEqual("9223372036854775807",Valor(db,"SELECT interes_total_centimos FROM Prestamo"));
                }
            }
        }
    }
}

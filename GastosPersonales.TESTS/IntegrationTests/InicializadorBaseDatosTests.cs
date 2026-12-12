using System;
using System.Data.SQLite;
using System.IO;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using static GastosPersonales.TESTS.EntornoSQLite;

namespace GastosPersonales.TESTS
{
    [TestClass]
    public class InicializadorBaseDatosTests
    {
        [TestMethod]
        public void PublicaCatalogosCompletosYRespetaEdicionesEnV2()
        {
            using (var e = new EntornoSQLite())
            {
                Assert.IsNull(e.Inicializar());
                using (var db = e.Fabrica.Abrir())
                {
                    Assert.AreEqual("3", Valor(db, "PRAGMA user_version"));
                    Assert.AreEqual("35", Valor(db, "SELECT (SELECT count(*) FROM Categoria)+(SELECT count(*) FROM MetodoPago)+(SELECT count(*) FROM Configuracion)"));
                    Assert.AreEqual("26", Valor(db, "SELECT count(*) FROM Categoria WHERE descripcion IS NULL AND estado=1"));
                    Assert.AreEqual("5", Valor(db, "SELECT count(*) FROM MetodoPago WHERE nombre IN ('Efectivo','Yape','Plin','Tarjeta de débito','Transferencia bancaria')"));
                    Assert.AreEqual("PEN", Valor(db, "SELECT valor FROM Configuracion WHERE clave='moneda'"));
                    Ejecutar(db, "UPDATE Configuracion SET valor=@p0 WHERE clave='tema'; DELETE FROM Categoria WHERE nombre=@p1",
                        "personalizado", "Gimnasio");
                }
                Assert.IsNull(e.Inicializar());
                using (var db = e.Fabrica.Abrir())
                {
                    Assert.AreEqual("personalizado", Valor(db, "SELECT valor FROM Configuracion WHERE clave='tema'"));
                    Assert.AreEqual("25", Valor(db, "SELECT count(*) FROM Categoria"));
                }
                Assert.IsFalse(Directory.Exists(e.Fabrica.DirectorioRespaldos));
            }
        }

        [TestMethod]
        public void MigraConRespaldoVerificadoYReabreComoV2()
        {
            using (var e = new EntornoSQLite())
            {
                e.PrepararV1();
                using (var db = e.Fabrica.Abrir())
                    Ejecutar(db, "INSERT INTO Configuracion VALUES(@p0,@p1)", "marca", "heredada");
                string respaldo = e.Inicializar();
                Assert.AreEqual(e.Fabrica.DirectorioRespaldos, Path.GetDirectoryName(respaldo));
                var copia = new GastosPersonales.DATA.Database.ConexionSQLite(respaldo, e.Directorio);
                using (var db = copia.Abrir())
                {
                    Assert.AreEqual("1", Valor(db, "PRAGMA user_version"));
                    Assert.AreEqual("ok", Valor(db, "PRAGMA integrity_check"));
                    Assert.AreEqual("heredada", Valor(db, "SELECT valor FROM Configuracion WHERE clave='marca'"));
                }
                Assert.IsNull(e.Inicializar());
                using (var db = e.Fabrica.Abrir())
                {
                    Assert.AreEqual("3", Valor(db, "PRAGMA user_version"));
                    Assert.AreEqual("heredada", Valor(db, "SELECT valor FROM Configuracion WHERE clave='marca'"));
                    Assert.AreEqual("1", Valor(db, "SELECT count(*) FROM Configuracion"));
                }
            }
        }

        [TestMethod]
        [DataRow("movimiento")]
        [DataRow("wal")]
        [DataRow("catalogo")]
        public void RechazaV1IncompatibleAntesDeRespaldar(string motivo)
        {
            using (var e = new EntornoSQLite())
            {
                e.PrepararV1();
                using (var db = e.Fabrica.Abrir())
                {
                    if (motivo == "wal") Assert.AreEqual("wal", Valor(db, "PRAGMA journal_mode=WAL"));
                    if (motivo == "catalogo") Ejecutar(db, "DROP TRIGGER TR_Categoria_Tipo");
                    if (motivo == "movimiento")
                        Ejecutar(db, "INSERT INTO Usuario(id_usuario,nombre_usuario,password_hash,password_salt,iteraciones) VALUES(1,@p0,@p1,@p2,1);" +
                            "INSERT INTO Categoria(nombre,tipo) VALUES(@p3,@p4); INSERT INTO MetodoPago(nombre) VALUES(@p3);" +
                            "INSERT INTO Movimiento(id_usuario,id_categoria,id_metodo,tipo,monto_centimos,fecha,descripcion) VALUES(1,1,1,@p4,101,@p5,@p3)",
                            "simulado", "hash_demo", "salt_demo", "Ejemplo", "GASTO", "2026-01-01");
                }
                byte[] antes = File.ReadAllBytes(e.Fabrica.Ruta);
                Assert.ThrowsExactly<InvalidDataException>(() => e.Inicializar());
                CollectionAssert.AreEqual(antes, File.ReadAllBytes(e.Fabrica.Ruta));
                Assert.IsFalse(Directory.Exists(e.Fabrica.DirectorioRespaldos));
            }
        }

        [TestMethod]
        [DataRow(0)]
        [DataRow(3)]
        public void RechazaVersionDesconocidaSinReemplazo(int version)
        {
            using (var e = new EntornoSQLite())
            {
                e.PrepararV1();
                using (var db = e.Fabrica.Abrir()) Ejecutar(db, version == 0 ? "PRAGMA user_version=0" : "PRAGMA user_version=3");
                byte[] antes = File.ReadAllBytes(e.Fabrica.Ruta);
                Assert.ThrowsExactly<InvalidDataException>(() => e.Inicializar());
                CollectionAssert.AreEqual(antes, File.ReadAllBytes(e.Fabrica.Ruta));
            }
        }

        [TestMethod]
        [DataRow("vacio")]
        [DataRow("danado")]
        [DataRow("inaccesible")]
        public void ErrorDeArchivoNoInstalaEncima(string escenario)
        {
            using (var e = new EntornoSQLite())
            {
                Directory.CreateDirectory(Path.GetDirectoryName(e.Fabrica.Ruta));
                byte[] datos = escenario == "vacio" ? new byte[0] : new byte[200];
                File.WriteAllBytes(e.Fabrica.Ruta, datos);
                if (escenario == "vacio")
                    Assert.ThrowsExactly<InvalidDataException>(() => e.Inicializar());
                else if (escenario == "danado")
                    Assert.ThrowsExactly<SQLiteException>(() => e.Inicializar());
                else
                    using (File.Open(e.Fabrica.Ruta, FileMode.Open, FileAccess.ReadWrite, FileShare.None))
                        Assert.Throws<Exception>(() => e.Inicializar());
                CollectionAssert.AreEqual(datos, File.ReadAllBytes(e.Fabrica.Ruta));
            }
        }

        [TestMethod]
        [DataRow("formato")]
        [DataRow("literal")]
        [DataRow("restriccion")]
        public void ComparaDefinicionesYRespetaLaSemantica(string variante)
        {
            using (var e = new EntornoSQLite())
            {
                Directory.CreateDirectory(Path.GetDirectoryName(e.Fabrica.Ruta));
                using (File.Create(e.Fabrica.Ruta)) { }
                string ddl = File.ReadAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "database", "schema.sql"));
                string modificado;
                if (variante == "formato") modificado = ddl.Replace("CHECK (estado IN", "CHECK  (  estado IN");
                else if (variante == "literal") modificado = ddl.Replace("La categoria debe ser de gasto", "La  categoria debe ser de gasto");
                else modificado = ddl.Replace("CHECK (monto_centimos > 0)", "CHECK (monto_centimos >= 0)");
                Assert.AreNotEqual(ddl, modificado);
                using (var db = e.Fabrica.Abrir()) Ejecutar(db, modificado);
                var antes = File.ReadAllBytes(e.Fabrica.Ruta);
                if (variante == "formato")
                {
                    using (var db = e.Fabrica.Abrir())
                        GastosPersonales.DATA.Database.InicializadorBaseDatos.Verificar(db, 2);
                    CollectionAssert.AreEqual(antes, File.ReadAllBytes(e.Fabrica.Ruta));
                    string respaldo = e.Inicializar();
                    Assert.IsTrue(File.Exists(respaldo));
                    using (var db = e.Fabrica.Abrir()) Assert.AreEqual("3", Valor(db, "PRAGMA user_version"));
                    return;
                }
                else Assert.ThrowsExactly<InvalidDataException>(() => e.Inicializar());
                CollectionAssert.AreEqual(antes, File.ReadAllBytes(e.Fabrica.Ruta));
            }
        }

        [TestMethod]
        public void SemillaConCantidadCorrectaYValorAlteradoNoSePublica()
        {
            using (var e = new EntornoSQLite())
            {
                Assert.ThrowsExactly<InvalidDataException>(() => e.Inicializar(etapa =>
                {
                    if (etapa != "semilla aplicada") return;
                    string archivo = Directory.GetFiles(Path.GetDirectoryName(e.Fabrica.Ruta), "*.tmp")[0];
                    var fabrica = new GastosPersonales.DATA.Database.ConexionSQLite(archivo, e.Fabrica.DirectorioRespaldos);
                    using (var db = fabrica.Abrir())
                        Ejecutar(db, "UPDATE Configuracion SET valor=@p0 WHERE clave=@p1", "alterado", "idioma");
                }));
                Assert.IsFalse(File.Exists(e.Fabrica.Ruta));
                Assert.IsEmpty(Directory.GetFiles(Path.GetDirectoryName(e.Fabrica.Ruta), "*.tmp"));
            }
        }

        [TestMethod]
        public void FalloEnLimpiezaPreservaExcepcionOriginal()
        {
            using (var e = new EntornoSQLite())
            {
                FileStream bloqueo = null;
                var original = new InvalidOperationException("Interrupción sintética");
                try
                {
                    var error = Assert.ThrowsExactly<InvalidOperationException>(() => e.Inicializar(etapa =>
                    {
                        if (etapa != "instalación verificada") return;
                        string archivo = Directory.GetFiles(Path.GetDirectoryName(e.Fabrica.Ruta), "*.tmp")[0];
                        bloqueo = File.Open(archivo, FileMode.Open, FileAccess.Read, FileShare.None);
                        throw original;
                    }));
                    Assert.AreSame(original, error);
                    Assert.IsInstanceOfType<IOException>(error.Data["ErrorLimpiezaTemporal"]);
                    Assert.IsFalse(File.Exists(e.Fabrica.Ruta));
                }
                finally { bloqueo?.Dispose(); }
            }
        }

        [TestMethod]
        public void EscritorExternoImpideMigrarSinAlterarV1()
        {
            using (var e = new EntornoSQLite())
            {
                e.PrepararV1();
                using (var hijo = ProcesoSQLite.Iniciar(e, @"
  $db=$f.Abrir()
  $cmd=$db.CreateCommand(); $cmd.CommandText='BEGIN IMMEDIATE'; [void]$cmd.ExecuteNonQuery()
  [IO.File]::WriteAllText($env:GP_LISTO,'1'); [Threading.Thread]::Sleep(60000)"))
                {
                    try
                    {
                        ProcesoSQLite.EsperarMarca(hijo, e);
                        var error = Assert.ThrowsExactly<SQLiteException>(() => e.Inicializar());
                        Assert.IsTrue(error.ResultCode == SQLiteErrorCode.Busy || error.ResultCode == SQLiteErrorCode.Locked);
                        Assert.IsFalse(Directory.Exists(e.Fabrica.DirectorioRespaldos));
                    }
                    finally { ProcesoSQLite.Terminar(hijo); }
                }
                using (var db = e.Fabrica.Abrir()) Assert.AreEqual("1", Valor(db, "PRAGMA user_version"));
            }
        }

        [TestMethod]
        public void FalloDeRespaldoMantieneV1()
        {
            using (var e = new EntornoSQLite())
            {
                e.PrepararV1();
                File.WriteAllText(e.Fabrica.DirectorioRespaldos, "obstáculo sintético");
                var antes = File.ReadAllBytes(e.Fabrica.Ruta);
                Assert.Throws<IOException>(() => e.Inicializar());
                CollectionAssert.AreEqual(antes, File.ReadAllBytes(e.Fabrica.Ruta));
            }
        }

        [TestMethod]
        public void FalloPosteriorComunicaRespaldoYConservaV2()
        {
            using (var e = new EntornoSQLite())
            {
                e.PrepararV1();
                var error = Assert.ThrowsExactly<InvalidOperationException>(() => e.Inicializar(etapa =>
                {
                    if (etapa == "migración aplicada") throw new InvalidDataException("Fallo simulado");
                }));
                Assert.IsInstanceOfType<InvalidDataException>(error.InnerException);
                StringAssert.Contains(error.Message, Directory.GetFiles(e.Fabrica.DirectorioRespaldos, "*.db")[0]);
                using (var db = e.Fabrica.Abrir()) Assert.AreEqual("2", Valor(db, "PRAGMA user_version"));
            }
        }

        [TestMethod]
        public void ColisionAlPublicarRespetaDestinoAjeno()
        {
            using (var e = new EntornoSQLite())
            {
                Assert.Throws<IOException>(() => e.Inicializar(etapa =>
                {
                    if (etapa == "instalación verificada") File.WriteAllText(e.Fabrica.Ruta, "otro archivo");
                }));
                Assert.AreEqual("otro archivo", File.ReadAllText(e.Fabrica.Ruta));
                Assert.IsEmpty(Directory.GetFiles(Path.GetDirectoryName(e.Fabrica.Ruta), "*.tmp"));
            }
        }

        [TestMethod]
        [DataRow("esquema creado")]
        [DataRow("instalación verificada")]
        public void InterrupcionRealNoPublicaInstalacionParcial(string fase)
        {
            using (var e = new EntornoSQLite())
            using (var hijo = ProcesoSQLite.Iniciar(e, @"
  $t=[GastosPersonales.DATA.Database.InicializadorBaseDatos]
  $ctor=$t.GetConstructors([Reflection.BindingFlags]'Instance,NonPublic')[0]
  $callback=[Action[string]]{param($fase) if($fase -eq '" + fase + @"'){
      [IO.File]::WriteAllText($env:GP_LISTO,'1'); [Threading.Thread]::Sleep(60000)
  }}
  $ctor.Invoke(@($f,$callback)).Inicializar()"))
            {
                try
                {
                    ProcesoSQLite.EsperarMarca(hijo, e);
                    Assert.IsFalse(File.Exists(e.Fabrica.Ruta));
                }
                finally { ProcesoSQLite.Terminar(hijo); }
                Assert.IsNull(e.Inicializar());
                using (var db = e.Fabrica.Abrir()) Assert.AreEqual("3", Valor(db, "PRAGMA user_version"));
            }
        }

        [TestMethod]
        public void BloqueoExclusivoImpideEscrituraDesdeOtroProceso()
        {
            using (var e = new EntornoSQLite())
            {
                e.PrepararV1();
                bool comprobado = false;
                e.Inicializar(etapa =>
                {
                    if (etapa != "origen exclusivo") return;
                    using (var hijo = ProcesoSQLite.Iniciar(e, @"
  try {
    $db=$f.Abrir()
    $cmd=$db.CreateCommand(); $cmd.CommandTimeout=1; $cmd.CommandText='BEGIN IMMEDIATE'
    [void]$cmd.ExecuteNonQuery(); exit 6
  } catch {
    $errorSql=$_.Exception.GetBaseException()
    if ($errorSql.ResultCode -in 'Busy','Locked') {exit 0}; throw
  }"))
                    {
                        try
                        {
                            Assert.IsTrue(hijo.WaitForExit(20000));
                            Assert.AreEqual(0, hijo.ExitCode, hijo.StandardError.ReadToEnd());
                            comprobado = true;
                        }
                        finally { ProcesoSQLite.Terminar(hijo); }
                    }
                });
                Assert.IsTrue(comprobado);
            }
        }
    }
}

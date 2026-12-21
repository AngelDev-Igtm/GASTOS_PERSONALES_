using System;
using System.Data.SQLite;
using System.IO;
using System.Linq;
using GastosPersonales.CORE.Services;
using GastosPersonales.DATA.Database;
using GastosPersonales.DATA.Repositories;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using static GastosPersonales.TESTS.EntornoSQLite;

namespace GastosPersonales.TESTS
{
    [TestClass]
    [DoNotParallelize]
    public class RecuperacionDia5Tests
    {
        private const string Clave="Prueba local no reutilizable";
        private const string Nueva="Otra clave solo sintetica";
        private static AutenticacionService Abrir(EntornoSQLite e)
        {
            e.Inicializar();
            var acceso=new AutenticacionService(new UsuarioRepository(e.Fabrica),new PasswordHasher());
            acceso.Registrar("Ensayo",Clave,Clave);
            Assert.IsTrue(acceso.IniciarSesion("Ensayo",Clave));
            return acceso;
        }

        [TestMethod]
        public void Dia5CopiaAnteriorAlCambioConservaLaClaveNueva()
        {
            using (var e=new EntornoSQLite())
            {
                var acceso=Abrir(e);
                var motor=new InicializadorBaseDatos(e.Fabrica);
                string archivo=Path.Combine(e.Directorio,"local.db");
                var repo=new UsuarioRepository(e.Fabrica);
                var antes=repo.BuscarPorNombre("Ensayo");
                Assert.ThrowsExactly<InvalidOperationException>(()=>acceso.CambiarPassword("errónea",Nueva,Nueva));
                Assert.ThrowsExactly<ArgumentException>(()=>acceso.CambiarPassword(Clave,Nueva,Clave));
                motor.CrearRespaldo(acceso,Clave,archivo);
                Assert.IsTrue(File.GetAccessControl(archivo).AreAccessRulesProtected);
                Assert.ThrowsExactly<ArgumentException>(()=>motor.CrearRespaldo(acceso,Clave,archivo));
                acceso.CambiarPassword(Clave,Nueva,Nueva);
                Assert.IsFalse(acceso.SesionActiva);
                Assert.AreNotEqual(antes.password_salt,repo.BuscarPorNombre("Ensayo").password_salt);
                Assert.ThrowsExactly<InvalidOperationException>(()=>repo.Cambiar(antes,antes));
                Assert.IsFalse(acceso.IniciarSesion("Ensayo",Clave));
                Assert.IsTrue(acceso.IniciarSesion("Ensayo",Nueva));
                using (var db=e.Fabrica.Abrir()) Ejecutar(db,"UPDATE Configuracion SET valor='posterior' WHERE clave='tema'");
                Assert.ThrowsExactly<InvalidOperationException>(()=>motor.Restaurar(acceso,Nueva,archivo,"incorrecta"));
                string preventiva=motor.Restaurar(acceso,Nueva,archivo,Clave);
                Assert.IsFalse(acceso.SesionActiva);
                Assert.IsNull(e.Inicializar());
                Assert.IsTrue(acceso.IniciarSesion("Ensayo",Nueva));
                using (var db=e.Fabrica.Abrir()) Assert.AreNotEqual("posterior",Valor(db,"SELECT valor FROM Configuracion WHERE clave='tema'"));
                using (var db=ConexionSQLite.Conectar(preventiva,true))
                {
                    InicializadorBaseDatos.Verificar(db,5);
                    Assert.AreEqual("posterior",Valor(db,"SELECT valor FROM Configuracion WHERE clave='tema'"));
                }
            }
        }

        [TestMethod]
        public void Dia5RestauracionInterrumpidaRecuperaElOriginal()
        {
            using (var e=new EntornoSQLite())
            {
                var acceso=Abrir(e);
                bool inducido=false;
                var motor=new InicializadorBaseDatos(e.Fabrica,fase=>
                {
                    if (fase=="restauración aplicada") { inducido=true; throw new IOException("Interrupción sintética"); }
                });
                string archivo=Path.Combine(e.Directorio,"local.db");
                motor.CrearRespaldo(acceso,Clave,archivo);
                using (var db=e.Fabrica.Abrir()) Ejecutar(db,"UPDATE Configuracion SET valor='preservar' WHERE clave='tema'");
                var error=Assert.ThrowsExactly<InvalidOperationException>(()=>motor.Restaurar(acceso,Clave,archivo,Clave));
                Assert.IsTrue(inducido);
                StringAssert.Contains(error.Message,"Se recuperó");
                using (var db=e.Fabrica.Abrir())
                {
                    Assert.AreEqual("preservar",Valor(db,"SELECT valor FROM Configuracion WHERE clave='tema'"));
                    InicializadorBaseDatos.Verificar(db,5);
                }
                Assert.HasCount(1,Directory.GetFiles(e.Fabrica.DirectorioRespaldos,"*.db"));
                Assert.IsEmpty(Directory.GetDirectories(Path.GetDirectoryName(e.Fabrica.Ruta),"restaurar-*"));
            }
        }

        [TestMethod]
        public void Dia5BloqueaArchivoCorruptoAjenoIncompatibleYSinSesion()
        {
            using (var e=new EntornoSQLite())
            {
                var acceso=Abrir(e);
                var motor=new InicializadorBaseDatos(e.Fabrica);
                string archivo=Path.Combine(e.Directorio,"incompatible.db");
                File.WriteAllBytes(archivo,Enumerable.Repeat((byte)37,4096).ToArray());
                Assert.ThrowsExactly<SQLiteException>(()=>motor.Restaurar(acceso,Clave,archivo,Clave));
                File.WriteAllBytes(archivo,new byte[0]);
                using (var db=ConexionSQLite.Conectar(archivo,false)) Ejecutar(db,"CREATE TABLE Otra(x INTEGER); PRAGMA user_version=5");
                Assert.ThrowsExactly<InvalidDataException>(()=>motor.Restaurar(acceso,Clave,archivo,Clave));
                Assert.ThrowsExactly<ArgumentException>(()=>motor.Restaurar(acceso,Clave,e.Fabrica.Ruta,Clave));
                Assert.ThrowsExactly<ArgumentException>(()=>motor.CrearRespaldo(acceso,Clave,"relativo.db"));
                Assert.ThrowsExactly<InvalidOperationException>(()=>motor.CrearRespaldo(acceso,"incorrecta",Path.Combine(e.Directorio,"fallido.db")));
                acceso.CerrarSesion();
                Assert.ThrowsExactly<InvalidOperationException>(()=>motor.Restaurar(acceso,Clave,archivo,Clave));
                Assert.IsTrue(acceso.IniciarSesion("Ensayo",Clave));
                Assert.IsNull(e.Inicializar());
            }
        }

        [TestMethod]
        public void Dia5V4ConAuditoriaRevierteLuegoMigraYAdmiteRestauracion()
        {
            using (var e=new EntornoSQLite())
            {
                Directory.CreateDirectory(Path.GetDirectoryName(e.Fabrica.Ruta));
                using (File.Create(e.Fabrica.Ruta)) { }
                using (var db=e.Fabrica.Abrir())
                {
                    foreach (var nombre in new[]{"schema","seed","migration_002_to_003","migration_003_to_004"})
                        Ejecutar(db,File.ReadAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"database",nombre+".sql")));
                    InicializadorBaseDatos.Verificar(db,4);
                }
                var acceso=new AutenticacionService(new UsuarioRepository(e.Fabrica),new PasswordHasher());
                acceso.Registrar("Ensayo",Clave,Clave);
                using (var db=e.Fabrica.Abrir())
                    Ejecutar(db,@"INSERT INTO Cuenta(id_usuario,nombre,tipo,saldo_inicial_centimos,fecha_apertura)
                        VALUES(1,'Origen','EFECTIVO',50000,'2020-01-01');
                        INSERT INTO Movimiento(id_usuario,id_cuenta,id_categoria,id_metodo,tipo,monto_centimos,fecha,descripcion)
                        SELECT 1,1,min(id_categoria),(SELECT min(id_metodo) FROM MetodoPago),'GASTO',8000,'2020-02-01','Prueba'
                        FROM Categoria WHERE tipo='GASTO';
                        UPDATE Movimiento SET version=1,motivo='Corrección',monto_centimos=10000;");
                Assert.ThrowsExactly<InvalidOperationException>(()=>e.Inicializar(fase=>
                {
                    if (fase=="validando V5") throw new IOException("Interrupción");
                }));
                using (var db=e.Fabrica.Abrir()) InicializadorBaseDatos.Verificar(db,4);
                string respaldo=e.Inicializar();
                Assert.IsTrue(acceso.IniciarSesion("Ensayo",Clave));
                var movimientos=new MovimientoService(new MovimientoRepository(e.Fabrica),acceso);
                Assert.HasCount(1,movimientos.Historial(1));
                movimientos.Eliminar(1,1,"Duplicado");
                Assert.IsEmpty(movimientos.Listar());
                new InicializadorBaseDatos(e.Fabrica).Restaurar(acceso,Clave,respaldo,Clave);
                using (var db=e.Fabrica.Abrir())
                {
                    InicializadorBaseDatos.Verificar(db,5);
                    Assert.AreEqual("40000",Valor(db,"SELECT saldo_centimos FROM VW_SaldoCuenta"));
                    Assert.AreEqual("1",Valor(db,"SELECT count(*) FROM AuditoriaFinanciera"));
                }
                using (var db=ConexionSQLite.Conectar(respaldo,true)) InicializadorBaseDatos.Verificar(db,4);
            }
        }

        [TestMethod]
        public void EmergenciaExigeProcedenciaCredencialesYDano()
        {
            using (var e=new EntornoSQLite())
            using (var otro=new EntornoSQLite())
            {
                var acceso=Abrir(e);
                var motor=new InicializadorBaseDatos(e.Fabrica);
                string archivo=Path.Combine(e.Directorio,"local.db"), ajeno=Path.Combine(otro.Directorio,"otro.db");
                motor.CrearRespaldo(acceso,Clave,archivo);
                acceso.CerrarSesion();
                new InicializadorBaseDatos(otro.Fabrica).CrearRespaldo(Abrir(otro),Clave,ajeno);
                Assert.ThrowsExactly<InvalidOperationException>(()=>motor.Recuperar(archivo,"Ensayo",Clave));
                var dano=Enumerable.Repeat((byte)42,4096).ToArray();
                File.WriteAllBytes(e.Fabrica.Ruta,dano);
                Assert.IsTrue(motor.AdmiteRecuperacion());
                Assert.ThrowsExactly<InvalidDataException>(()=>motor.Recuperar(ajeno,"Ensayo",Clave));
                Assert.ThrowsExactly<InvalidOperationException>(()=>motor.Recuperar(archivo,"Ensayo",Nueva));
                Assert.ThrowsExactly<InvalidOperationException>(()=>motor.Recuperar(archivo,"Otro",Clave));
                File.AppendAllText(archivo,"X");
                Assert.ThrowsExactly<InvalidDataException>(()=>motor.Recuperar(archivo,"Ensayo",Clave));
                CollectionAssert.AreEqual(dano,File.ReadAllBytes(e.Fabrica.Ruta));
                Assert.IsFalse(acceso.SesionActiva);
            }
        }

        [TestMethod]
        public void EmergenciaRevierteYPermiteReintentarSinIniciarSesion()
        {
            using (var e=new EntornoSQLite())
            {
                var acceso=Abrir(e);
                var motor=new InicializadorBaseDatos(e.Fabrica);
                string archivo=Path.Combine(e.Directorio,"local.db");
                motor.CrearRespaldo(acceso,Clave,archivo);
                acceso.CerrarSesion();
                byte[] dano=new byte[0];
                File.WriteAllBytes(e.Fabrica.Ruta,dano);
                bool fallo=false;
                var inyectado=new InicializadorBaseDatos(e.Fabrica,fase=>
                {
                    if (fase=="recuperación publicada") { fallo=true; throw new IOException(); }
                });
                Assert.ThrowsExactly<IOException>(()=>inyectado.Recuperar(archivo,"Ensayo",Clave));
                Assert.IsTrue(fallo);
                CollectionAssert.AreEqual(dano,File.ReadAllBytes(e.Fabrica.Ruta));
                string original=motor.Recuperar(archivo,"Ensayo",Clave);
                CollectionAssert.AreEqual(dano,File.ReadAllBytes(original));
                Assert.IsNull(e.Inicializar());
                Assert.IsFalse(acceso.SesionActiva);
                Assert.IsTrue(acceso.IniciarSesion("Ensayo",Clave));
            }
        }

        [TestMethod]
        public void CambioRevocaRecuperacionHastaNuevaCopia()
        {
            using (var e=new EntornoSQLite())
            {
                var acceso=Abrir(e);
                var motor=new InicializadorBaseDatos(e.Fabrica);
                string archivo=Path.Combine(e.Directorio,"antes.db");
                motor.CrearRespaldo(acceso,Clave,archivo);
                acceso.CambiarPassword(Clave,Nueva,Nueva);
                Assert.IsFalse(File.Exists(e.Fabrica.Ruta+".recuperacion"));
                Assert.IsTrue(acceso.IniciarSesion("Ensayo",Nueva));
                string nueva=Path.Combine(e.Directorio,"despues.db");
                motor.CrearRespaldo(acceso,Nueva,nueva);
                acceso.CerrarSesion();
                File.WriteAllBytes(e.Fabrica.Ruta,new byte[0]);
                Assert.ThrowsExactly<InvalidDataException>(()=>motor.Recuperar(archivo,"Ensayo",Clave));
                motor.Recuperar(nueva,"Ensayo",Nueva);
                Assert.IsFalse(acceso.IniciarSesion("Ensayo",Clave));
                Assert.IsTrue(acceso.IniciarSesion("Ensayo",Nueva));
            }
        }

        [TestMethod]
        public void PerfilDePruebaAislaLaBaseYLasCopias()
        {
            using (var e=new EntornoSQLite())
            {
                var f=ConexionSQLite.PerfilPruebas(e.Directorio);
                var motor=new InicializadorBaseDatos(f);
                using (motor.ReservarInstancia())
                {
                    Assert.AreEqual(Path.Combine(e.Directorio,"FINANCE-Pruebas-V5","Data","sintetica.db"),f.Ruta);
                    Assert.IsTrue(Directory.GetAccessControl(f.DirectorioRespaldos).AreAccessRulesProtected);
                    motor.Inicializar();
                    var acceso=new AutenticacionService(new UsuarioRepository(f),new PasswordHasher());
                    acceso.Registrar("Ensayo",Clave,Clave);
                    Assert.IsTrue(acceso.IniciarSesion("Ensayo",Clave));
                    string fuera=Path.Combine(e.Directorio,"fuera.db");
                    Assert.ThrowsExactly<ArgumentException>(()=>motor.CrearRespaldo(acceso,Clave,fuera));
                    Assert.ThrowsExactly<ArgumentException>(()=>motor.Restaurar(acceso,Clave,fuera,Clave));
                    string dentro=Path.Combine(f.DirectorioRespaldos,"prueba.db");
                    motor.CrearRespaldo(acceso,Clave,dentro);
                    motor.Restaurar(acceso,Clave,dentro,Clave);
                    Assert.IsFalse(acceso.SesionActiva);
                    Assert.IsFalse(File.Exists(fuera));
                }
            }
        }

        [TestMethod]
        public void SegundaInstanciaBloqueadaHastaTerminacionDelProceso()
        {
            using (var e=new EntornoSQLite())
            using (var hijo=ProcesoSQLite.Iniciar(e,@"
$reserva=([GastosPersonales.DATA.Database.InicializadorBaseDatos]::new($f)).ReservarInstancia()
[IO.File]::WriteAllText($env:GP_LISTO,'1')
Start-Sleep -Seconds 60"))
            {
                var motor=new InicializadorBaseDatos(e.Fabrica);
                try
                {
                    ProcesoSQLite.EsperarMarca(hijo,e);
                    Assert.ThrowsExactly<IOException>(()=>motor.ReservarInstancia());
                }
                finally { ProcesoSQLite.Terminar(hijo); }
                using (motor.ReservarInstancia()) Assert.IsNull(motor.Inicializar());
            }
        }
    }
}

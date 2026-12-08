using System;
using System.Data.SQLite;
using System.Threading;
using System.Threading.Tasks;
using GastosPersonales.CORE.Interfaces;
using GastosPersonales.CORE.Models;
using GastosPersonales.CORE.Services;
using GastosPersonales.DATA.Database;
using GastosPersonales.DATA.Repositories;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace GastosPersonales.TESTS
{
    [TestClass]
    public class AutenticacionSQLiteTests
    {
        private const string Clave = PasswordHasherTests.Clave;

        [TestMethod]
        public void RegistroPersisteYPermiteEntrarTrasReabrirYCerrarSesion()
        {
            using (var entorno = new EntornoSQLite())
            {
                entorno.Inicializar();
                var alta = new AutenticacionService(new UsuarioRepository(entorno.Fabrica), new PasswordHasher());
                alta.Registrar(" Titular ", Clave, Clave);
                var reapertura = new ConexionSQLite(entorno.Fabrica.Ruta, entorno.Fabrica.DirectorioRespaldos);
                new InicializadorBaseDatos(reapertura).Inicializar();
                var repositorio = new UsuarioRepository(reapertura);
                var guardado = repositorio.BuscarPorNombre("Titular");
                Assert.IsNotNull(guardado);
                Assert.AreNotEqual(Clave, guardado.password_hash);
                var acceso = new AutenticacionService(repositorio, new PasswordHasher());
                Assert.IsFalse(acceso.IniciarSesion("Titular", "otra clave"));
                Assert.IsTrue(acceso.IniciarSesion("titular", Clave));
                Assert.AreEqual(1, acceso.SesionActual.IdUsuario);
                Assert.AreEqual("Titular", acceso.SesionActual.NombreUsuario);
                acceso.CerrarSesion();
                Assert.IsNull(acceso.SesionActual);
                Assert.IsTrue(acceso.ExisteUsuario());
            }
        }

        [TestMethod]
        public void RepositorioConvierteEstadoYFechaUtcSinPerderElNombreLiteral()
        {
            using (var entorno = new EntornoSQLite())
            {
                entorno.Inicializar();
                var repo = new UsuarioRepository(entorno.Fabrica);
                const string nombre = "D'Ensayo";
                Assert.IsFalse(repo.ExisteUsuario());
                Assert.IsNull(repo.BuscarPorNombre(nombre));
                repo.Registrar(new Usuario(nombre, PasswordHasherTests.Hash, PasswordHasherTests.Salt, 600000));
                using (var db = entorno.Fabrica.Abrir())
                    EntornoSQLite.Ejecutar(db, "UPDATE Usuario SET fecha_creacion=@p0, estado=@p1", "2024-02-29 23:59:58", 0);
                var usuario = repo.BuscarPorNombre(nombre);
                Assert.IsNotNull(usuario);
                Assert.AreEqual(nombre, usuario.nombre_usuario);
                Assert.AreEqual(new DateTime(2024, 2, 29, 23, 59, 58, DateTimeKind.Utc), usuario.fecha_creacion);
                Assert.AreEqual(DateTimeKind.Utc, usuario.fecha_creacion.Kind);
                Assert.IsFalse(usuario.estado);
                Assert.AreEqual(600000, usuario.iteraciones);
                Assert.AreEqual(PasswordHasherTests.Hash, usuario.password_hash);
                Assert.AreEqual(PasswordHasherTests.Salt, usuario.password_salt);
            }
        }

        [TestMethod]
        [DataRow("base64-invalido!", PasswordHasherTests.Salt, 600000L)]
        [DataRow(PasswordHasherTests.Hash, "AA==", 600000L)]
        [DataRow(PasswordHasherTests.Hash, PasswordHasherTests.Salt, 599999L)]
        [DataRow(PasswordHasherTests.Hash, PasswordHasherTests.Salt, 2000001L)]
        [DataRow(PasswordHasherTests.Hash, PasswordHasherTests.Salt, 4295567296L)]
        public void CredencialAlmacenadaIncompatibleNoAutoriza(string hash, string salt, long iteraciones)
        {
            using (var entorno = new EntornoSQLite())
            {
                entorno.Inicializar();
                using (var db = entorno.Fabrica.Abrir())
                    EntornoSQLite.Ejecutar(db, "INSERT INTO Usuario(id_usuario,nombre_usuario,password_hash,password_salt,iteraciones) VALUES(1,'Titular',@p0,@p1,@p2)", hash, salt, iteraciones);
                var servicio = new AutenticacionService(new UsuarioRepository(entorno.Fabrica), new PasswordHasher());
                Assert.IsFalse(servicio.IniciarSesion("Titular", Clave), "Un coste almacenado incompatible no debe autorizar.");
                Assert.IsNull(servicio.SesionActual);
            }
        }

        [TestMethod]
        public void RestriccionDelHashSePropagaComoErrorSQLite()
        {
            using (var entorno = new EntornoSQLite())
            {
                entorno.Inicializar();
                var repo = new UsuarioRepository(entorno.Fabrica);
                var invalido = new Usuario("Titular", "", PasswordHasherTests.Salt, 600000);
                var error = Assert.ThrowsExactly<SQLiteException>(() => repo.Registrar(invalido));
                Assert.AreEqual(SQLiteErrorCode.Constraint, error.ResultCode);
                Assert.IsFalse(repo.ExisteUsuario());
            }
        }

        [TestMethod]
        public void BaseAusentePropagaErrorDeAperturaDuranteElAcceso()
        {
            using (var entorno = new EntornoSQLite())
            {
                System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(entorno.Fabrica.Ruta));
                var servicio = new AutenticacionService(new UsuarioRepository(entorno.Fabrica), new PasswordHasher());
                var error = Assert.ThrowsExactly<SQLiteException>(() => servicio.IniciarSesion("Titular", Clave));
                Assert.AreEqual(SQLiteErrorCode.CantOpen, error.ResultCode);
                Assert.IsNull(servicio.SesionActual);
            }
        }

        // La barrera está después de la lectura real. Las inserciones usan el servicio y DATA sin simular.
        private sealed class LecturaCoordinada : IUsuarioRepository
        {
            private readonly UsuarioRepository repositorio;
            private readonly Barrier barrera;

            public LecturaCoordinada(ConexionSQLite fabrica, Barrier barrera)
            {
                repositorio = new UsuarioRepository(fabrica);
                this.barrera = barrera;
            }

            public bool ExisteUsuario()
            {
                bool existe = repositorio.ExisteUsuario();
                if (!barrera.SignalAndWait(TimeSpan.FromSeconds(30)))
                    throw new TimeoutException("No llegaron ambas altas a la barrera.");
                return existe;
            }

            public Usuario BuscarPorNombre(string nombre) => repositorio.BuscarPorNombre(nombre);
            public void Registrar(Usuario usuario) => repositorio.Registrar(usuario);
        }

        private static Task<Exception> IntentarAlta(EntornoSQLite entorno, Barrier barrera, string nombre)
        {
            return Task.Factory.StartNew(() =>
            {
                var servicio = new AutenticacionService(new LecturaCoordinada(entorno.Fabrica, barrera), new PasswordHasher());
                try
                {
                    servicio.Registrar(nombre, Clave + nombre, Clave + nombre);
                    return (Exception)null;
                }
                catch (Exception error) { return error; }
            }, CancellationToken.None, TaskCreationOptions.LongRunning, TaskScheduler.Default);
        }

        [TestMethod]
        [DataRow(false)]
        [DataRow(true)]
        public void AltasConcurrentesPreservanCuentaYComunicanDuplicado(bool comprobarContrato)
        {
            using (var entorno = new EntornoSQLite())
            using (var barrera = new Barrier(2))
            {
                entorno.Inicializar();
                var primera = IntentarAlta(entorno, barrera, "Primera");
                var segunda = IntentarAlta(entorno, barrera, "Segunda");
                Task.WaitAll(primera, segunda);
                Assert.AreNotEqual(primera.Result == null, segunda.Result == null, "Debe ganar exactamente una solicitud.");
                string ganador = primera.Result == null ? "Primera" : "Segunda";
                var repositorio = new UsuarioRepository(entorno.Fabrica);
                using (var db = entorno.Fabrica.Abrir())
                    Assert.AreEqual("1", EntornoSQLite.Valor(db, "SELECT count(*) FROM Usuario"));
                var servicio = new AutenticacionService(repositorio, new PasswordHasher());
                Assert.IsTrue(servicio.IniciarSesion(ganador, Clave + ganador));
                if (comprobarContrato)
                {
                    Exception error = primera.Result ?? segunda.Result;
                    Assert.IsInstanceOfType<InvalidOperationException>(error,
                        "El segundo registro debe comunicar el mismo conflicto que el registro secuencial. Obtenido: " + error);
                }
            }
        }
    }
}

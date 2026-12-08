using System;
using GastosPersonales.CORE.Interfaces;
using GastosPersonales.CORE.Models;
using GastosPersonales.CORE.Services;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace GastosPersonales.TESTS
{
    [TestClass]
    public class AutenticacionServiceTests
    {
        private sealed class Memoria : IUsuarioRepository
        {
            public Usuario Usuario { get; private set; }
            public bool ExisteUsuario() => Usuario != null;
            public Usuario BuscarPorNombre(string nombre) => Usuario?.nombre_usuario == nombre ? Usuario : null;
            public void Registrar(Usuario usuario) => Usuario = usuario;
        }

        private sealed class DerivacionSimulada : IPasswordHasher
        {
            public int Altas { get; private set; }
            public int Verificaciones { get; private set; }

            public void CrearHash(string password, out string hash, out string salt, out int iteraciones)
            {
                Altas++;
                hash = "derivado";
                salt = "sal";
                iteraciones = 600000;
            }

            public bool Verificar(string password, string hash, string salt, int iteraciones)
            {
                Verificaciones++;
                return password == PasswordHasherTests.Clave && hash == "derivado" && salt == "sal" && iteraciones == 600000;
            }
        }

        [TestMethod]
        public void ValidacionYDuplicadoEvitanDerivarOReemplazar()
        {
            var memoria = new Memoria();
            var hasher = new DerivacionSimulada();
            var servicio = new AutenticacionService(memoria, hasher);
            const string clave = PasswordHasherTests.Clave;
            Assert.ThrowsExactly<ArgumentException>(() => servicio.Registrar("Usuario", clave, "distinta"));
            Assert.IsFalse(servicio.ExisteUsuario());
            Assert.AreEqual(0, hasher.Altas);
            servicio.Registrar(" Usuario ", clave, clave);
            Assert.IsFalse(servicio.SesionActiva);
            Assert.ThrowsExactly<InvalidOperationException>(() => servicio.Registrar("Segundo", clave, clave));
            Assert.AreEqual("Usuario", memoria.Usuario.nombre_usuario);
            Assert.AreEqual(1, hasher.Altas);
        }

        [TestMethod]
        public void CredencialesValidasAbrenSesionYUnIntentoFallidoLaCierra()
        {
            var servicio = new AutenticacionService(new Memoria(), new DerivacionSimulada());
            const string clave = PasswordHasherTests.Clave;
            servicio.Registrar("Usuario", clave, clave);
            Assert.IsTrue(servicio.IniciarSesion(" Usuario ", clave));
            Assert.AreEqual("Usuario", servicio.SesionActual.NombreUsuario);
            Assert.AreEqual(1, servicio.SesionActual.IdUsuario);
            Assert.AreEqual(DateTimeKind.Utc, servicio.SesionActual.FechaInicio.Kind);
            Assert.IsFalse(servicio.IniciarSesion("Usuario", "otra clave"));
            Assert.IsNull(servicio.SesionActual);
            servicio.CerrarSesion();
            Assert.IsFalse(servicio.SesionActiva);
        }

        [TestMethod]
        public void UsuarioAusenteInactivoOEntradaNulaEvitanVerificacion()
        {
            var memoria = new Memoria();
            var hasher = new DerivacionSimulada();
            var servicio = new AutenticacionService(memoria, hasher);
            Assert.IsFalse(servicio.IniciarSesion(null, null));
            Assert.IsFalse(servicio.IniciarSesion("Ausente", PasswordHasherTests.Clave));
            memoria.Registrar(new Usuario { nombre_usuario = "Inactivo", estado = false });
            Assert.IsFalse(servicio.IniciarSesion("Inactivo", PasswordHasherTests.Clave));
            Assert.AreEqual(0, hasher.Verificaciones);
            Assert.IsFalse(servicio.SesionActiva);
        }
    }
}

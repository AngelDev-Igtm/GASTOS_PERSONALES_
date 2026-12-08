using System;
using GastosPersonales.CORE.Validators;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace GastosPersonales.TESTS
{
    [TestClass]
    public class UsuarioValidatorTests
    {
        [TestMethod]
        [DataRow(3)]
        [DataRow(50)]
        public void AceptaNombreEnLosLimitesTrasRecortar(int longitud)
        {
            UsuarioValidator.ValidarNombre(" " + new string('a', longitud) + " ");
        }

        [TestMethod]
        [DataRow(null)]
        [DataRow("  ")]
        [DataRow(" ab ")]
        public void RechazaNombreAusenteOCorto(string nombre)
        {
            Assert.ThrowsExactly<ArgumentException>(() => UsuarioValidator.ValidarNombre(nombre));
        }

        [TestMethod]
        public void RechazaNombreDemasiadoLargo()
        {
            Assert.ThrowsExactly<ArgumentException>(() => UsuarioValidator.ValidarNombre(new string('a', 51)));
        }

        [TestMethod]
        [DataRow(15)]
        [DataRow(128)]
        public void AceptaPasswordEnLosLimites(int longitud)
        {
            UsuarioValidator.ValidarPassword(new string('p', longitud));
        }

        [TestMethod]
        [DataRow(14)]
        [DataRow(129)]
        public void RechazaPasswordFueraDeLosLimites(int longitud)
        {
            Assert.ThrowsExactly<ArgumentException>(() => UsuarioValidator.ValidarPassword(new string('p', longitud)));
        }

        [TestMethod]
        public void RechazaSoloEspaciosYConfirmaLiteralmente()
        {
            Assert.ThrowsExactly<ArgumentException>(() => UsuarioValidator.ValidarPassword(new string(' ', 16)));
            const string clave = "  Clave sintetica ";
            UsuarioValidator.ValidarConfirmacion(clave, clave);
            Assert.ThrowsExactly<ArgumentException>(() => UsuarioValidator.ValidarConfirmacion(clave, clave.Trim()));
        }
    }
}

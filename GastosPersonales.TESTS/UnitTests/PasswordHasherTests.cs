using System;
using GastosPersonales.CORE.Services;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace GastosPersonales.TESTS
{
    [TestClass]
    public class PasswordHasherTests
    {
        // Vector sintético calculado independientemente con PBKDF2 de Node/OpenSSL.
        internal const string Clave = "Clave sintetica del ensayo";
        internal const string Salt = "AAECAwQFBgcICQoLDA0ODw==";
        internal const string Hash = "2cbBgwNAg0fDvDl3WViJjRlkU+NsB7+YnvmPYEk2uH4=";

        [TestMethod]
        public void VerificaVectorIndependienteYRechazaOtraClave()
        {
            var hasher = new PasswordHasher();
            Assert.IsTrue(hasher.Verificar(Clave, Hash, Salt, 600000));
            Assert.IsFalse(hasher.Verificar(Clave + "x", Hash, Salt, 600000));
        }

        [TestMethod]
        public void CrearUsaSaltIndependienteYPermiteVerificar()
        {
            var hasher = new PasswordHasher();
            hasher.CrearHash(Clave, out var hash, out var salt, out var iteraciones);
            hasher.CrearHash(Clave, out var otroHash, out var otroSalt, out var mismoCoste);
            Assert.AreEqual(600000, iteraciones);
            Assert.AreEqual(iteraciones, mismoCoste);
            Assert.HasCount(16, Convert.FromBase64String(salt));
            Assert.HasCount(32, Convert.FromBase64String(hash));
            Assert.AreNotEqual(salt, otroSalt);
            Assert.AreNotEqual(hash, otroHash);
            Assert.IsTrue(hasher.Verificar(Clave, hash, salt, iteraciones));
        }

        [TestMethod]
        [DataRow(Hash, Salt, 599999)]
        [DataRow(Hash, Salt, 2000001)]
        [DataRow("!", Salt, 600000)]
        [DataRow(Hash, "!", 600000)]
        [DataRow("AA==", Salt, 600000)]
        [DataRow(Hash, "AA==", 600000)]
        [DataRow(null, Salt, 600000)]
        public void RechazaParametrosIncompatibles(string hash, string salt, int iteraciones)
        {
            Assert.IsFalse(new PasswordHasher().Verificar(Clave, hash, salt, iteraciones));
        }
    }
}

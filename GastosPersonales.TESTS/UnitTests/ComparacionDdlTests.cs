using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace GastosPersonales.TESTS
{
    [TestClass]
    public class ComparacionDdlTests
    {
        [TestMethod]
        public void ComparacionConservaLiteralesYOrden()
        {
            var original = Catalogo.Tokens("CHECK (clave <> 'a  b')").ToArray();
            CollectionAssert.AreEqual(original, Catalogo.Tokens("CHECK(clave<>'a  b')").ToArray());
            CollectionAssert.AreNotEqual(original, Catalogo.Tokens("CHECK(clave <> 'a b')").ToArray());
            CollectionAssert.AreNotEqual(original, Catalogo.Tokens("CHECK('a  b' <> clave)").ToArray());
        }
    }
}

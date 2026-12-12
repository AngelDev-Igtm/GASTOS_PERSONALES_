using System;
using GastosPersonales.CORE.Helpers;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace GastosPersonales.TESTS
{
    [TestClass]
    public class PrecisionTests
    {
        [TestMethod]
        public void CentimosExactosYLimites()
        {
            Assert.AreEqual(123L, ConversorMonetario.ACentimos(1.23m));
            Assert.AreEqual(long.MaxValue, ConversorMonetario.ACentimos(ConversorMonetario.ASoles(long.MaxValue)));
            Assert.ThrowsExactly<OverflowException>(() => ConversorMonetario.ACentimos(decimal.MaxValue));
            Assert.ThrowsExactly<ArgumentException>(() => ConversorMonetario.ACentimos(0.001m));
        }
    }
}

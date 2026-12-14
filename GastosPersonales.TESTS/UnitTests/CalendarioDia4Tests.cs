using System;
using GastosPersonales.CORE.Helpers;
using GastosPersonales.CORE.Models;
using GastosPersonales.CORE.Validators;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace GastosPersonales.TESTS
{
    [TestClass]
    public class CalendarioDia4Tests
    {
        [TestMethod]
        [DataRow(2024,1,31,"MENSUAL",2024,2,29)]
        [DataRow(2024,2,29,"MENSUAL",2024,3,31)]
        [DataRow(2023,11,30,"TRIMESTRAL",2024,2,29)]
        [DataRow(2024,2,29,"ANUAL",2025,2,28)]
        public void CalendarioConAncla(int a,int m,int d,string frecuencia,int anio,int mes,int dia)
        {
            Assert.AreEqual(new DateTime(anio,mes,dia),
                Suscripcion.Siguiente(new DateTime(a,m,d),frecuencia,frecuencia=="MENSUAL"?31:d));
        }

        [TestMethod]
        [DataRow(7999,"Normal")]
        [DataRow(8000,"Advertencia")]
        [DataRow(9999,"Advertencia")]
        [DataRow(10000,"Agotado")]
        [DataRow(10001,"Excedido")]
        public void EstadosExactos(int centimos,string estado)
        {
            var b=new Presupuesto { Limite=100,Consumido=centimos/100m };
            Assert.AreEqual(estado,b.Estado);
            Assert.AreEqual(centimos/100m,b.Porcentaje);
        }

        [TestMethod]
        public void RechazaPrecisionPeriodoYMotivoInvalidos()
        {
            Assert.ThrowsExactly<ArgumentException>(()=>PlanValidator.Periodo("2024-13"));
            Assert.ThrowsExactly<ArgumentException>(()=>PlanValidator.Validar(new Presupuesto { Limite=0.001m,Periodo="2024-02" }));
            Assert.ThrowsExactly<ArgumentException>(()=>PlanValidator.Validar(new Presupuesto { Limite=0,Periodo="2024-02" }));
            Assert.ThrowsExactly<ArgumentException>(()=>PlanValidator.Motivo("  "));
        }

        [TestMethod]
        public void CalidadDia4EntradaMonetariaExactaSinRedondeo()
        {
            Assert.AreEqual(125.51m,ConversorMonetario.LeerSoles("125,51"));
            Assert.AreEqual(125.51m,ConversorMonetario.LeerSoles("125.51"));
            Assert.AreEqual(long.MaxValue,ConversorMonetario.ACentimos(ConversorMonetario.LeerSoles("92233720368547758.07")));
            Assert.ThrowsExactly<OverflowException>(()=>ConversorMonetario.LeerSoles("92233720368547758.08"));
            foreach (var entrada in new[] { "3,490","3.124","1,200.25","1.00000000000000000000000000001","1e2","2\0" })
                Assert.ThrowsExactly<ArgumentException>(()=>ConversorMonetario.LeerSoles(entrada));
        }
    }
}

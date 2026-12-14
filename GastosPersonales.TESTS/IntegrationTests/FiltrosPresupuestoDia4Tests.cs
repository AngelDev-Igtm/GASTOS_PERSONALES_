using System;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using GastosPersonales.CORE.Models;
using GastosPersonales.CORE.Services;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace GastosPersonales.TESTS
{
    public partial class NavegacionTests
    {
        private static void ConPresupuestos(Action<Form,PlanService,long,long> comprobar)
        {
            ConPlan((entorno,acceso,plan)=>
            {
                var categorias=plan.Leer().Categorias.Where(c=>c.Tipo=="GASTO" && c.Activa).Take(2).ToList();
                Assert.HasCount(2,categorias);
                long primera=categorias[0].Id, segunda=categorias[1].Id;
                void Agregar(string periodo,long categoria)
                {
                    plan.Guardar(new Presupuesto { IdCategoria=categoria,Periodo=periodo,Limite=50m });
                }

                Agregar("2025-12",primera);
                for (int mes=1;mes<=12;mes++)
                    Agregar("2026-"+mes.ToString("00",CultureInfo.InvariantCulture),primera);
                Agregar("2026-01",segunda);
                Agregar("2027-01",primera);

                using (var formulario=VentanaPlan("FrmPlan",plan,"Presupuestos",0L))
                {
                    formulario.Show();
                    Application.DoEvents();
                    Assert.HasCount(15,PresupuestosVisibles(formulario));
                    comprobar(formulario,plan,primera,segunda);
                }
            });
        }

        private static Presupuesto[] PresupuestosVisibles(Form f) =>
            ControlDe<DataGridView>(f,"historial").Rows.Cast<DataGridViewRow>()
                .Select(fila=>(Presupuesto)fila.DataBoundItem).ToArray();

        private static Presupuesto[] BuscarPeriodo(Form f,string periodo)
        {
            ControlDe<TextBox>(f,"periodo").Text=periodo;
            Accion(f,"Buscar").PerformClick();
            return PresupuestosVisibles(f);
        }

        [STATestMethod]
        public void Fil01AnioCompletoSinPeriodosDeOtrosAnios()
        {
            ConPresupuestos((f,plan,primera,segunda)=>
            {
                var filas=BuscarPeriodo(f,"2026");
                Assert.HasCount(13,filas);
                var esperados=Enumerable.Range(1,12).Select(m=>"2026-"+m.ToString("00",CultureInfo.InvariantCulture));
                CollectionAssert.AreEquivalent(esperados.ToArray(),filas.Where(x=>x.IdCategoria==primera)
                    .Select(x=>x.Periodo).ToArray());
                Assert.AreEqual("2026-01",filas.Single(x=>x.IdCategoria==segunda).Periodo);
            });
        }

        [STATestMethod]
        public void Fil01EneroYDiciembreExactos()
        {
            ConPresupuestos((f,plan,primera,segunda)=>
            {
                var enero=BuscarPeriodo(f,"2026-01");
                Assert.HasCount(2,enero);
                Assert.IsTrue(enero.All(x=>x.Periodo=="2026-01"));
                Assert.AreEqual("2026-12",BuscarPeriodo(f,"2026-12").Single().Periodo);
            });
        }

        [STATestMethod]
        public void Fil01VacioYLimpiarRestablecenLosPeriodos()
        {
            ConPresupuestos((f,plan,primera,segunda)=>
            {
                Assert.HasCount(1,BuscarPeriodo(f,"2026-03"));
                Assert.HasCount(15,BuscarPeriodo(f,""));
                ControlDe<ComboBox>(f,"categoria").SelectedIndex=1;
                ControlDe<TextBox>(f,"buscar").Text="#999";
                Assert.IsEmpty(BuscarPeriodo(f,"2026"));
                Accion(f,"Limpiar filtros").PerformClick();
                Assert.AreEqual("",ControlDe<TextBox>(f,"periodo").Text);
                Assert.AreEqual("",ControlDe<TextBox>(f,"buscar").Text);
                Assert.AreEqual(0,ControlDe<ComboBox>(f,"categoria").SelectedIndex);
                Assert.HasCount(15,PresupuestosVisibles(f));
            });
        }

        private static void VerificarPeriodosInvalidos(Form f,params string[] entradas)
        {
            var tabla=ControlDe<DataGridView>(f,"historial");
            var estado=ControlDe<Label>(f,"estado");
            foreach (string texto in entradas)
            {
                Assert.HasCount(13,BuscarPeriodo(f,"2026"));
                ControlDe<TextBox>(f,"periodo").Text=texto;
                Assert.IsNull(tabla.DataSource,texto);
                foreach (string accion in new[] { "Buscar","Actualizar" })
                {
                    Accion(f,accion).PerformClick();
                    Assert.IsNull(tabla.DataSource,texto);
                    Assert.IsEmpty(PresupuestosVisibles(f),texto);
                    Assert.Contains("Período inválido",estado.Text);
                    Assert.Contains("AAAA-MM",estado.Text);
                    Assert.Contains("01 a 12",estado.Text);
                }
            }
            Assert.AreEqual("2026-10",BuscarPeriodo(f,"2026-10").Single().Periodo);
            Assert.DoesNotContain("inválido",estado.Text);
        }

        [STATestMethod]
        public void Fil01RechazaMesCeroYMesTrece()
        {
            ConPresupuestos((f,plan,primera,segunda)=>VerificarPeriodosInvalidos(f,"2026-00","2026-13"));
        }

        [STATestMethod]
        public void Fil01IncompletosYNoNumericosRetiranResultadosPrevios()
        {
            ConPresupuestos((f,plan,primera,segunda)=>VerificarPeriodosInvalidos(f,
                "2026-1","2026-0","2026-","202","AAAA","2026-AA","2026/01","2026-001",
                "2026-01-01","0000"," 2026","2026-01 "," "));
        }

        [STATestMethod]
        public void Fil01CombinaCategoriaIdentificadorYPeriodoAlActualizar()
        {
            ConPresupuestos((f,plan,primera,segunda)=>
            {
                var categoria=ControlDe<ComboBox>(f,"categoria");
                var buscar=ControlDe<TextBox>(f,"buscar");
                var tabla=ControlDe<DataGridView>(f,"historial");
                var enero=BuscarPeriodo(f,"2026-01").Single(x=>x.IdCategoria==primera);
                categoria.SelectedItem=categoria.Items.OfType<OpcionPlan>().Single(c=>c.Id==primera);
                Assert.IsNull(tabla.DataSource);
                Accion(f,"Buscar").PerformClick();
                Assert.AreEqual(enero.Id,PresupuestosVisibles(f).Single().Id);
                buscar.Text="#"+enero.Id;
                Assert.IsNull(tabla.DataSource);
                Assert.IsEmpty(BuscarPeriodo(f,"2026-12"));
                Assert.AreEqual(enero.Id,BuscarPeriodo(f,"2026").Single().Id);

                var cambio=plan.BuscarPresupuesto(enero.Id);
                cambio.Limite=85m;
                cambio.Motivo="Comprobar la recarga del filtro";
                plan.Guardar(cambio);
                Accion(f,"Actualizar").PerformClick();
                var actualizado=PresupuestosVisibles(f).Single();
                Assert.AreEqual(enero.Id,actualizado.Id);
                Assert.AreEqual(85m,actualizado.Limite);
                Assert.AreEqual(primera,((OpcionPlan)categoria.SelectedItem).Id);
                Assert.AreEqual("2026",ControlDe<TextBox>(f,"periodo").Text);
                Assert.AreEqual("#"+enero.Id,buscar.Text);
                categoria.SelectedItem=categoria.Items.OfType<OpcionPlan>().Single(c=>c.Id==segunda);
                Accion(f,"Actualizar").PerformClick();
                Assert.IsEmpty(PresupuestosVisibles(f));
                buscar.Clear();
                Assert.AreEqual(segunda,BuscarPeriodo(f,"").Single().IdCategoria);
            });
        }
    }
}

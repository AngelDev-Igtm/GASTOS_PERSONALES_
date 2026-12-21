using System;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using GastosPersonales.CORE.Models;
using GastosPersonales.CORE.Services;
using GastosPersonales.DATA.Database;
using GastosPersonales.DATA.Repositories;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace GastosPersonales.TESTS
{
    public partial class NavegacionTests
    {
        [STATestMethod]
        public void Dia5InterfazImpideConfirmarSobregiroYPermiteEliminar()
        {
            ConPlan((e,acceso,plan)=>
            {
                var cuentas=new CuentaService(new CuentaRepository(e.Fabrica),acceso);
                var id=cuentas.Registrar(new Cuenta(1,"Origen","EFECTIVO",500,DateTime.Today,null));
                var f=plan.Leer();
                new MovimientoService(new MovimientoRepository(e.Fabrica),acceso).Registrar(new Movimiento(1,id,
                    f.Categorias.First(c=>c.Tipo=="GASTO").Id,f.Metodos.First().Id,"GASTO",100,DateTime.Today,"Ensayo"));
                using (var ventana=VentanaPlan("FrmFinanzas",e.Fabrica,acceso,"Movimientos"))
                {
                    ventana.Show();
                    Application.DoEvents();
                    var grilla=ControlDe<DataGridView>(ventana,"historial");
                    Assert.IsFalse(grilla.Columns["Version"].Visible);
                    Assert.AreEqual(400m,cuentas.Saldo(id));
                    ControlDe<Button>(ventana,"Editar").PerformClick();
                    var motivo=ControlDe<TextBox>(ventana,"motivo");
                    motivo.Text="Ensayo";
                    ControlDe<TextBox>(ventana,"importe").Text="500.01";
                    bool dialogo=false;
                    using (var reloj=new Timer { Interval=50 })
                    {
                        reloj.Tick+=(s,a)=>
                        {
                            var popup=GetLastActivePopup(ventana.Handle);
                            if (popup==IntPtr.Zero || popup==ventana.Handle) return;
                            dialogo=true;
                            PostMessage(popup,0x0111,(IntPtr)7,IntPtr.Zero);
                        };
                        reloj.Start();
                        ControlDe<Button>(ventana,"Registrar").PerformClick();
                        reloj.Stop();
                    }
                    Assert.IsFalse(dialogo);
                    StringAssert.Contains(ControlDe<Label>(ventana,"mensaje").Text,"Saldo insuficiente");
                    ControlDe<Button>(ventana,"Cancelar").PerformClick();
                    motivo.Text="Duplicado";
                    var baja=ControlDe<Button>(ventana,"Eliminar");
                    Responder(ventana,baja,false);
                    Assert.AreEqual(400m,cuentas.Saldo(id));
                    Responder(ventana,baja,true);
                    Assert.AreEqual(500m,cuentas.Saldo(id));
                    Assert.IsEmpty(grilla.Rows.Cast<DataGridViewRow>());
                    Assert.IsEmpty(plan.Leer().Partidas);
                }
            });
        }

        [STATestMethod]
        public void Dia5ConfiguracionProtegeCamposYConservaAccionesAlEscalar()
        {
            ConPlan((e,acceso,plan)=>
            {
                foreach (float escala in new[]{1f,1.25f,1.5f})
                using (var f=VentanaPlan("FrmConfiguracion",acceso,new InicializadorBaseDatos(e.Fabrica)))
                {
                    f.Show();
                    if (escala!=1) f.Scale(new SizeF(escala,escala));
                    Application.DoEvents();
                    var campos=Descendientes(f).OfType<TextBox>().ToList();
                    Assert.HasCount(4,campos);
                    Assert.IsTrue(campos.All(c=>c.UseSystemPasswordChar && c.MaxLength==128));
                    var mostrar=Descendientes(f).OfType<CheckBox>().Single();
                    mostrar.Checked=true;
                    Assert.IsTrue(campos.All(c=>!c.UseSystemPasswordChar));
                    mostrar.Checked=false;
                    Assert.IsTrue(campos.All(c=>c.UseSystemPasswordChar));
                    foreach (var texto in new[]{"Crear respaldo","Restaurar respaldo","Cambiar contraseña","Cerrar"})
                        Assert.IsTrue(Accion(f,texto).Visible && Accion(f,texto).Enabled);
                    foreach (var panel in Descendientes(f).OfType<FlowLayoutPanel>())
                    {
                        var hijos=panel.Controls.Cast<Control>().Where(c=>c.Visible).ToList();
                        foreach (var a in hijos)
                            Assert.IsFalse(hijos.Any(b=>a!=b && a.Bounds.IntersectsWith(b.Bounds)),a.Name);
                    }
                }
            });
        }

        [STATestMethod]
        public void Dia5MedicionConsultaReporteFormularioYDesplazamiento()
        {
            ConPlan((e,acceso,plan)=>
            {
                var hoy=DateTime.Today;
                var cuentas=new CuentaService(new CuentaRepository(e.Fabrica),acceso);
                var id=cuentas.Registrar(new Cuenta(1,"Origen","EFECTIVO",100,hoy,null));
                var f=plan.Leer();
                int anterior=0;
                foreach (int n in new[]{100,1000,10000,100000})
                {
                    OperacionesDia3Tests.CargarVolumen(e,id,f.Categorias.First(c=>c.Tipo=="INGRESO").Id,
                        f.Categorias.First(c=>c.Tipo=="GASTO").Id,f.Metodos.First().Id,hoy,n-anterior);
                    anterior=n;
                    Medir(plan,n,hoy);
                }
                using (var db=e.Fabrica.Abrir()) InicializadorBaseDatos.Verificar(db,5);
            });
        }

        private void Medir(PlanService plan,int n,DateTime hoy)
        {
            var reloj=Stopwatch.StartNew();
            var datos=plan.Leer();
            long consulta=reloj.ElapsedMilliseconds;
            reloj.Restart();
            var filtro=new FiltroInforme { Desde=hoy,Hasta=hoy };
            datos.CalcularFlujo(filtro,out decimal entradas,out decimal salidas);
            int filas=datos.Consultar(filtro).Count();
            long reporte=reloj.ElapsedMilliseconds;
            Assert.AreEqual(n,filas);
            Assert.AreEqual(n/100m,entradas);
            Assert.AreEqual(n/200m,salidas);
            Assert.AreEqual(100m+entradas-salidas,datos.Saldo);
            reloj.Restart();
            using (var proceso=Process.GetCurrentProcess())
            using (var form=VentanaPlan("FrmReportes",plan))
            {
                form.Show();
                Application.DoEvents();
                var tabla=ControlDe<DataGridView>(form,"historial");
                tabla.Refresh();
                long apertura=reloj.ElapsedMilliseconds;
                Assert.HasCount(n,tabla.Rows.Cast<DataGridViewRow>().ToList());
                reloj.Restart();
                tabla.FirstDisplayedScrollingRowIndex=n-1;
                tabla.Refresh();
                Application.DoEvents();
                long scroll=reloj.ElapsedMilliseconds;
                Assert.IsTrue(tabla.Rows[n-1].Displayed);
                proceso.Refresh();
                TestContext.WriteLine("Medición n={0} consulta={1} informe={2} apertura={3} scroll={4} privadosMiB={5}",
                    n,consulta,reporte,apertura,scroll,proceso.PrivateMemorySize64/1048576);
            }
        }
    }
}

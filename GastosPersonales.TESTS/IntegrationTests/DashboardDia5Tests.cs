using System;
using System.Diagnostics;
using System.Linq;
using System.Windows.Forms;
using GastosPersonales.CORE.Models;
using GastosPersonales.CORE.Services;
using GastosPersonales.DATA.Repositories;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace GastosPersonales.TESTS
{
    public partial class NavegacionTests
    {
        private static void InicioReal(EntornoSQLite entorno, Action<Form> verificar)
        {
            var tipo=Presentacion().GetType("GASTOS_PERSONALES.ContextoAplicacion",true);
            using (var contexto=(ApplicationContext)Activator.CreateInstance(tipo,entorno.Fabrica))
            using (var reloj=new Timer { Interval=50 })
            {
                Exception fallo=null;
                bool enviado=false;
                var tiempo=Stopwatch.StartNew();
                reloj.Tick+=(s,e)=>
                {
                    try
                    {
                        if (tiempo.Elapsed.TotalSeconds>60) throw new TimeoutException("Acceso al Dashboard");
                        var f=contexto.MainForm;
                        if (f==null || !f.Visible) return;
                        if (!enviado && f.Name=="FrmLogin")
                        {
                            enviado=true;
                            ControlDe<TextBox>(f,"txtUsuario").Text="Titular";
                            ControlDe<TextBox>(f,"txtPassword").Text=Clave;
                            ((Button)f.AcceptButton).PerformClick();
                        }
                        else if (f.Name=="FrmPrincipal")
                        {
                            reloj.Stop();
                            verificar(f);
                            f.Close();
                        }
                    }
                    catch(Exception error) { fallo=error; reloj.Stop(); contexto.MainForm?.Close(); contexto.ExitThread(); }
                };
                reloj.Start();
                Application.Run(contexto);
                if (fallo!=null) System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(fallo).Throw();
            }
        }

        private static void Regresar(Form inicio,string modulo,Action<Form> accion)
        {
            Exception fallo=null;
            bool visto=false;
            using (var reloj=new Timer { Interval=80 })
            {
                reloj.Tick+=(s,e)=>
                {
                    var ventana=Application.OpenForms.Cast<Form>().FirstOrDefault(x=>x.Modal && x.Visible);
                    if (ventana==null) return;
                    reloj.Stop();
                    visto=true;
                    try { accion(ventana); }
                    catch(Exception error) { fallo=error; }
                    finally { ventana.Close(); }
                };
                reloj.Start();
                ControlDe<Button>(inicio,"opcion"+modulo).PerformClick();
                if (fallo!=null) System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(fallo).Throw();
                Assert.IsTrue(visto,modulo);
            }
        }

        [STATestMethod]
        [DataRow(1)]
        [DataRow(2)]
        [DataRow(3)]
        public void DashboardCicloFinanciero(int intento)
        {
            ConPlan((e,acceso,plan)=>
            {
                var cuentas=new CuentaService(new CuentaRepository(e.Fabrica),acceso);
                var mov=new MovimientoService(new MovimientoRepository(e.Fabrica),acceso);
                var tr=new TransferenciaService(new TransferenciaRepository(e.Fabrica),acceso);
                var hoy=DateTime.Today;
                long a=cuentas.Registrar(new Cuenta(1,"Cuenta A","EFECTIVO",0,hoy,null));
                long b=cuentas.Registrar(new Cuenta(1,"Cuenta B","EFECTIVO",0,hoy,null));
                var datos=plan.Leer();
                Movimiento Fila(string tipo,decimal valor) => new Movimiento(1,a,
                    datos.Categorias.First(x=>x.Tipo==tipo).Id,datos.Metodos.First().Id,tipo,valor,hoy,"Prueba");
                string Soles(decimal n) => "S/ "+n.ToString("N2",System.Globalization.CultureInfo.GetCultureInfo("es-PE"));
                void Ver(Form f,decimal uno,decimal dos,decimal entrada,decimal salida)
                {
                    var saldo=ControlDe<Label>(f,"indicador0");
                    var flujo=ControlDe<Label>(f,"indicador2");
                    TestContext.WriteLine($"{intento}: {saldo.Text} {flujo.Text}");
                    Assert.IsTrue(saldo.Visible && flujo.Visible);
                    Assert.AreEqual(uno,cuentas.Saldo(a));
                    Assert.AreEqual(dos,cuentas.Saldo(b));
                    Assert.AreEqual(uno+dos,plan.Leer().Saldo);
                    Assert.AreEqual("Saldo total\r\n"+Soles(uno+dos),saldo.Text);
                    Assert.AreEqual("Ingresos   "+Soles(entrada)+"\r\nGastos   "+Soles(salida)+"\r\nBalance   "+Soles(entrada-salida),flujo.Text);
                    Assert.AreEqual(entrada-salida,mov.Listar().Where(x=>!x.Anulada).Sum(x=>x.Tipo=="INGRESO"?x.Monto:-x.Monto));
                }
                long ingreso=0,gasto=0,envio=0;
                InicioReal(e,f=>
                {
                    Ver(f,0,0,0,0);
                    Regresar(f,"Movimientos",v=>ingreso=mov.Registrar(Fila("INGRESO",1000)));
                    Ver(f,1000,0,1000,0);
                    Regresar(f,"Movimientos",v=>gasto=mov.Registrar(Fila("GASTO",200)));
                    Ver(f,800,0,1000,200);
                    Regresar(f,"Movimientos",v=>mov.Rectificar(gasto,0,Fila("GASTO",300),"Ajuste"));
                    Ver(f,700,0,1000,300);
                    Regresar(f,"Reportes",v=>
                    {
                        string total=ControlDe<Label>(v,"totales").Text;
                        foreach(var n in new[]{1000,300,700}) StringAssert.Contains(total,Soles(n));
                    });
                    Ver(f,700,0,1000,300);
                });
                InicioReal(e,f=>
                {
                    Ver(f,700,0,1000,300);
                    Regresar(f,"Movimientos",v=>mov.Eliminar(gasto,1,"Duplicado"));
                    Ver(f,1000,0,1000,0);
                    Regresar(f,"Transferencias",v=>envio=tr.Registrar(new Transferencia(a,b,300,hoy,null)));
                    Ver(f,700,300,1000,0);
                    Regresar(f,"Transferencias",v=>tr.Eliminar(envio,0,"Duplicado"));
                    Ver(f,1000,0,1000,0);
                    Regresar(f,"Movimientos",v=>mov.Eliminar(ingreso,0,"Duplicado"));
                    Ver(f,0,0,0,0);
                });
                InicioReal(e,f=>
                {
                    Ver(f,0,0,0,0);
                    foreach(string modulo in new[]{"Cuentas","Categorias","Metodos","Presupuestos","Suscripciones","Prestamos","Configuracion"})
                    {
                        Regresar(f,modulo,v=>{});
                        Ver(f,0,0,0,0);
                    }
                });
            });
        }

        [System.Runtime.InteropServices.DllImport("user32.dll")]
        private static extern IntPtr GetActiveWindow();

        private static void ConfirmacionModal(Form v,Button boton,bool aceptar)
        {
            bool respondido=false;
            using (var reloj=new Timer { Interval=50 })
            {
                reloj.Tick+=(s,e)=>
                {
                    var ventana=GetActiveWindow();
                    if (ventana==IntPtr.Zero || Application.OpenForms.Cast<Form>().Any(x=>x.Handle==ventana)) return;
                    respondido=PostMessage(ventana,0x0111,(IntPtr)(aceptar?6:7),IntPtr.Zero);
                    if (respondido) reloj.Stop();
                };
                reloj.Start();
                boton.PerformClick();
                Assert.IsTrue(respondido,ControlDe<Label>(v,"mensaje").Text);
            }
        }

        [STATestMethod]
        public void DashboardBotonesConModuloAbierto()
        {
            ConPlan((e,acceso,plan)=>
            {
                var cuentas=new CuentaService(new CuentaRepository(e.Fabrica),acceso);
                long id=cuentas.Registrar(new Cuenta(1,"Ensayo","EFECTIVO",0,DateTime.Today,null));
                InicioReal(e,f=>
                {
                    Regresar(f,"Movimientos",v=>
                    {
                        void Alta(string tipo,string valor)
                        {
                            Descendientes(v).OfType<ComboBox>().Single(c=>c.Items.Count==2 && c.Items.Contains("INGRESO")).SelectedItem=tipo;
                            foreach (var opcion in Descendientes(v).OfType<ComboBox>().Where(x=>x.SelectedIndex<0 && x.Items.Count>0))
                                opcion.SelectedIndex=0;
                            ControlDe<TextBox>(v,"importe").Text=valor;
                            ControlDe<TextBox>(v,"descripcion").Text="Sintético";
                            ConfirmacionModal(v,ControlDe<Button>(v,"Registrar"),true);
                        }
                        var diferencias=new System.Collections.Generic.List<string>();
                        void Comprobar(string saldo,string ingresos,string gastos)
                        {
                            var tarjeta=ControlDe<Label>(f,"indicador0").Text;
                            var flujo=ControlDe<Label>(f,"indicador2").Text;
                            TestContext.WriteLine($"{cuentas.Saldo(id)} | {tarjeta} | {flujo}");
                            if (!tarjeta.EndsWith("\r\nS/ "+saldo+".00",StringComparison.Ordinal))
                                diferencias.Add("Saldo esperado "+saldo+" frente a "+tarjeta);
                            if (!flujo.Contains("Ingresos   S/ "+ingresos+".00"))
                                diferencias.Add("Ingreso esperado "+ingresos+" frente a "+flujo);
                            if (!flujo.Contains("Gastos   S/ "+gastos+".00"))
                                diferencias.Add("Gasto esperado "+gastos+" frente a "+flujo);
                        }
                        Alta("INGRESO","500");
                        Comprobar("500","500","0");
                        Alta("GASTO","100");
                        Comprobar("400","500","100");
                        var grilla=ControlDe<DataGridView>(v,"historial");
                        var fila=grilla.Rows.Cast<DataGridViewRow>().Single(r=>r.Cells["Tipo"].Value.ToString()=="GASTO");
                        grilla.CurrentCell=fila.Cells.Cast<DataGridViewCell>().First(c=>c.Visible);
                        var boton=ControlDe<Button>(v,"Eliminar");
                        boton.PerformClick();
                        StringAssert.Contains(ControlDe<Label>(v,"mensaje").Text,"motivo");
                        ControlDe<TextBox>(v,"motivo").Text="Duplicado";
                        ConfirmacionModal(v,boton,false);
                        Comprobar("400","500","100");
                        ConfirmacionModal(v,boton,true);
                        Comprobar("500","500","0");
                        Assert.IsEmpty(diferencias,string.Join(Environment.NewLine,diferencias));
                    });
                    StringAssert.Contains(ControlDe<Label>(f,"indicador0").Text,"S/ 500.00");
                    ControlDe<Button>(f,"opcionInicio").PerformClick();
                    StringAssert.Contains(ControlDe<Label>(f,"indicador2").Text,"Ingresos   S/ 500.00");
                    Regresar(f,"Cuentas",v=>
                    {
                        Assert.IsFalse(ControlDe<Button>(v,"Eliminar").Enabled);
                        StringAssert.Contains(ControlDe<Label>(v,"mensaje").Text,"saldo a cero");
                    });
                    Regresar(f,"Movimientos",v=>
                    {
                        ControlDe<Button>(v,"Editar").PerformClick();
                        ControlDe<TextBox>(v,"importe").Text="550";
                        ControlDe<TextBox>(v,"motivo").Text="Ajuste";
                        ConfirmacionModal(v,ControlDe<Button>(v,"Registrar"),true);
                        StringAssert.Contains(ControlDe<Label>(f,"indicador0").Text,"S/ 550.00");
                        ControlDe<TextBox>(v,"motivo").Text="Corrección";
                        ConfirmacionModal(v,ControlDe<Button>(v,"Anular"),true);
                        Assert.AreEqual(0m,cuentas.Saldo(id));
                        StringAssert.Contains(ControlDe<Label>(f,"indicador0").Text,"S/ 0.00");
                        StringAssert.Contains(ControlDe<Label>(f,"indicador2").Text,"Ingresos   S/ 0.00");
                    });
                });
                var libre=cuentas.Registrar(new Cuenta(1,"Libre","EFECTIVO",0,DateTime.Today,null));
                cuentas.Eliminar(libre,cuentas.Listar().Single(x=>x.IdCuenta==libre).Revision);
                Assert.IsFalse(cuentas.Listar().Any(x=>x.IdCuenta==libre));
            });
        }
    }
}

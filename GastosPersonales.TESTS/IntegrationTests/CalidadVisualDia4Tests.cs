using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using GastosPersonales.CORE.Models;
using GastosPersonales.CORE.Services;
using GastosPersonales.DATA.Repositories;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace GastosPersonales.TESTS
{
    public partial class NavegacionTests
    {
        private static Form VentanaPlan(string nombre,params object[] argumentos)
        {
            var tipo=Presentacion().GetType("GASTOS_PERSONALES.Forms."+nombre,true);
            return (Form)Activator.CreateInstance(tipo,BindingFlags.Instance|BindingFlags.NonPublic,
                null,argumentos,null);
        }

        private static IEnumerable<Control> Descendientes(Control padre)
        {
            foreach (Control control in padre.Controls)
            {
                yield return control;
                foreach (Control hijo in Descendientes(control)) yield return hijo;
            }
        }

        private static Button Accion(Form f,string texto) =>
            Descendientes(f).OfType<Button>().Single(x=>x.Text==texto);

        private static void ConPlan(Action<EntornoSQLite,AutenticacionService,PlanService> comprobar)
        {
            using (var entorno=new EntornoSQLite())
            {
                entorno.Inicializar();
                var acceso=new AutenticacionService(new UsuarioRepository(entorno.Fabrica),new PasswordHasher());
                acceso.Registrar("Titular",Clave,Clave);
                Assert.IsTrue(acceso.IniciarSesion("Titular",Clave));
                comprobar(entorno,acceso,new PlanService(new PlanRepository(entorno.Fabrica),acceso));
            }
        }

        [STATestMethod]
        public void CalidadDia4InicioYDiezReportesConOperacionesRealesDePrueba()
        {
            ConPlan((entorno,acceso,plan)=>
            {
                var fabrica=entorno.Fabrica;
                var hoy=DateTime.Today;
                var cuentas=new CuentaService(new CuentaRepository(fabrica),acceso);
                long id=cuentas.Registrar(new Cuenta(1,"Prueba","EFECTIVO",500,hoy,null));
                long destino=cuentas.Registrar(new Cuenta(1,"Otra","EFECTIVO",0,hoy,null));
                var f=plan.Leer();
                long gasto=f.Categorias.First(c=>c.Tipo=="GASTO").Id;
                long ingreso=f.Categorias.First(c=>c.Tipo=="INGRESO").Id;
                long medio=f.Metodos.First().Id;
                var operaciones=new MovimientoService(new MovimientoRepository(fabrica),acceso);
                operaciones.Registrar(new Movimiento(1,id,ingreso,medio,"INGRESO",75,hoy,"Entrada"));
                long anular=operaciones.Registrar(new Movimiento(1,id,gasto,medio,"GASTO",25,hoy,"Prueba"));
                operaciones.Anular(anular,0,"Excluir");
                var transferencias=new TransferenciaService(new TransferenciaRepository(fabrica),acceso);
                transferencias.Registrar(new Transferencia(id,destino,10,hoy,null));
                var mes=hoy.ToString("yyyy-MM",System.Globalization.CultureInfo.InvariantCulture);
                plan.Guardar(new Presupuesto { Periodo=mes,Limite=20,IdCategoria=gasto });
                var s=plan.BuscarSuscripcion(plan.Guardar(new Suscripcion { Nombre="Servicio",IdCategoria=gasto,
                    Precio=12,Frecuencia="MENSUAL",Vencimiento=hoy }));
                plan.Guardar(new Pago(s) { Importe=12,IdCuenta=id,IdMetodo=medio,Fecha=hoy,Periodo=mes });
                var b=plan.BuscarPrestamo(plan.Guardar(new Prestamo { IdCuenta=id,Capital=100,Interes=4,
                    Costos=2,Cuotas=1,Fecha=hoy,Entidad="Temporal" }));
                plan.Guardar(new Pago(b) { Importe=20,Interes=4,Costos=2,IdCuenta=id,IdMetodo=medio,Fecha=hoy });
                using (var inicio=VentanaPlan("FrmPrincipal",acceso.SesionActual))
                using (var reportes=VentanaPlan("FrmReportes",plan))
                {
                    inicio.GetType().GetMethod("Conectar",BindingFlags.Instance|BindingFlags.NonPublic)
                        .Invoke(inicio,new object[] { plan });
                    inicio.Show();
                    reportes.Show();
                    Application.DoEvents();
                    string tarjeta=ControlDe<Label>(inicio,"indicador2").Text;
                    var resumen=ControlDe<Label>(reportes,"totales");
                    foreach (var texto in new[] {"S/ 75.00","S/ 18.00","S/ 57.00"})
                    {
                        Assert.Contains(texto,tarjeta);
                        Assert.Contains(texto,resumen.Text);
                    }
                    Assert.Contains("S/ 637.00",ControlDe<Label>(inicio,"indicador0").Text);
                    Assert.Contains("S/ 80.00",ControlDe<Label>(inicio,"indicador3").Text);
                    var informe=ControlDe<ComboBox>(reportes,"informe");
                    var tabla=ControlDe<DataGridView>(reportes,"historial");
                    int[] esperadas={4,2,1,4,1,1,1,1,1,1};
                    Assert.HasCount(esperadas.Length,informe.Items.Cast<object>().ToList());
                    for (int i=0;i<esperadas.Length;i++)
                    {
                        informe.SelectedIndex=i;
                        Assert.HasCount(esperadas[i],tabla.Rows.Cast<DataGridViewRow>().ToList(),informe.Text);
                    }
                    informe.SelectedIndex=0;
                    ControlDe<ComboBox>(reportes,"tipo").SelectedItem="GASTO";
                    Assert.IsNull(tabla.DataSource);
                    Assert.Contains("Actualizar",resumen.Text);
                    Accion(reportes,"Actualizar").PerformClick();
                    Assert.HasCount(2,tabla.Rows.Cast<DataGridViewRow>().ToList());
                    Assert.Contains("S/ 18.00",resumen.Text);
                    Accion(reportes,"Limpiar filtros").PerformClick();
                    Assert.HasCount(4,tabla.Rows.Cast<DataGridViewRow>().ToList());
                }
            });

            // Otra base evita mezclar los importes de los diez informes con la carga masiva.
            ConPlan((entorno,acceso,plan)=>
            {
                var hoy=DateTime.Today;
                var cuentas=new CuentaService(new CuentaRepository(entorno.Fabrica),acceso);
                long id=cuentas.Registrar(new Cuenta(1,"Origen","EFECTIVO",100,hoy,null));
                var f=plan.Leer();
                using (var reportes=VentanaPlan("FrmReportes",plan))
                {
                    reportes.Show();
                    Application.DoEvents();
                    var tabla=ControlDe<DataGridView>(reportes,"historial");
                    var pie=ControlDe<Label>(reportes,"totales");
                    var actualizar=Accion(reportes,"Actualizar");
                    OperacionesDia3Tests.CargarVolumen(entorno,id,
                        f.Categorias.First(c=>c.Tipo=="INGRESO").Id,
                        f.Categorias.First(c=>c.Tipo=="GASTO").Id,f.Metodos.First().Id,hoy);
                    int repintados=0;
                    tabla.Paint+=(s,e)=>repintados++;
                    var reloj=Stopwatch.StartNew();
                    actualizar.PerformClick();
                    long sincrono=reloj.ElapsedMilliseconds;
                    tabla.Refresh();
                    pie.Refresh();
                    Application.DoEvents();
                    reloj.Stop();
                    TestContext.WriteLine("Interfaz 10000. Actualizar {0} ms. Hasta repintado {1} ms.",
                        sincrono,reloj.ElapsedMilliseconds);
                    Assert.IsGreaterThan(0,repintados);
                    Assert.HasCount(10000,tabla.Rows.Cast<DataGridViewRow>().ToList());
                    Assert.Contains("S/ 100.00",pie.Text);
                    Assert.Contains("S/ 50.00",pie.Text);
                }
            });
        }

        [STATestMethod]
        public void CalidadDia4EditorPresupuestoCancelacionYGuardadoConComa()
        {
            ConPlan((entorno,acceso,plan)=>
            {
                using (var lista=VentanaPlan("FrmPlan",plan,"Presupuestos",0L))
                {
                    lista.Show();
                    Application.DoEvents();
                    CompletarPresupuesto(lista,false);
                    Assert.IsEmpty(plan.Leer().Presupuestos);
                    CompletarPresupuesto(lista,true);
                    Assert.AreEqual(42.15m,plan.Leer().Presupuestos.Single().Limite);
                    Assert.HasCount(1,ControlDe<DataGridView>(lista,"historial").Rows.Cast<DataGridViewRow>().ToList());
                }
                ComprobarFechaHeredada(entorno,acceso,plan);
            });
        }

        private static void ComprobarFechaHeredada(EntornoSQLite entorno,AutenticacionService acceso,PlanService plan)
        {
            var cuentas=new CuentaService(new CuentaRepository(entorno.Fabrica),acceso);
            long id=cuentas.Registrar(new Cuenta(1,"Origen","EFECTIVO",100,DateTime.Today,null));
            var informe=plan.Leer();
            long gasto=informe.Categorias.First(c=>c.Tipo=="GASTO").Id;
            var movimientos=new MovimientoService(new MovimientoRepository(entorno.Fabrica),acceso);
            long pago=movimientos.Registrar(new Movimiento(1,id,gasto,informe.Metodos.First().Id,
                "GASTO",2,DateTime.Today,"Servicio heredado"));
            using (var db=entorno.Fabrica.Abrir())
                EntornoSQLite.Ejecutar(db,@"INSERT INTO Suscripcion(id_usuario,id_categoria,nombre,frecuencia,proximo_vencimiento)
                    VALUES(1,@p0,'Heredada','MENSUAL','2020-01-20');
                    INSERT INTO PagoSuscripcion(id_suscripcion,id_movimiento,periodo) VALUES(1,@p1,'2020-01')",gasto,pago);

            bool PermiteEditarFecha(Suscripcion valor)
            {
                using (var editor=VentanaPlan("EditorPlan",informe,valor,"Rectificar",new Action(()=>{}),false))
                    return Descendientes(editor).OfType<TextBox>().Single(c=>c.AccessibleName=="Vence (AAAA-MM-DD)").Enabled;
            }

            informe=plan.Leer();
            var s=informe.Suscripciones.Single();
            Assert.IsTrue(s.RequiereFecha);
            Assert.IsTrue(PermiteEditarFecha(s));
            s.Motivo="Confirmar vencimiento pendiente";
            s.Vencimiento=new DateTime(2020,2,20);
            plan.Guardar(s);
            informe=plan.Leer();
            var actualizado=informe.Suscripciones.Single();
            Assert.AreEqual(s.Vencimiento,actualizado.Vencimiento);
            Assert.IsFalse(actualizado.RequiereFecha);
            Assert.IsFalse(PermiteEditarFecha(actualizado));
            Assert.AreEqual(98m,informe.Saldo);
        }

        // La ventana raíz controla los dos niveles modales. No buscar ventanas de otros procesos.
        private static void CompletarPresupuesto(Form lista,bool confirmar)
        {
            Exception fallo=null;
            bool respondido=false;
            var tiempo=Stopwatch.StartNew();
            using (var abrir=new Timer { Interval=80 })
            using (var respuesta=new Timer { Interval=60 })
            {
                Form editor=null;
                abrir.Tick+=(sender,args)=>
                {
                    editor=Application.OpenForms.Cast<Form>().FirstOrDefault(x=>
                        x.GetType().Name=="EditorPlan" && x.Visible);
                    if (editor==null)
                    {
                        if (tiempo.Elapsed.TotalSeconds<8) return;
                        fallo=new TimeoutException("No apareció el editor de presupuesto.");
                        var aviso=GetLastActivePopup(lista.Handle);
                        if (aviso!=IntPtr.Zero && aviso!=lista.Handle)
                            PostMessage(aviso,0x0010,IntPtr.Zero,IntPtr.Zero);
                        return;
                    }
                    abrir.Stop();
                    try
                    {
                        Descendientes(editor).OfType<ComboBox>().Single().SelectedIndex=0;
                        Descendientes(editor).OfType<TextBox>().Single(x=>x.AccessibleName=="Límite (S/)").Text="42,15";
                        respuesta.Start();
                        Accion(editor,"Guardar").PerformClick();
                        respuesta.Stop();
                        if (!confirmar) Accion(editor,"Volver").PerformClick();
                    }
                    catch (Exception error) { fallo=error; }
                    finally
                    {
                        respuesta.Stop();
                        if (editor.Visible) editor.Close();
                    }
                };
                respuesta.Tick+=(sender,args)=>
                {
                    var dialogo=GetLastActivePopup(lista.Handle);
                    if (dialogo==IntPtr.Zero || dialogo==lista.Handle || dialogo==editor.Handle) return;
                    if (tiempo.Elapsed.TotalSeconds>12)
                    {
                        fallo=new TimeoutException("No finalizó la confirmación del presupuesto.");
                        PostMessage(dialogo,0x0010,IntPtr.Zero,IntPtr.Zero);
                    }
                    else if (!respondido)
                        respondido=PostMessage(dialogo,0x0111,(IntPtr)(confirmar?6:7),IntPtr.Zero);
                };
                abrir.Start();
                Accion(lista,"Nuevo").PerformClick();
                abrir.Stop();
                Assert.IsNull(fallo,fallo?.ToString());
                Assert.IsTrue(respondido);
            }
        }
    }
}

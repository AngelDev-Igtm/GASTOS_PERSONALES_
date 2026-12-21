using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using GastosPersonales.CORE.Models;
using GastosPersonales.CORE.Services;
using static GASTOS_PERSONALES.Forms.EstiloPlan;

namespace GASTOS_PERSONALES.Forms
{
    public partial class FrmPrincipal
    {
        private PlanService plan;
        private TabControl panelInicio;

        internal void Conectar(PlanService servicio)
        {
            plan=servicio;
            foreach (var boton in new[] { opcionPresupuestos,opcionSuscripciones,opcionPrestamos,opcionReportes })
                boton.ForeColor=Texto;
            contenido.Controls.Remove(movimientos);
            contenido.Controls.Remove(resumen);
            movimientos.Dispose();
            resumen.Dispose();
            panelInicio=new TabControl { Name="panelInicio",Dock=DockStyle.Fill,Multiline=true,Font=new Font("Segoe UI",10) };
            contenido.Controls.Add(panelInicio,0,3);
            contenido.SetRowSpan(panelInicio,2);
            opcionInicio.Click+=(s,e)=>ActualizarInicio();
            Shown+=(s,e)=>ActualizarInicio();
        }

        internal void ActualizarInicio()
        {
            if (plan==null || IsDisposed) return;
            int pagina=Math.Max(panelInicio.SelectedIndex,0);
            panelInicio.SuspendLayout();
            try
            {
                while (panelInicio.TabCount>0) panelInicio.TabPages[0].Dispose();
                foreach (var tarjeta in new[] { indicador0,indicador1,indicador2,indicador3 })
                    tarjeta.Text="Sin datos";
                var f=plan.Leer();
                var hoy=DateTime.Today;
                var inicio=new DateTime(hoy.Year,hoy.Month,1);
                var filtro=new FiltroInforme { Desde=inicio,Hasta=inicio.AddMonths(1).AddDays(-1),Anulada=false };
                f.CalcularFlujo(filtro,out decimal ingresos,out decimal gastos);
                var presupuestos=f.Presupuestos.Where(b=>b.Periodo==inicio.ToString("yyyy-MM",CultureInfo.InvariantCulture)).ToList();
                int alertas=presupuestos.Count(x=>x.Disponible<0);
                seccion.Text="Inicio · "+hoy.ToString("MMMM yyyy",CultureInfo.GetCultureInfo("es-PE"))+
                    (alertas>0?" · Excedidos: "+alertas:"");
                indicador0.Text="Saldo total\r\n"+Dinero(f.Saldo);
                indicador1.Text="Activas   "+Dinero(f.Disponible)+"\r\nInactivas   "+Dinero(f.Inactivo);
                indicador2.Text="Ingresos   "+Dinero(ingresos)+"\r\nGastos   "+Dinero(gastos)+"\r\nBalance   "+Dinero(ingresos-gastos);
                indicador3.Text="Deuda   "+Dinero(f.Deuda)+"\r\nPosición neta   "+Dinero(f.Posicion);
                Listado("Actividad reciente",f.Consultar(new FiltroInforme { Anulada=false }).Take(20)
                    .Select(x=>new { x.Fecha,x.Tipo,x.Importe,x.Cuenta,x.Categoria,x.Concepto,x.Destino }).ToList());
                Listado("Presupuestos",presupuestos);
                Listado("Servicios",f.Suscripciones.Where(s=>s.Estado=="ACTIVA")
                    .Select(s=>new { s.Vencimiento,s.Nombre,s.Precio,s.Frecuencia,s.Categoria, Aviso=s.RequiereFecha?"Confirmar fecha":"" }).ToList());
                Listado("Vencimientos",f.Prestamos.Where(b=>b.Deuda>0 && b.Vencimiento.HasValue)
                    .Select(b=>new { b.Vencimiento,b.Entidad,b.Deuda,b.Cuotas }).ToList());
                var meses=Enumerable.Range(-5,6).Select(i=>
                {
                    var mes=inicio.AddMonths(i);
                    var rango=new FiltroInforme { Desde=mes,Hasta=mes.AddMonths(1).AddDays(-1) };
                    f.CalcularFlujo(rango,out decimal entrada,out decimal salida);
                    return new { Mes=mes.ToString("yyyy-MM",CultureInfo.InvariantCulture),
                        Entrada=entrada,Salida=salida };
                }).ToList();
                var comparacion=Grafico("Ingresos y gastos");
                var evolucion=Grafico("Balance mensual");
                decimal max=meses.Max(m=>Math.Max(m.Entrada,m.Salida));
                foreach (var mes in meses)
                {
                    BarraMes(comparacion,mes.Mes+"  Ingresos",mes.Entrada,max,Verde);
                    BarraMes(comparacion,mes.Mes+"  Gastos",mes.Salida,max,Naranja);
                    decimal neto=mes.Entrada-mes.Salida;
                    BarraMes(evolucion,mes.Mes,neto,max,neto<0?Rojo:Verde);
                }
                var distribucion=Grafico("Gastos del mes");
                foreach (var grupo in f.Consultar(filtro).Where(x=>x.Tipo=="GASTO").GroupBy(x=>x.Categoria)
                    .OrderByDescending(g=>g.Sum(x=>x.Importe)))
                    BarraMes(distribucion,grupo.Key,grupo.Sum(x=>x.Importe),gastos,Naranja);
                var consumo=Grafico("Uso de límites");
                foreach (var b in presupuestos)
                    BarraMes(consumo,b.Categoria,b.Porcentaje,100,b.Disponible<0?Rojo:b.Estado=="Normal"?Azul:Naranja,true);
                panelInicio.SelectedIndex=Math.Min(pagina,panelInicio.TabCount-1);
            }
            catch (Exception)
            {
                while (panelInicio.TabCount>0) panelInicio.TabPages[0].Dispose();
                foreach (var tarjeta in new[] { indicador0,indicador1,indicador2,indicador3 })
                    tarjeta.Text="Sin datos";
                seccion.Text="No se pudo actualizar. Pulsa Inicio para reintentar.";
            }
            finally
            {
                panelInicio.ResumeLayout();
                indicadores.Refresh();
            }
        }

        private TabPage Pagina(string titulo)
        {
            var p=new TabPage(titulo) { BackColor=Superficie,ForeColor=Texto,Padding=new Padding(10) };
            panelInicio.TabPages.Add(p);
            return p;
        }
        private void Listado<T>(string titulo,List<T> datos)
        {
            var p=Pagina(titulo);
            if (datos.Count==0) { p.Controls.Add(Rotulo("Sin registros para mostrar.")); return; }
            var tabla=Tabla();
            p.Controls.Add(tabla);
            tabla.DataSource=datos;
        }
        private TableLayoutPanel Grafico(string titulo)
        {
            var filas=new TableLayoutPanel { ColumnCount=3,Dock=DockStyle.Fill,AutoScroll=true };
            filas.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,32));
            filas.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,43));
            filas.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,25));
            filas.Controls.Add(Rotulo("Sin registros para el mes."));
            Pagina(titulo).Controls.Add(filas);
            return filas;
        }
        private static void BarraMes(TableLayoutPanel filas,string nombre,decimal valor,decimal escala,Color color,bool porcentaje=false)
        {
            if (filas.RowCount==0) filas.Controls[0].Dispose();
            int i=filas.RowCount++;
            decimal proporcion=escala>0?Math.Min(1m,Math.Abs(valor)/escala):0;
            var pista=new Panel { BackColor=Fondo,Height=14,Dock=DockStyle.Top,Margin=new Padding(6,12,6,12) };
            var barra=new Panel { BackColor=color,Dock=DockStyle.Left };
            pista.Controls.Add(barra);
            pista.Resize+=(s,e)=>barra.Width=(int)(pista.ClientSize.Width*proporcion);
            barra.Width=(int)(pista.ClientSize.Width*proporcion);
            filas.Controls.Add(Rotulo(nombre),0,i);
            filas.Controls.Add(pista,1,i);
            filas.Controls.Add(Rotulo(porcentaje?valor.ToString("N2")+" %":Dinero(valor)),2,i);
        }
    }
}

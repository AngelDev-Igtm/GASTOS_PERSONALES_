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
    internal sealed class FrmReportes : Form
    {
        private readonly PlanService servicio;
        private readonly DataGridView tabla=Tabla();
        private readonly ComboBox informe=Lista("Ingresos y gastos","Gastos por categoría","Ingresos por categoría",
            "Movimientos por cuenta","Transferencias","Presupuestos","Suscripciones","Pagos de servicios",
            "Préstamos y deuda","Pagos de préstamos");
        private readonly ComboBox tipo=Lista("Todos","INGRESO","GASTO","TRANSFERENCIA");
        private readonly ComboBox cuenta=Lista("Todas");
        private readonly ComboBox categoria=Lista("Todas");
        private readonly ComboBox estado=Lista();
        private readonly Label pie=Rotulo("");
        private readonly DateTimePicker desde=Selector(), hasta=Selector();
        private static DateTimePicker Selector() => new DateTimePicker { Format=DateTimePickerFormat.Short,
            ShowCheckBox=true,Checked=false,Width=145 };

        internal FrmReportes(PlanService servicio)
        {
            this.servicio=servicio;
            Preparar(this,"Reportes · Importes en soles");
            informe.Width=230;
            informe.Name="informe";
            cuenta.Name="cuenta";
            categoria.Name="categoria";
            tipo.Name="tipo";
            estado.Name="estado";
            desde.Name="desde";
            hasta.Name="hasta";
            pie.Name="totales";
            foreach (var lista in new[] { cuenta,categoria,tipo,estado })
                lista.SelectedIndexChanged+=InvalidarConsulta;
            desde.ValueChanged+=InvalidarConsulta;
            hasta.ValueChanged+=InvalidarConsulta;
            var opciones=Barra();
            opciones.Controls.AddRange(new Control[] { informe,Rotulo("Desde"),desde,Rotulo("Hasta"),hasta,
                Boton("Mes de inicio",()=>
                {
                    desde.Value=new DateTime(desde.Value.Year,desde.Value.Month,1);
                    hasta.Value=desde.Value.AddMonths(1).AddDays(-1);
                    desde.Checked=hasta.Checked=true;
                    Consultar();
                }),Rotulo("Cuenta"),cuenta,Rotulo("Categoría"),categoria,Rotulo("Tipo"),tipo,Rotulo("Estado"),estado,
                Boton("Actualizar",Consultar,true),Boton("Limpiar filtros",Limpiar) });
            Controls.Add(tabla);
            pie.Dock=DockStyle.Bottom;
            pie.Padding=new Padding(4,10,4,4);
            Controls.Add(pie);
            Controls.Add(opciones);
            informe.SelectedIndexChanged+=(s,e)=>Proteger(this,Limpiar);
            Shown+=(s,e)=>Proteger(this,()=>
            {
                var f=servicio.Leer();
                cuenta.Items.AddRange(f.Cuentas.ToArray());
                categoria.Items.AddRange(f.Categorias.ToArray());
                Limpiar(f);
            });
        }

        private void InvalidarConsulta(object sender,EventArgs e)
        {
            tabla.DataSource=null;
            pie.Text="Filtros modificados. Pulsa Actualizar para consultar los resultados.";
        }

        private void Limpiar() => Limpiar(null);

        private void Limpiar(InformeFinanciero inicial)
        {
            int i=informe.SelectedIndex;
            desde.Checked=hasta.Checked=false;
            cuenta.SelectedIndex=categoria.SelectedIndex=tipo.SelectedIndex=0;
            tipo.Enabled=i==0 || i==3;
            cuenta.Enabled=i!=5 && i!=6;
            categoria.Enabled=i<4 || i>=5 && i<=7;
            estado.Items.Clear();
            estado.Items.Add("Todos");
            if (i==5) estado.Items.AddRange(new object[] {"Normal","Advertencia","Agotado","Excedido"});
            else if (i==6) estado.Items.AddRange(new object[] {"ACTIVA","PAUSADA","CANCELADA"});
            else if (i==8) estado.Items.AddRange(new object[] {"Pendiente","Liquidado","Anulado"});
            else estado.Items.AddRange(new object[] {"Vigentes","Anulados"});
            estado.SelectedIndex=i==5 || i==6 || i==8?0:1;
            Consultar(inicial);
        }

        private bool Estado(string valor) => estado.SelectedIndex==0 || estado.Text==valor;

        private void Mostrar<T>(List<T> filas,string totales)
        {
            tabla.DataSource=filas;
            pie.Text=(filas.Count==0?"Sin registros.  ":filas.Count+" registros.  ")+totales;
        }

        private void Consultar() => Consultar(null);

        private void Consultar(InformeFinanciero inicial)
        {
            tabla.DataSource=null;
            pie.Text="";
            int i=informe.SelectedIndex;
            var f=inicial ?? servicio.Leer();
            var filtro=new FiltroInforme { Desde=desde.Checked?desde.Value.Date:DateTime.MinValue,
                Hasta=hasta.Checked?hasta.Value.Date:DateTime.MaxValue,Cuenta=(cuenta.SelectedItem as OpcionPlan)?.Id ?? 0,
                Categoria=(categoria.SelectedItem as OpcionPlan)?.Id ?? 0,Tipo=tipo.SelectedIndex==0?null:tipo.Text,
                Anulada=estado.Text=="Anulados"?true:estado.Text=="Vigentes"?(bool?)false:null };
            if (filtro.Desde>filtro.Hasta) throw new ArgumentException("Revisa el intervalo de fechas.");
            if (i==5)
            {
                var filas=f.Presupuestos.Where(b=>Estado(b.Estado) && (filtro.Categoria==0 || b.IdCategoria==filtro.Categoria)
                    && string.CompareOrdinal(b.Periodo,filtro.Desde.ToString("yyyy-MM",CultureInfo.InvariantCulture))>=0
                    && string.CompareOrdinal(b.Periodo,filtro.Hasta.ToString("yyyy-MM",CultureInfo.InvariantCulture))<=0).ToList();
                Mostrar(filas,"Meses completos · Límite "+Dinero(filas.Sum(b=>b.Limite))+" · Consumo "+Dinero(filas.Sum(b=>b.Consumido)));
            }
            else if (i==6)
            {
                var filas=f.Suscripciones.Where(s=>Estado(s.Estado) && (filtro.Categoria==0 || s.IdCategoria==filtro.Categoria)
                    && ((!desde.Checked && !hasta.Checked) || s.Vencimiento>=filtro.Desde && s.Vencimiento<=filtro.Hasta)).ToList();
                Mostrar(filas,"Por próximo vencimiento · Activas "+filas.Count(x=>x.Estado=="ACTIVA")+" · Los precios son previsiones.");
            }
            else if (i==8)
            {
                var filas=f.Prestamos.Where(b=>Estado(b.Estado) && filtro.Acepta(b.Fecha,b.IdCuenta,0,b.Anulado)).ToList();
                Mostrar(filas,"Por desembolso · Deuda actual "+Dinero(filas.Sum(b=>b.Deuda)));
            }
            else if (i==7 || i==9)
            {
                var filas=f.Pagos.Where(p=>p.Servicio==(i==7) && filtro.Acepta(p.Fecha,p.IdCuenta,p.IdCategoria,p.Anulado))
                    .OrderByDescending(p=>p.Fecha).ToList();
                Mostrar(filas,"Pagos vigentes "+Dinero(filas.Where(p=>!p.Anulado).Sum(p=>p.Total)));
            }
            else
            {
                if (i==1 || i==2) filtro.Tipo=i==1?"GASTO":"INGRESO";
                if (i==4) filtro.Tipo="TRANSFERENCIA";
                var filas=f.Consultar(filtro).ToList();
                if (i==1 || i==2)
                    Mostrar(filas.GroupBy(p=>new { p.IdCategoria,p.Categoria,p.Anulada })
                        .Select(g=>new { g.Key.Categoria,g.Key.Anulada,Importe=g.Sum(x=>x.Importe) }).ToList(),
                        "Total vigente "+Dinero(f.Total(filtro,filtro.Tipo)));
                else if (i==4) Mostrar(filas,"Transferido vigente "+Dinero(f.Total(filtro,"TRANSFERENCIA")));
                else
                {
                    f.CalcularFlujo(filtro,out decimal ingresos,out decimal gastos);
                    Mostrar(i==3?filas.OrderBy(p=>p.Cuenta).ToList():filas,
                        "Vigentes · Ingresos "+Dinero(ingresos)+" · Gastos "+Dinero(gastos)+" · Balance "+Dinero(ingresos-gastos));
                }
            }
        }
    }
}

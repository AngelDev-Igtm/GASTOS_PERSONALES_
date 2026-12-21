using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using GastosPersonales.CORE.Models;
using GastosPersonales.CORE.Helpers;
using GastosPersonales.CORE.Validators;
using static GASTOS_PERSONALES.Forms.EstiloPlan;

namespace GASTOS_PERSONALES.Forms
{
    internal sealed class EditorPlan : Form
    {
        private readonly TableLayoutPanel campos=new TableLayoutPanel { AutoSize=true,Dock=DockStyle.Top,ColumnCount=2 };
        private readonly List<Action> leer=new List<Action>();
        private readonly InformeFinanciero datos;
        private static readonly CultureInfo Cultura=CultureInfo.InvariantCulture;

        internal EditorPlan(InformeFinanciero informe,RegistroPlan valor,string accion,Action guardar,bool soloMotivo=false)
        {
            datos=informe;
            Preparar(this,accion+" · "+valor.GetType().Name+(valor.Id==0?"":" #"+valor.Id),550,570);
            campos.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,40));
            campos.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,60));
            var cuerpo=new Panel { Dock=DockStyle.Fill,AutoScroll=true };
            cuerpo.Controls.Add(campos);
            Controls.Add(cuerpo);
            if (!soloMotivo) Configurar(valor);
            if (valor.Id>0) Campo("Motivo obligatorio","",x=>valor.Motivo=x);
            var botones=Barra();
            botones.Dock=DockStyle.Bottom;
            var aceptar=Boton(soloMotivo?accion:"Guardar",()=>
            {
                foreach (var aplicar in leer) aplicar();
                if (soloMotivo) PlanValidator.Motivo(valor.Motivo);
                else PlanValidator.Validar(valor);
                GastosPersonales.DATA.Repositories.PrevalidacionFinanciera.Comprobar(guardar);
                string efecto=accion=="Eliminar" ? "Se quitará del listado y se conservará la auditoría." :
                    accion=="Anular" ? "Se mantendrá el registro anulado." : "";
                if ((accion=="Anular" || accion=="Eliminar") && valor is Pago pago && !pago.Anulado)
                    efecto+=pago.Servicio ? " Se devolverá el gasto y retrocederá el vencimiento." :
                        " Se devolverá el pago a la cuenta y aumentará la deuda pendiente.";
                if ((accion=="Anular" || accion=="Eliminar") && valor is Prestamo prestamo && !prestamo.Anulado)
                    efecto+=" Se descontará el desembolso de la cuenta.";
                if (MessageBox.Show(this,Resumen(valor)+"\r\n"+efecto+"\r\n¿Confirmas la operación?",Text,MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question,MessageBoxDefaultButton.Button2)!=DialogResult.Yes) return;
                guardar();
                DialogResult=DialogResult.OK;
            },true);
            botones.Controls.Add(aceptar);
            var volver=Boton("Volver",Close);
            botones.Controls.Add(volver);
            CancelButton=volver;
            Controls.Add(botones);
            AcceptButton=aceptar;
        }

        private string Resumen(RegistroPlan valor)
        {
            string cuenta(long id) => datos.Cuentas.FirstOrDefault(c=>c.Id==id)?.Nombre ?? "Sin cuenta";
            if (valor is Pago p)
            {
                var medio = datos.Metodos.FirstOrDefault(m=>m.Id==p.IdMetodo)?.Nombre;
                string desglose = p.Servicio ? "Período "+p.Periodo :
                    $"Capital {Dinero(p.Importe)} · Interés {Dinero(p.Interes)} · Costos {Dinero(p.Costos)}";
                return $"{p.Nombre} · {p.Fecha:yyyy-MM-dd}\r\n{cuenta(p.IdCuenta)} · {medio}\r\n{desglose}\r\nTotal {Dinero(p.Total)}";
            }
            if (valor is Prestamo b)
                return $"{b.Entidad} · {cuenta(b.IdCuenta)}\r\nDesembolso {Dinero(b.Capital)} · {b.Fecha:yyyy-MM-dd}\r\nInterés {Dinero(b.Interes)} · Costos {Dinero(b.Costos)}";
            if (valor is Presupuesto tope)
                return $"{datos.Categorias.Single(c=>c.Id==tope.IdCategoria).Nombre} · {tope.Periodo}\r\nLímite {Dinero(tope.Limite)}";
            var s=(Suscripcion)valor;
            return $"{s.Nombre} · {s.Frecuencia}\r\nPróximo vencimiento {s.Vencimiento:yyyy-MM-dd}";
        }

        private void Agregar(string titulo,Control campo,Action aplicar,bool fijo=false)
        {
            int fila=campos.RowCount++;
            campo.AccessibleName=titulo;
            campo.Dock=DockStyle.Top;
            campo.Margin=new Padding(4,6,4,6);
            campo.Enabled=!fijo;
            campos.Controls.Add(Rotulo(titulo),0,fila);
            campos.Controls.Add(campo,1,fila);
            if (!fijo) leer.Add(aplicar);
        }

        private void Campo(string nombre,string inicial,Action<string> asignar,bool fijo=false)
        {
            var caja=new TextBox { Text=inicial,BackColor=Superficie,ForeColor=Texto };
            Agregar(nombre,caja,()=>asignar(caja.Text.Trim()),fijo);
        }
        private static decimal Numero(string texto) => ConversorMonetario.LeerSoles(texto);

        private void Monto(string titulo,decimal monto,Action<decimal> asignar,bool fijo=false) =>
            Campo(titulo+" (S/)",monto.ToString("0.00",Cultura),x=>asignar(Numero(x)),fijo);

        private void FechaPlan(string titulo,DateTime? fecha,Action<DateTime?> asignar,bool opcional=false,bool fijo=false) =>
            Campo(titulo+" (AAAA-MM-DD)",fecha?.ToString("yyyy-MM-dd",Cultura),
                x=>asignar(opcional && x==""?(DateTime?)null:DateTime.ParseExact(x,"yyyy-MM-dd",Cultura)),fijo);

        private void Elegir(string titulo,IEnumerable<OpcionPlan> opciones,long actual,Action<long> asignar,bool fijo=false)
        {
            var lista=Lista(opciones.Where(x=>x.Activa || x.Id==actual).ToArray());
            lista.SelectedItem=lista.Items.Cast<OpcionPlan>().FirstOrDefault(x=>x.Id==actual);
            Agregar(titulo,lista,()=>asignar((lista.SelectedItem as OpcionPlan)?.Id ??
                throw new ArgumentException("Selecciona "+titulo.ToLowerInvariant()+".")),fijo);
        }

        private void Configurar(RegistroPlan valor)
        {
            var gastos=datos.Categorias.Where(x=>x.Tipo=="GASTO");
            if (valor is Presupuesto b)
            {
                Elegir("Categoría",gastos,b.IdCategoria,x=>b.IdCategoria=x,b.Id!=0);
                Campo("Período (AAAA-MM)",b.Periodo,x=>b.Periodo=x);
                Monto("Límite",b.Limite,x=>b.Limite=x);
            }
            if (valor is Suscripcion s)
            {
                Campo("Servicio",s.Nombre,x=>s.Nombre=x);
                Elegir("Categoría",gastos,s.IdCategoria,x=>s.IdCategoria=x,s.Id!=0);
                Campo("Precio opcional (S/)",s.Precio?.ToString("0.00",Cultura),x=>s.Precio=x==""?(decimal?)null:Numero(x));
                var lista=Lista("MENSUAL","TRIMESTRAL","ANUAL");
                lista.SelectedItem=s.Frecuencia;
                Agregar("Frecuencia",lista,()=>s.Frecuencia=lista.Text);
                // Un período heredado ya pagado también exige confirmar la siguiente fecha.
                bool fechaProtegida=s.UltimoPeriodoVigente!=null && !s.RequiereFecha;
                FechaPlan("Vence",s.Vencimiento,x=>s.Vencimiento=x,false,fechaProtegida);
            }
            if (valor is Prestamo c)
            {
                bool fijo=c.ConHistorial;
                Campo("Entidad",c.Entidad,x=>c.Entidad=x);
                Elegir("Cuenta",datos.Cuentas,c.IdCuenta,x=>c.IdCuenta=x,fijo);
                Monto("Capital",c.Capital,x=>c.Capital=x,fijo);
                Monto("Interés total",c.Interes,x=>c.Interes=x,fijo);
                Monto("Otros costos",c.Costos,x=>c.Costos=x,fijo);
                FechaPlan("Desembolso",c.Fecha,x=>c.Fecha=x.Value,false,fijo);
                FechaPlan("Vence, opcional",c.Vencimiento,x=>c.Vencimiento=x,true);
                Campo("Cuotas",c.Cuotas.ToString(Cultura),x=>c.Cuotas=long.Parse(x,Cultura));
            }
            if (valor is Pago p)
            {
                Campo("Contrato",p.Nombre+" · "+p.Contrato,x=>{},true);
                Elegir("Cuenta",datos.Cuentas,p.IdCuenta,x=>p.IdCuenta=x);
                Elegir("Método",datos.Metodos,p.IdMetodo,x=>p.IdMetodo=x);
                FechaPlan("Pago",p.Fecha,x=>p.Fecha=x.Value);
                if (p.Servicio) Campo("Período",p.Periodo,x=>{},true);
                Monto(p.Servicio?"Importe":"Capital pagado",p.Importe,x=>p.Importe=x);
                if (!p.Servicio)
                {
                    Monto("Interés pagado",p.Interes,x=>p.Interes=x);
                    Monto("Otros costos",p.Costos,x=>p.Costos=x);
                }
                Campo("Descripción",p.Observacion,x=>p.Observacion=x);
            }
        }
    }
}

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
    internal sealed class FrmPlan : Form
    {
        private readonly PlanService servicio;
        private readonly string modulo;
        private readonly long contrato;
        private readonly DataGridView tabla=Tabla();
        private readonly TextBox buscar=new TextBox { Name="buscar",Width=180 };
        private readonly TextBox periodo=new TextBox { Name="periodo",Width=90 };
        private readonly ComboBox categoria=Lista("Todas");
        private readonly Label estado=Rotulo("");
        private InformeFinanciero datos;
        private bool EsServicio => modulo=="Suscripciones";
        private bool EsTope => modulo=="Presupuestos";
        private bool EsPago => contrato!=0;

        internal FrmPlan(PlanService servicio,string modulo,long contrato=0)
        {
            this.servicio=servicio;
            this.modulo=modulo;
            this.contrato=contrato;
            Preparar(this,modulo+(EsPago?" · Pagos del contrato #"+contrato:""));
            categoria.Name="categoria";
            estado.Name="estado";
            var filtros=Barra();
            filtros.Controls.AddRange(new Control[] { Rotulo("Nombre o #ID"),buscar });
            if (EsTope)
                filtros.Controls.AddRange(new Control[] { Rotulo("Año o AAAA-MM"),periodo,Rotulo("Categoría"),categoria });
            var aplicar=Boton("Buscar",Filtrar);
            AcceptButton=aplicar;
            filtros.Controls.AddRange(new Control[] { aplicar,Boton("Limpiar filtros",()=>
                { buscar.Clear(); periodo.Clear(); categoria.SelectedIndex=0; Filtrar(); }),Boton("Actualizar",Cargar) });
            var acciones=Barra();
            acciones.Controls.Add(Boton(EsPago?"Registrar pago":"Nuevo",Nuevo,true));
            acciones.Controls.Add(Boton(EsPago?"Rectificar":"Editar",()=>Editar(Seleccion())));
            if (EsPago || modulo=="Préstamos") acciones.Controls.Add(Boton("Anular",()=>Retirar(false)));
            acciones.Controls.Add(Boton("Eliminar",()=>Retirar(true)));
            if (!EsPago && !EsTope)
            {
                acciones.Controls.Add(Boton("Registrar pago",()=>NuevoPago(Seleccion())));
                acciones.Controls.Add(Boton("Pagos",()=>
                {
                    using (var pagos=new FrmPlan(servicio,modulo,Seleccion().Id))
                    {
                        pagos.CambioConfirmado+=CambioConfirmado;
                        pagos.ShowDialog(this);
                    }
                    Cargar();
                }));
                if (EsServicio)
                {
                    acciones.Controls.Add(Boton("Pausar",()=>Estado("PAUSADA")));
                    acciones.Controls.Add(Boton("Reactivar",()=>Estado("ACTIVA")));
                    acciones.Controls.Add(Boton("Cancelar servicio",()=>Estado("CANCELADA")));
                }
            }
            acciones.Controls.Add(Boton("Ver detalles",()=>
                Detalle(this,Text,string.Join("\r\n",tabla.Columns.Cast<DataGridViewColumn>().Where(c=>c.Visible)
                    .Select(c=>c.HeaderText+"   "+(tabla.CurrentRow?.Cells[c.Index].Value is bool b ? (b?"Sí":"No") : tabla.CurrentRow?.Cells[c.Index].FormattedValue ?? "—"))))));
            acciones.Controls.Add(Boton("Historial",()=>Detalle(this,"Revisiones",servicio.Historial(Seleccion()))));
            estado.Dock=DockStyle.Bottom;
            estado.Padding=new Padding(4,8,4,4);
            Controls.Add(tabla);
            Controls.Add(estado);
            Controls.Add(acciones);
            Controls.Add(filtros);
            buscar.TextChanged+=InvalidarFiltro;
            periodo.TextChanged+=InvalidarFiltro;
            categoria.SelectedIndexChanged+=InvalidarFiltro;
            Shown+=(s,e)=>Proteger(this,Cargar);
        }

        private void InvalidarFiltro(object sender,EventArgs e)
        {
            tabla.DataSource=null;
            estado.Text="Filtro modificado. Pulsa Buscar o Intro.";
            estado.ForeColor=Texto;
        }

        private void Cargar()
        {
            tabla.DataSource=null;
            estado.Text="Sin datos actualizados. Pulsa Actualizar.";
            datos=null;
            datos=servicio.Leer();
            long? id=(categoria.SelectedItem as OpcionPlan)?.Id;
            categoria.Items.Clear();
            categoria.Items.Add("Todas");
            categoria.Items.AddRange(datos.Categorias.Where(x=>x.Tipo=="GASTO").ToArray());
            categoria.SelectedItem=(object)datos.Categorias.FirstOrDefault(x=>x.Id==id) ?? "Todas";
            Filtrar();
        }

        private bool Coincide(RegistroPlan registro,string texto)
        {
            string clave=buscar.Text.Trim();
            return clave.StartsWith("#") ? clave=="#"+registro.Id :
                texto.IndexOf(clave,StringComparison.CurrentCultureIgnoreCase)>=0;
        }

        private static bool PeriodoValido(string filtro)
        {
            if (filtro.Length==0) return true;
            if (filtro.Length!=4 && filtro.Length!=7) return false;
            string formato=filtro.Length==4 ? "yyyy" : "yyyy-MM";
            return DateTime.TryParseExact(filtro,formato,CultureInfo.InvariantCulture,DateTimeStyles.None,out _);
        }

        private void Filtrar()
        {
            if (datos==null) { Cargar(); return; }
            long? cat=(categoria.SelectedItem as OpcionPlan)?.Id;
            if (EsPago) tabla.DataSource=datos.Pagos.Where(x=>x.Contrato==contrato && x.Servicio==EsServicio &&
                Coincide(x,x.Nombre+" "+x.Periodo+" "+x.Cuenta)).OrderByDescending(x=>x.Fecha).ToList();
            else if (EsTope)
            {
                string filtro=periodo.Text;
                if (!PeriodoValido(filtro))
                {
                    tabla.DataSource=null;
                    estado.Text="Período inválido. Usa AAAA o AAAA-MM con mes de 01 a 12, o deja el campo vacío.";
                    estado.ForeColor=Naranja;
                    return;
                }
                string inicioDeAnio=filtro.Length==4 ? filtro+"-" : null;
                tabla.DataSource=datos.Presupuestos.Where(x=>Coincide(x,x.Categoria) &&
                    (cat==null || cat==x.IdCategoria) &&
                    (filtro.Length==0 || x.Periodo==filtro ||
                        (inicioDeAnio!=null && x.Periodo.StartsWith(inicioDeAnio,StringComparison.Ordinal)))).ToList();
            }
            else if (EsServicio) tabla.DataSource=datos.Suscripciones.Where(x=>Coincide(x,x.Nombre+" "+x.Estado)).ToList();
            else tabla.DataSource=datos.Prestamos.Where(x=>Coincide(x,x.Entidad+" "+x.Estado)).ToList();
            estado.Text=tabla.Rows.Count==0?"Sin registros para esta consulta.":tabla.Rows.Count+" registros · Importes en S/";
            if (EsTope && tabla.Rows.Cast<DataGridViewRow>().Any(r=>((Presupuesto)r.DataBoundItem).Disponible<0))
            {
                estado.Text+="   ·   Hay presupuestos excedidos";
                estado.ForeColor=Naranja;
            }
            else estado.ForeColor=Texto;
        }

        private RegistroPlan Seleccion() => (tabla.CurrentRow?.DataBoundItem as RegistroPlan)?.Copia()
            ?? throw new InvalidOperationException("Selecciona un registro de la lista.");

        private void Nuevo()
        {
            if (datos==null) Cargar();
            if (EsPago)
            {
                if (EsServicio) NuevoPago(datos.Suscripciones.Single(x=>x.Id==contrato));
                else NuevoPago(datos.Prestamos.Single(x=>x.Id==contrato));
            }
            else if (EsTope) Editar(new Presupuesto { Periodo=DateTime.Today.ToString("yyyy-MM",CultureInfo.InvariantCulture) });
            else if (EsServicio) Editar(new Suscripcion { Frecuencia="MENSUAL",Vencimiento=DateTime.Today });
            else Editar(new Prestamo { Fecha=DateTime.Today,Cuotas=1 });
        }

        private void NuevoPago(RegistroPlan padre)
        {
            var p=new Pago(padre) { Fecha=DateTime.Today };
            if (padre is Suscripcion s)
            {
                if (s.Estado!="ACTIVA")
                    throw new InvalidOperationException("Se necesita una suscripción activa con vencimiento.");
                if (s.RequiereFecha)
                    throw new InvalidOperationException("Edita el servicio y confirma el próximo vencimiento posterior al último período pagado.");
                p.Periodo=s.Vencimiento.Value.ToString("yyyy-MM",CultureInfo.InvariantCulture);
                p.Importe=s.Precio ?? 0;
            }
            else if (padre is Prestamo b)
            {
                if (b.Deuda<=0) throw new InvalidOperationException("No hay deuda pendiente.");
                p.IdCuenta=b.IdCuenta;
            }
            Editar(p);
        }

        private void Editar(RegistroPlan valor)
        {
            if ((valor is Pago p && p.Anulado) || (valor is Prestamo b && b.Anulado) ||
                (valor is Suscripcion s && s.Estado=="CANCELADA"))
                throw new InvalidOperationException("El registro está cerrado.");
            Abrir(valor,valor.Id==0?"Registrar":"Rectificar",()=>servicio.Guardar(valor),false);
        }

        private void Retirar(bool eliminar)
        {
            var valor=Seleccion();
            if (eliminar) Abrir(valor,"Eliminar",()=>servicio.Eliminar(valor),true);
            else Abrir(valor,"Anular",()=>servicio.Retirar(valor),true);
        }

        private void Estado(string nuevo)
        {
            var s=(Suscripcion)Seleccion();
            Abrir(s,"Cambiar a "+nuevo,()=>servicio.CambiarEstado(s,nuevo),true);
        }

        internal event Action CambioConfirmado;

        private void Abrir(RegistroPlan valor,string accion,Action guardar,bool motivo)
        {
            using (var f=new EditorPlan(datos,valor,accion,guardar,motivo))
                if (f.ShowDialog(this)!=DialogResult.OK) return;
            CambioConfirmado?.Invoke();
            try { Cargar(); }
            catch (Exception)
            {
                datos=null;
                tabla.DataSource=null;
                estado.Text="Cambio guardado. Actualiza la consulta antes de continuar.";
                MessageBox.Show(this,"Se guardó el cambio, pero no se pudo actualizar la lista. No repitas la operación.",
                    Text,MessageBoxButtons.OK,MessageBoxIcon.Warning);
            }
        }
    }
}

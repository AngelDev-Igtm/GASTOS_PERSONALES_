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
    internal static class EstiloPlan
    {
        internal static readonly Color Fondo=Color.FromArgb(15,23,42), Superficie=Color.FromArgb(30,41,59),
            Texto=Color.FromArgb(248,250,252), Azul=Color.FromArgb(37,99,235), Naranja=Color.FromArgb(249,115,22),
            Verde=Color.FromArgb(34,197,94), Rojo=Color.FromArgb(239,68,68), Gris=Color.FromArgb(148,163,184);
        internal static string Dinero(decimal valor) => "S/ "+valor.ToString("N2",CultureInfo.GetCultureInfo("es-PE"));
        internal static void Preparar(Form f,string titulo,int ancho=1100,int alto=680)
        {
            f.Text=titulo;
            f.Icon=Properties.Resources.iconofinal;
            f.BackColor=Fondo;
            f.ForeColor=Texto;
            f.Font=new Font("Segoe UI",10);
            f.AutoScaleMode=AutoScaleMode.Dpi;
            f.StartPosition=FormStartPosition.CenterParent;
            f.ClientSize=new Size(ancho,alto);
            f.MinimumSize=new Size(Math.Min(ancho,770),Math.Min(alto,450));
            f.Padding=new Padding(14);
            f.KeyPreview=true;
            f.KeyDown+=(s,e)=>{ if (e.KeyCode==Keys.Escape) f.Close(); };
        }
        internal static FlowLayoutPanel Barra() => new FlowLayoutPanel {
            Dock=DockStyle.Top,AutoSize=true,Padding=new Padding(3),BackColor=Superficie };
        internal static Label Rotulo(string texto) => new Label { Text=texto,AutoSize=true,
            UseMnemonic=false,Margin=new Padding(6,8,3,6),ForeColor=Texto };
        internal static Button Boton(string nombre,Action accion,bool principal=false)
        {
            var b=new Button { Text=nombre,AutoSize=true,BackColor=principal?Azul:Fondo,ForeColor=Texto,
                FlatStyle=FlatStyle.Flat,Padding=new Padding(6,2,6,2),Cursor=Cursors.Hand };
            if (nombre=="Eliminar") b.BackColor=Color.FromArgb(175,42,52);
            if (nombre=="Editar" || nombre=="Rectificar") b.BackColor=Color.FromArgb(13,102,102);
            b.FlatAppearance.BorderColor=principal?Azul:Gris;
            b.Click+=(s,e)=>Proteger(b.FindForm(),accion);
            return b;
        }
        internal static void Proteger(Form f,Action accion)
        {
            try { accion(); }
            catch (Exception e)
            {
                System.Diagnostics.Trace.TraceWarning("FINANCE · Operación rechazada · "+e.GetType().Name);
                string aviso=(e is InvalidOperationException || e is ArgumentException) &&
                    (e.Source=="GastosPersonales.CORE" || e.Source=="GastosPersonales.DATA" || e.Source==typeof(EstiloPlan).Assembly.GetName().Name)
                    ? e.Message.Split('\n')[0] :
                    e is FormatException || e is OverflowException ? "Revisa fechas e importes. Usa punto o coma decimal sin separadores de miles." :
                    e is System.IO.InvalidDataException ? "Hay datos financieros incompatibles. Revisa la integridad antes de continuar." :
                    "No se pudo completar la operación. Actualiza la consulta antes de reintentar.";
                MessageBox.Show(f,aviso,f.Text,MessageBoxButtons.OK,MessageBoxIcon.Warning);
            }
        }
        internal static ComboBox Lista(params object[] opciones)
        {
            var c=new ComboBox { Width=175,DropDownStyle=ComboBoxStyle.DropDownList,BackColor=Fondo,ForeColor=Texto };
            c.Items.AddRange(opciones);
            if (opciones.Length>0) c.SelectedIndex=0;
            return c;
        }
        internal static DataGridView Tabla()
        {
            var g=new DataGridView { Name="historial",ReadOnly=true,AllowUserToAddRows=false,
                AllowUserToDeleteRows=false,MultiSelect=false,SelectionMode=DataGridViewSelectionMode.FullRowSelect,
                Dock=DockStyle.Fill,BackgroundColor=Fondo,BorderStyle=BorderStyle.None,EnableHeadersVisualStyles=false,
                AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.DisplayedCells,RowHeadersVisible=false,
                GridColor=Superficie,AutoSizeRowsMode=DataGridViewAutoSizeRowsMode.DisplayedCellsExceptHeaders };
            g.ColumnHeadersDefaultCellStyle.BackColor=Superficie;
            g.ColumnHeadersDefaultCellStyle.ForeColor=Texto;
            g.DefaultCellStyle.BackColor=Fondo;
            g.DefaultCellStyle.ForeColor=Texto;
            g.DefaultCellStyle.SelectionBackColor=Azul;
            g.DefaultCellStyle.SelectionForeColor=Texto;
            g.DefaultCellStyle.Padding=new Padding(6,4,6,4);
            g.DataBindingComplete+=(s,e)=>
            {
                foreach (DataGridViewColumn c in g.Columns)
                {
                    if (c.ValueType==typeof(decimal) || c.ValueType==typeof(decimal?))
                    {
                        c.DefaultCellStyle.Format="N2";
                        c.DefaultCellStyle.Alignment=DataGridViewContentAlignment.MiddleRight;
                    }
                    if (c.Name=="Porcentaje") c.HeaderText="Consumo %";
                }
            };
            return g;
        }
        internal static void Detalle(Form padre,string titulo,string texto)
        {
            using (var f=new Form())
            {
                Preparar(f,titulo,790,470);
                f.Controls.Add(new TextBox { Dock=DockStyle.Fill,Multiline=true,ReadOnly=true,BackColor=Superficie,
                    ForeColor=Texto,ScrollBars=ScrollBars.Vertical,Text=string.IsNullOrEmpty(texto)?"Sin revisiones.":texto });
                f.ShowDialog(padre);
            }
        }
    }
}

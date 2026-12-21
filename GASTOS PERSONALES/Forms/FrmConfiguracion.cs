using System;
using System.Drawing;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;
using GastosPersonales.CORE.Services;
using GastosPersonales.DATA.Database;
using static GASTOS_PERSONALES.Forms.EstiloPlan;

namespace GASTOS_PERSONALES.Forms
{
    internal sealed class FrmConfiguracion : Form
    {
        private readonly AutenticacionService acceso;
        private readonly InicializadorBaseDatos inicializador;
        private readonly TextBox actual=Clave("actual"), nueva=Clave("nueva"),
            confirmacion=Clave("confirmacion"), anterior=Clave("respaldo");
        private readonly FlowLayoutPanel contenido=new FlowLayoutPanel();
        private readonly Label estado=Rotulo("");
        private readonly CheckBox mostrar=new CheckBox { Text="Mostrar contraseñas",AutoSize=true };
        private bool trabajando;

        internal FrmConfiguracion(AutenticacionService acceso,InicializadorBaseDatos inicializador)
        {
            this.acceso=acceso;
            this.inicializador=inicializador;
            var sesion=acceso.SesionActual ?? throw new InvalidOperationException("Inicia sesión para abrir Configuración.");
            Preparar(this,"Configuración · FINANCE",740,680);
            contenido.Dock=DockStyle.Fill;
            contenido.AutoScroll=true;
            contenido.WrapContents=false;
            contenido.FlowDirection=FlowDirection.TopDown;
            Controls.Add(contenido);
            contenido.Controls.Add(Rotulo("Cuenta local   ·   "+sesion.NombreUsuario+"   ·   Sesión desde "+sesion.FechaInicio.ToLocalTime().ToString("g")));
            contenido.Controls.Add(Rotulo("La contraseña actual es obligatoria en todas las operaciones."));
            Campo("Contraseña actual *",actual);
            Campo("Nueva · 15 a 128 caracteres",nueva);
            Campo("Confirmar contraseña nueva",confirmacion);
            mostrar.CheckedChanged+=(s,e)=>
            {
                foreach (var campo in new[]{actual,nueva,confirmacion,anterior})
                    campo.UseSystemPasswordChar=!mostrar.Checked;
            };
            contenido.Controls.Add(mostrar);
            contenido.Controls.Add(Boton("Cambiar contraseña",Cambiar,true));
            var aviso=Rotulo("Respaldo local sin cifrar. Guárdalo en una carpeta privada. No se reemplazan archivos.");
            aviso.ForeColor=Naranja;
            contenido.Controls.Add(aviso);
            Campo("Clave de la copia si era distinta",anterior);
            var acciones=Barra();
            acciones.Controls.Add(Boton("Crear respaldo",Crear,true));
            acciones.Controls.Add(Boton("Restaurar respaldo",Restaurar));
            acciones.Controls.Add(Boton("Cerrar",Close));
            contenido.Controls.Add(acciones);
            contenido.Controls.Add(Rotulo("Acerca de FINANCE   ·   Finanzas personales en soles   ·   Angel Eloy Marin Diaz"));
            contenido.Controls.Add(Rotulo("Compilación "+Application.ProductVersion+" · Candidata del día 5   ·   SQLite V"+InicializadorBaseDatos.VersionActual));
            estado.MaximumSize=new Size(630,0);
            estado.Name="estado";
            contenido.Controls.Add(estado);
            FormClosing+=(s,e)=>e.Cancel=trabajando;
        }

        private static TextBox Clave(string nombre) => new TextBox { Name=nombre,UseSystemPasswordChar=true,
            MaxLength=128,Width=300,BackColor=Superficie,ForeColor=Texto };

        private void Campo(string nombre,TextBox campo)
        {
            var fila=Barra();
            var rotulo=Rotulo(nombre);
            rotulo.AutoSize=false;
            rotulo.Size=new Size(248,26);
            campo.AccessibleName=nombre;
            fila.Controls.Add(rotulo);
            fila.Controls.Add(campo);
            contenido.Controls.Add(fila);
        }

        private bool Acepta(string texto) => MessageBox.Show(this,texto,Text,MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning,MessageBoxDefaultButton.Button2)==DialogResult.Yes;

        private void Cambiar()
        {
            string clave=actual.Text,valor=nueva.Text,repetida=confirmacion.Text;
            if (Acepta("Al cambiar la contraseña se cerrará la sesión. ¿Continuar?"))
                Ejecutar(()=>{ acceso.CambiarPassword(clave,valor,repetida); return "Contraseña cambiada. Vuelve a iniciar sesión y crea un nuevo respaldo para habilitar la recuperación de emergencia."; });
        }

        private void Crear()
        {
            using (var d=new SaveFileDialog { InitialDirectory=inicializador.CarpetaPruebas ?? "",Filter="Respaldo de FINANCE (*.db)|*.db",DefaultExt="db",
                FileName="FINANCE-"+DateTime.Now.ToString("yyyyMMdd-HHmmss")+".db",RestoreDirectory=true,DereferenceLinks=false,OverwritePrompt=false })
            {
                if (d.ShowDialog(this)!=DialogResult.OK) return;
                string ruta=d.FileName,clave=actual.Text;
                Ejecutar(()=>{ inicializador.CrearRespaldo(acceso,clave,ruta); return "Último respaldo habilitado para recuperación de emergencia en "+ruta; });
            }
        }

        private void Restaurar()
        {
            using (var d=new OpenFileDialog { InitialDirectory=inicializador.CarpetaPruebas ?? "",Filter="Respaldo propio de FINANCE (*.db)|*.db",RestoreDirectory=true,
                CheckFileExists=true,DereferenceLinks=false })
            {
                if (d.ShowDialog(this)!=DialogResult.OK) return;
                string ruta=d.FileName,clave=actual.Text,previa=anterior.Text;
                if (!Acepta("Usa solo una copia propia y de confianza.\r\n"+Path.GetFileName(ruta)+
                    "\r\nSe reemplazarán los datos y se cerrará la sesión. Se conservará tu contraseña actual y una copia preventiva. ¿Continuar?")) return;
                Ejecutar(()=>"Datos restaurados. Vuelve a iniciar sesión. Copia preventiva en "+
                    inicializador.Restaurar(acceso,clave,ruta,previa));
            }
        }

        private async void Ejecutar(Func<string> tarea)
        {
            if (trabajando || !acceso.SesionActiva) return;
            trabajando=true;
            contenido.Enabled=false;
            mostrar.Checked=false;
            foreach (var campo in new[]{actual,nueva,confirmacion,anterior}) campo.Clear();
            estado.ForeColor=Texto;
            estado.Text="Verificando la operación…";
            bool correcto=false;
            try
            {
                estado.Text=await Task.Run(tarea);
                correcto=true;
            }
            catch (Exception e)
            {
                System.Diagnostics.Trace.TraceWarning("FINANCE · Configuración · "+e.GetType().Name);
                estado.Text=(e is ArgumentException || e is InvalidOperationException) &&
                    (e.Source=="GastosPersonales.DATA" || e.Source=="GastosPersonales.CORE") ?
                    e.Message.Split('\n')[0] : "No se completó la operación. Comprueba la copia, el espacio, los permisos y si la base está en uso.";
            }
            finally
            {
                estado.ForeColor=correcto?Verde:Naranja;
                trabajando=false;
                contenido.Enabled=true;
                if (!acceso.SesionActiva)
                {
                    MessageBox.Show(this,estado.Text,Text,MessageBoxButtons.OK,correcto?MessageBoxIcon.Information:MessageBoxIcon.Warning);
                    Close();
                }
            }
        }
    }
}

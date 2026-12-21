using System;
using System.Threading.Tasks;
using System.Windows.Forms;
using GASTOS_PERSONALES.Forms;
using GastosPersonales.CORE.Services;
using GastosPersonales.DATA.Database;
using GastosPersonales.DATA.Repositories;

namespace GASTOS_PERSONALES
{
    public sealed class ContextoAplicacion : ApplicationContext
    {
        private readonly ConexionSQLite fabrica;
        private readonly InicializadorBaseDatos inicializador;
        private readonly AutenticacionService servicio;

        public ContextoAplicacion(ConexionSQLite conexion)
        {
            fabrica = conexion;
            inicializador = new InicializadorBaseDatos(conexion);
            servicio = new AutenticacionService(new UsuarioRepository(conexion), new PasswordHasher());
            Application.Idle += Iniciar;
        }

        private async void Iniciar(object sender, EventArgs e)
        {
            Application.Idle -= Iniciar;
            // Antes de mostrar el primer formulario aún puede faltar el contexto de WinForms.
            if (!(System.Threading.SynchronizationContext.Current is WindowsFormsSynchronizationContext))
                System.Threading.SynchronizationContext.SetSynchronizationContext(new WindowsFormsSynchronizationContext());
            try
            {
                bool existe = await Task.Run(() =>
                {
                    inicializador.Inicializar();
                    return servicio.ExisteUsuario();
                });
                if (existe) MostrarLogin(string.Empty);
                else
                {
                    var registro = new FrmRegistro(servicio);
                    registro.Continuar += MostrarLogin;
                    Cambiar(registro);
                }
            }
            catch (Exception)
            {
                try
                {
                    if (await Task.Run(inicializador.AdmiteRecuperacion))
                    {
                        if (await Recuperar()) MostrarLogin("Base recuperada. Inicia sesión para continuar.");
                        else ExitThread();
                        return;
                    }
                }
                catch (Exception error)
                {
                    System.Diagnostics.Trace.TraceWarning("FINANCE · Recuperación · " + error.GetType().Name);
                }
                MessageBox.Show("No se pudo abrir o recuperar la base. Conserva los archivos. Comprueba permisos, uso, respaldo acreditado y credenciales.",
                    "GASTOS PERSONALES", MessageBoxButtons.OK, MessageBoxIcon.Error);
                ExitThread();
            }
        }

        private async Task<bool> Recuperar()
        {
            string titulo = fabrica.EsPrueba ? "Recuperación · PRUEBAS" : "Recuperación de FINANCE";
            if (MessageBox.Show("Se detectó daño en la base. ¿Recuperar el último respaldo manual acreditado? " +
                "Se conservará el archivo dañado. Los cambios posteriores al respaldo no estarán en la base recuperada.",
                titulo, MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
                return false;

            using (var elegir = new OpenFileDialog { Filter = "Respaldo de FINANCE (*.db)|*.db",
                InitialDirectory = fabrica.DirectorioRespaldos, DereferenceLinks = false, RestoreDirectory = true })
            using (var datos = new Form { Text = titulo, StartPosition = FormStartPosition.CenterScreen,
                FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, MinimizeBox = false,
                AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, Padding = new Padding(12) })
            {
                if (elegir.ShowDialog() != DialogResult.OK) return false;
                var panel = new FlowLayoutPanel { AutoSize = true, FlowDirection = FlowDirection.TopDown, WrapContents = false };
                datos.Controls.Add(panel);
                var nombre = new TextBox { Width = 300 };
                var clave = new TextBox { Width = 300, UseSystemPasswordChar = true, MaxLength = 128 };
                var aceptar = new Button { Text = "Verificar y recuperar", AutoSize = true, DialogResult = DialogResult.OK };
                var cancelar = new Button { Text = "Cancelar", AutoSize = true, DialogResult = DialogResult.Cancel };
                panel.Controls.AddRange(new Control[] { new Label { Text = "Usuario", AutoSize = true }, nombre,
                    new Label { Text = "Contraseña", AutoSize = true }, clave, aceptar, cancelar });
                datos.CancelButton = cancelar;
                if (datos.ShowDialog() != DialogResult.OK) return false;
                string archivo = elegir.FileName, usuario = nombre.Text, secreto = clave.Text;
                clave.Clear();
                string original = await Task.Run(() => inicializador.Recuperar(archivo, usuario, secreto));
                MessageBox.Show("Se conservó el archivo dañado en " + original, titulo);
                return true;
            }
        }

        private void MostrarLogin(string aviso)
        {
            servicio.CerrarSesion();
            var login = new FrmLogin(servicio, aviso);
            login.Autenticado += (s, e) =>
            {
                if (s != MainForm || !servicio.SesionActiva) return;
                var principal = new FrmPrincipal(servicio.SesionActual);
                var plan = new PlanService(new PlanRepository(fabrica), servicio);
                principal.Conectar(plan);
                principal.AbrirFinanzas += modulo =>
                {
                    if (principal != MainForm || !servicio.SesionActiva) return;
                    try
                    {
                        Form ventana;
                        switch (modulo)
                        {
                            case "Configuración":
                                ventana = new FrmConfiguracion(servicio, inicializador);
                                break;
                            case "Presupuestos":
                            case "Suscripciones":
                            case "Préstamos":
                                ventana = new FrmPlan(plan, modulo);
                                break;
                            case "Reportes":
                                ventana = new FrmReportes(plan);
                                break;
                            default:
                                ventana = new FrmFinanzas(fabrica, servicio, modulo);
                                break;
                        }
                        using (ventana)
                        {
                            if (ventana is FrmFinanzas finanzas)
                                finanzas.CambioConfirmado += principal.ActualizarInicio;
                            if (ventana is FrmPlan planes)
                                planes.CambioConfirmado += principal.ActualizarInicio;
                            ventana.ShowDialog(principal);
                        }
                    }
                    catch (Exception)
                    {
                        MessageBox.Show(principal, "No se pudo abrir el módulo. Vuelve a intentarlo.", modulo);
                    }
                    finally
                    {
                        if (servicio.SesionActiva) principal.ActualizarInicio();
                        else MostrarLogin(string.Empty);
                    }
                };
                principal.SalirDeSesion += (origen, args) => MostrarLogin(string.Empty);
                Cambiar(principal);
            };
            Cambiar(login);
        }

        private void Cambiar(Form siguiente)
        {
            var anterior = MainForm;
            if (fabrica.EsPrueba) siguiente.Text = "PRUEBAS · " + siguiente.Text;
            MainForm = siguiente;
            siguiente.Show();
            anterior?.Close();
        }

        protected override void ExitThreadCore()
        {
            Application.Idle -= Iniciar;
            servicio.CerrarSesion();
            base.ExitThreadCore();
        }
    }
}

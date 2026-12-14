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
                MessageBox.Show("No se pudo abrir la base de datos. Comprueba los permisos y que no esté en uso.",
                    "GASTOS PERSONALES", MessageBoxButtons.OK, MessageBoxIcon.Error);
                ExitThread();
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
                        using (ventana) ventana.ShowDialog(principal);
                    }
                    catch (Exception)
                    {
                        MessageBox.Show(principal, "No se pudo abrir el módulo. Vuelve a intentarlo.", modulo);
                    }
                    finally { principal.ActualizarInicio(); }
                };
                principal.SalirDeSesion += (origen, args) => MostrarLogin(string.Empty);
                Cambiar(principal);
            };
            Cambiar(login);
        }

        private void Cambiar(Form siguiente)
        {
            var anterior = MainForm;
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

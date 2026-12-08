using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using GastosPersonales.CORE.Services;

namespace GASTOS_PERSONALES.Forms
{
    public partial class FrmRegistro : Form
    {
        private readonly AutenticacionService servicio;
        private bool ocupado;
        internal event Action<string> Continuar;

        public FrmRegistro()
        {
            InitializeComponent();
        }

        internal FrmRegistro(AutenticacionService servicio) : this()
        {
            this.servicio = servicio ?? throw new ArgumentNullException(nameof(servicio));
        }

        private void chkMostrarPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkMostrarPassword.Checked;
            txtConfirmarPassword.UseSystemPasswordChar = !chkMostrarPassword.Checked;
        }

        private async void Registrar_Click(object sender, EventArgs e)
        {
            if (ocupado || servicio == null) return;
            string nombre = txtUsuario.Text;
            string clave = txtPassword.Text;
            string confirmacion = txtConfirmarPassword.Text;
            string aviso = null;
            ocupado = true;
            pnlRegistro.Enabled = false;
            try
            {
                await Task.Run(() => servicio.Registrar(nombre, clave, confirmacion));
                aviso = "Cuenta creada. Ya puedes iniciar sesión.";
            }
            catch (ArgumentException error)
            {
                MostrarError(error.Message);
            }
            catch (InvalidOperationException error) when (error.Message == "Ya existe un usuario registrado.")
            {
                // Otra instancia pudo completar el alta mientras este formulario estaba abierto.
                aviso = "La cuenta ya existe. Inicia sesión.";
            }
            catch (Exception)
            {
                MostrarError("No se pudo guardar la cuenta. Inténtalo de nuevo.");
            }
            finally
            {
                txtPassword.Clear();
                txtConfirmarPassword.Clear();
                chkMostrarPassword.Checked = false;
                pnlRegistro.Enabled = true;
                ocupado = false;
            }
            if (aviso != null) Continuar?.Invoke(aviso);
            else txtPassword.Focus();
        }

        private void MostrarError(string mensaje)
        {
            lblMensaje.ForeColor = Color.FromArgb(239, 68, 68);
            lblMensaje.Text = mensaje;
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            if (ocupado && e.CloseReason == CloseReason.UserClosing) e.Cancel = true;
        }
    }
}

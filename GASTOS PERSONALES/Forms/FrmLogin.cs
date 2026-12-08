using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using GastosPersonales.CORE.Services;

namespace GASTOS_PERSONALES.Forms
{
    public partial class FrmLogin : Form
    {
        private readonly AutenticacionService servicio;
        private bool ocupado;
        private int fallos;
        internal event EventHandler Autenticado;

        public FrmLogin()
        {
            InitializeComponent();
        }

        internal FrmLogin(AutenticacionService servicio, string aviso) : this()
        {
            this.servicio = servicio ?? throw new ArgumentNullException(nameof(servicio));
            lblMensaje.ForeColor = Color.FromArgb(34, 197, 94);
            lblMensaje.Text = aviso;
        }

        private void chkMostrarPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkMostrarPassword.Checked;
        }

        private async void IniciarSesion_Click(object sender, EventArgs e)
        {
            if (ocupado || servicio == null) return;
            string nombre = txtUsuario.Text;
            string clave = txtPassword.Text;
            bool concedido = false;
            ocupado = true;
            pnlLogin.Enabled = false;
            lblMensaje.ForeColor = Color.FromArgb(239, 68, 68);
            try
            {
                concedido = await Task.Run(() => servicio.IniciarSesion(nombre, clave));
                if (!concedido)
                {
                    txtPassword.Clear();
                    lblMensaje.Text = "El nombre o la contraseña son incorrectos.";
                    fallos = Math.Min(3, fallos + 1);
                    await Task.Delay(TimeSpan.FromSeconds(fallos));
                }
            }
            catch (Exception)
            {
                lblMensaje.Text = "No se pudo consultar la cuenta. Inténtalo de nuevo.";
            }
            finally
            {
                txtPassword.Clear();
                chkMostrarPassword.Checked = false;
                pnlLogin.Enabled = true;
                ocupado = false;
            }
            if (concedido) Autenticado?.Invoke(this, EventArgs.Empty);
            else txtPassword.Focus();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            if (ocupado && e.CloseReason == CloseReason.UserClosing) e.Cancel = true;
        }
    }
}

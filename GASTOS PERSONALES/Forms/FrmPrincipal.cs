using System;
using System.ComponentModel;
using System.Windows.Forms;
using GastosPersonales.CORE.Services;

namespace GASTOS_PERSONALES.Forms
{
    public partial class FrmPrincipal : Form
    {
        private readonly SesionUsuario sesion;
        internal event Action<string> AbrirFinanzas;

        private void Finanzas_Click(object sender, EventArgs e)
        {
            AbrirFinanzas?.Invoke(((Button)sender).Text);
        }

        internal event EventHandler SalirDeSesion;

        public FrmPrincipal()
        {
            InitializeComponent();
        }

        internal FrmPrincipal(SesionUsuario sesion) : this()
        {
            this.sesion = sesion ?? throw new ArgumentNullException(nameof(sesion));
            identidad.Text = sesion.NombreUsuario + Environment.NewLine + DateTime.Today.ToLongDateString();
            identidad.UseMnemonic = false;
        }

        protected override void SetVisibleCore(bool value)
        {
            if (value && sesion == null && !DesignMode && LicenseManager.UsageMode != LicenseUsageMode.Designtime)
                throw new InvalidOperationException("Se requiere una sesión activa.");
            base.SetVisibleCore(value);
        }

        private void ModuloPendiente_Click(object sender, EventArgs e)
        {
            var opcion = (Button)sender;
            if (opcion != opcionConfiguracion)
            {
                Finanzas_Click(sender, e);
                return;
            }
            MessageBox.Show(this, "Este módulo estará disponible en una próxima etapa.",
                opcion.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void CerrarSesion_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show(this, "¿Deseas cerrar la sesión?", Text, MessageBoxButtons.YesNo,
                MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
                SalirDeSesion?.Invoke(this, EventArgs.Empty);
        }

        private void movimientos_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}

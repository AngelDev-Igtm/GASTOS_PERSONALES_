using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using GastosPersonales.CORE.Services;
using GastosPersonales.CORE.Validators;
using GastosPersonales.DATA.Repositories;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace GastosPersonales.TESTS
{
    [TestClass]
    [DoNotParallelize]
    public class NavegacionTests
    {
        public TestContext TestContext { get; set; }

        private const string Clave = "Clave sintetica de navegacion";

        // Se carga el mismo ejecutable que verifica el diagnóstico, sin invertir las referencias de capas.
        private static Assembly Presentacion()
        {
            var directorio = new DirectoryInfo(AppDomain.CurrentDomain.BaseDirectory);
            while (directorio != null && !File.Exists(Path.Combine(directorio.FullName, "GASTOS PERSONALES.slnx")))
                directorio = directorio.Parent;
            Assert.IsNotNull(directorio);
            string arquitectura = Environment.Is64BitProcess ? "x64" : "x86";
            return Assembly.LoadFrom(Path.Combine(directorio.FullName, "GASTOS PERSONALES", "bin",
                "Diagnostico", arquitectura, "GASTOS PERSONALES.exe"));
        }

        private static T ControlDe<T>(Form form, string nombre) where T : Control
        {
            return (T)form.Controls.Find(nombre, true).Single();
        }

        [DllImport("user32.dll")]
        private static extern IntPtr GetLastActivePopup(IntPtr ventana);

        [DllImport("user32.dll")]
        private static extern bool PostMessage(IntPtr ventana, uint mensaje, IntPtr parametro, IntPtr datos);

        [STATestMethod]
        public void AltaLoginPrincipalCierreYReaperturaConBaseTemporal()
        {
            using (var entorno = new EntornoSQLite())
            {
                EjecutarFlujo(entorno, false);
                EjecutarFlujo(entorno, true);
            }
        }

        private void EjecutarFlujo(EntornoSQLite entorno, bool reapertura)
        {
            var tipo = Presentacion().GetType("GASTOS_PERSONALES.ContextoAplicacion", true);
            using (var contexto = (ApplicationContext)Activator.CreateInstance(tipo, entorno.Fabrica))
            using (var reloj = new Timer { Interval = 50 })
            {
                var plazo = Stopwatch.StartNew();
                Exception fallo = null;
                int paso = 0;
                int ultimoPaso = -1;
                reloj.Tick += (s, e) =>
                {
                    try
                    {
                        if (paso != ultimoPaso)
                        {
                            TestContext.WriteLine("Paso {0} a los {1:F2} s. Ventana: {2}.", paso,
                                plazo.Elapsed.TotalSeconds, contexto.MainForm?.Name ?? "arranque");
                            ultimoPaso = paso;
                        }
                        if (plazo.Elapsed.TotalSeconds > 60)
                            throw new TimeoutException("No terminó el paso " + paso + ". Ventana: " + contexto.MainForm?.Name + ", envío habilitado: " + (contexto.MainForm?.AcceptButton as Button)?.Enabled);
                        Form form = contexto.MainForm;
                        if (form == null || !form.Visible) return;
                        if (paso == 0)
                        {
                            Assert.AreEqual(reapertura ? "FrmLogin" : "FrmRegistro", form.Name);
                            if (reapertura) { paso = 5; form.Close(); return; }
                            ControlDe<TextBox>(form, "txtUsuario").Text = "Titular";
                            ControlDe<TextBox>(form, "txtPassword").Text = Clave;
                            ControlDe<TextBox>(form, "txtConfirmarPassword").Text = Clave;
                            paso = 1;
                            ((Button)form.AcceptButton).PerformClick();
                        }
                        else if (paso == 1 && form.Name == "FrmLogin")
                        {
                            StringAssert.Contains(ControlDe<Label>(form, "lblMensaje").Text, "Cuenta creada");
                            ControlDe<TextBox>(form, "txtUsuario").Text = "Titular";
                            ControlDe<TextBox>(form, "txtPassword").Text = "Clave incorrecta de prueba";
                            paso = 6;
                            ((Button)form.AcceptButton).PerformClick();
                            Assert.IsFalse(((Button)form.AcceptButton).Enabled);
                        }
                        else if (paso == 6 && ((Button)form.AcceptButton).Enabled)
                        {
                            Assert.AreEqual("FrmLogin", form.Name);
                            StringAssert.Contains(ControlDe<Label>(form, "lblMensaje").Text, "incorrectos");
                            Assert.AreEqual(string.Empty, ControlDe<TextBox>(form, "txtPassword").Text);
                            ControlDe<TextBox>(form, "txtPassword").Text = Clave;
                            paso = 2;
                            ((Button)form.AcceptButton).PerformClick();
                        }
                        else if (paso == 2 && form.Name == "FrmPrincipal")
                        {
                            StringAssert.Contains(ControlDe<Label>(form, "identidad").Text, "Titular");
                            paso = 3;
                            // BeginInvoke permite que este temporizador atienda también el diálogo modal.
                            form.BeginInvoke(new Action(() => ControlDe<Button>(form, "btnCerrarSesion").PerformClick()));
                        }
                        else if (paso == 3)
                        {
                            IntPtr dialogo = GetLastActivePopup(form.Handle);
                            if (dialogo == IntPtr.Zero || dialogo == form.Handle) return;
                            paso = 4;
                            Assert.IsTrue(PostMessage(dialogo, 0x0111, (IntPtr)6, IntPtr.Zero)); // IDYES
                        }
                        else if (paso == 4 && form.Name == "FrmLogin")
                        {
                            Assert.AreEqual(string.Empty, ControlDe<TextBox>(form, "txtPassword").Text);
                            paso = 5;
                            form.Close();
                        }
                    }
                    catch (Exception error)
                    {
                        fallo = error;
                        reloj.Stop();
                        contexto.ExitThread();
                    }
                };
                reloj.Start();
                Application.Run(contexto);
                reloj.Stop();
                Assert.IsNull(fallo, fallo?.ToString());
                Assert.AreEqual(5, paso);
            }
        }

        [STATestMethod]
        public void PrincipalDeDisenoRechazaAperturaSinSesion()
        {
            using (var form = (Form)Presentacion().CreateInstance("GASTOS_PERSONALES.Forms.FrmPrincipal"))
                Assert.ThrowsExactly<InvalidOperationException>(() => form.Show());
        }

        [TestMethod]
        public void NombreRespetaLongitudSQLiteYRechazaCaracterNulo()
        {
            Assert.ThrowsExactly<ArgumentException>(() => UsuarioValidator.ValidarNombre("a\U0001F600"));
            Assert.ThrowsExactly<ArgumentException>(() => UsuarioValidator.ValidarNombre("abc\0def"));
            UsuarioValidator.ValidarNombre("ab\U0001F600");
        }

        [TestMethod]
        public void FechaIncompatibleSeDistingueDeCredencialesIncorrectas()
        {
            using (var entorno = new EntornoSQLite())
            {
                entorno.Inicializar();
                var servicio = new AutenticacionService(new UsuarioRepository(entorno.Fabrica), new PasswordHasher());
                servicio.Registrar("Titular", Clave, Clave);
                using (var db = entorno.Fabrica.Abrir())
                    EntornoSQLite.Ejecutar(db, "UPDATE Usuario SET fecha_creacion=@p0", "fecha incompatible");
                Assert.ThrowsExactly<InvalidDataException>(() => servicio.IniciarSesion("Titular", Clave));
                Assert.IsFalse(servicio.SesionActiva);
            }
        }
    }
}

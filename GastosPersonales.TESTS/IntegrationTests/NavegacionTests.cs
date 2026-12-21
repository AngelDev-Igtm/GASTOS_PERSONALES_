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
    public partial class NavegacionTests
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

        [STATestMethod]
        public void PrincipalAbreLosCincoModulos()
        {
            using (var entorno = new EntornoSQLite())
                EjecutarFlujo(entorno, false, true);
        }

        [STATestMethod]
        public void Dia4NavegaDesdeInicioAutenticado()
        {
            using (var entorno = new EntornoSQLite())
                EjecutarFlujo(entorno, false, true, true);
        }

        [STATestMethod]
        public void Error06ConfiguracionDesdeMenuAutenticado()
        {
            using (var entorno = new EntornoSQLite())
                EjecutarFlujo(entorno, false, probarModulos: true, configuracion: true);
        }

        private void EjecutarFlujo(EntornoSQLite entorno, bool reapertura, bool probarModulos = false, bool dia4 = false, bool configuracion = false)
        {
            var tipo = Presentacion().GetType("GASTOS_PERSONALES.ContextoAplicacion", true);
            using (var contexto = (ApplicationContext)Activator.CreateInstance(tipo, entorno.Fabrica))
            using (var reloj = new Timer { Interval = 50 })
            {
                var plazo = Stopwatch.StartNew();
                Exception fallo = null;
                int paso = 0;
                int ultimoPaso = -1;
                int indice = 0;
                string[] opciones = { "Cuentas", "Categorias", "Metodos", "Movimientos", "Transferencias" };
                if (dia4) opciones = new[] { "Presupuestos", "Suscripciones", "Prestamos", "Reportes" };
                if (configuracion) opciones = new[] { "Configuracion" };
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
                        else if (paso == 7)
                        {
                            var modal = Application.OpenForms.Cast<Form>().SingleOrDefault(x => configuracion
                                ? x.GetType().Name == "FrmConfiguracion" : dia4
                                ? x.GetType().Name == "FrmPlan" || x.GetType().Name == "FrmReportes"
                                : x.GetType().Name == "FrmFinanzas");
                            if (modal == null || !modal.Visible) return;
                            try
                            {
                                if (configuracion)
                                {
                                    Assert.IsTrue(modal.Modal);
                                    Assert.AreSame(form, modal.Owner);
                                    Assert.IsTrue(ControlDe<TextBox>(modal, "actual").UseSystemPasswordChar);
                                    foreach (var texto in new[] { "Cambiar contraseña", "Crear respaldo", "Restaurar respaldo", "Cerrar" })
                                        Assert.IsTrue(Accion(modal, texto).Visible);
                                    TestContext.WriteLine("FrmPrincipal > opcionConfiguracion > FrmConfiguracion visible y modal. Cuatro acciones visibles.");
                                }
                                else Assert.IsNotNull(ControlDe<DataGridView>(modal, "historial").DataSource);
                            }
                            finally { modal.Close(); }
                            indice++;
                            paso = 2;
                        }
                        else if (paso == 2 && form.Name == "FrmPrincipal" && probarModulos && indice < opciones.Length)
                        {
                            var boton = ControlDe<Button>(form, "opcion" + opciones[indice]);
                            if (dia4) Assert.AreEqual(8, ControlDe<TabControl>(form, "panelInicio").TabCount);
                            paso = 7;
                            form.BeginInvoke(new Action(boton.PerformClick));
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

        // Opera sobre el formulario real con la misma fábrica temporal que la sesión.
        [STATestMethod]
        public void RectificarYAnularDesdeLaGrilla()
        {
            using (var entorno = new EntornoSQLite())
            {
                entorno.Inicializar();
                var acceso = new AutenticacionService(new UsuarioRepository(entorno.Fabrica), new PasswordHasher());
                acceso.Registrar("Titular", Clave, Clave);
                Assert.IsTrue(acceso.IniciarSesion("Titular", Clave));
                var cuentas = new CuentaService(new CuentaRepository(entorno.Fabrica), acceso);
                long cuenta = cuentas.Registrar(new GastosPersonales.CORE.Models.Cuenta(1,"Prueba","EFECTIVO",500,DateTime.Today,null));
                long cat = new CategoriaRepository(entorno.Fabrica).ListarPorTipo("GASTO").First().IdCategoria;
                long medio = new MetodoPagoRepository(entorno.Fabrica).Listar().First().IdMetodo;
                var operaciones = new MovimientoService(new MovimientoRepository(entorno.Fabrica), acceso);
                long id = operaciones.Registrar(new GastosPersonales.CORE.Models.Movimiento(1,cuenta,cat,medio,"GASTO",300,DateTime.Today,"Prueba"));
                var tipo = Presentacion().GetType("GASTOS_PERSONALES.Forms.FrmFinanzas", true);
                using (var form = (Form)Activator.CreateInstance(tipo, BindingFlags.Instance | BindingFlags.NonPublic,
                    null, new object[] { entorno.Fabrica, acceso, "Movimientos" }, null))
                {
                    form.Show();
                    Application.DoEvents();
                    var grilla = ControlDe<DataGridView>(form, "historial");
                    Assert.HasCount(1, grilla.Rows.Cast<DataGridViewRow>().ToList());
                    var editar = ControlDe<Button>(form,"Editar");
                    var anular = ControlDe<Button>(form,"Anular");
                    var guardar = ControlDe<Button>(form,"Registrar");
                    Assert.IsTrue(editar.Enabled && anular.Enabled);
                    editar.PerformClick();
                    var importe = ControlDe<TextBox>(form,"importe");
                    Assert.AreEqual(300m, decimal.Parse(importe.Text, System.Globalization.CultureInfo.GetCultureInfo("es-PE")));
                    importe.Text = "80";
                    guardar.PerformClick();
                    StringAssert.Contains(ControlDe<Label>(form,"mensaje").Text, "motivo");
                    Assert.IsTrue(form.Visible && guardar.Enabled);
                    var motivo = ControlDe<TextBox>(form,"motivo");
                    motivo.Text = "Importe";
                    Responder(form, guardar, false);
                    Assert.AreEqual(200m, cuentas.Saldo(cuenta));
                    Responder(form, guardar, true);
                    Assert.AreEqual(420m, cuentas.Saldo(cuenta));
                    Assert.AreEqual(1L, grilla.Rows[0].Cells["Version"].Value);
                    motivo.Text = "Duplicado";
                    Responder(form, anular, true);
                    Assert.AreEqual(500m, cuentas.Saldo(cuenta));
                    Assert.IsTrue((bool)grilla.Rows[0].Cells["Anulada"].Value);
                    Assert.IsFalse(editar.Enabled || anular.Enabled);
                    Assert.HasCount(2, operaciones.Historial(id));
                    form.Close();
                }
            }
        }

        private static void Responder(Form form, Button boton, bool aceptar)
        {
            bool respondido = false;
            using (var reloj = new Timer { Interval = 50 })
            {
                reloj.Tick += (s,e) =>
                {
                    IntPtr dialogo = GetLastActivePopup(form.Handle);
                    if (dialogo == IntPtr.Zero || dialogo == form.Handle) return;
                    respondido = PostMessage(dialogo, 0x0111, (IntPtr)(aceptar ? 6 : 7), IntPtr.Zero);
                    if (respondido) reloj.Stop();
                };
                reloj.Start();
                boton.PerformClick();
                reloj.Stop();
                Assert.IsTrue(respondido, ControlDe<Label>(form,"mensaje").Text);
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

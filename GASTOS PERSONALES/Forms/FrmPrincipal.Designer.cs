namespace GASTOS_PERSONALES.Forms
{
    partial class FrmPrincipal
    {
        private System.Windows.Forms.TableLayoutPanel estructura;
        private System.Windows.Forms.TableLayoutPanel menu;
        private System.Windows.Forms.Label marca;
        private System.Windows.Forms.Button opcionInicio;
        private System.Windows.Forms.Button opcionMovimientos;
        private System.Windows.Forms.Button opcionMetodos;
        private System.Windows.Forms.Button opcionTransferencias;
        private System.Windows.Forms.Button opcionCuentas;
        private System.Windows.Forms.Button opcionCategorias;
        private System.Windows.Forms.Button opcionPresupuestos;
        private System.Windows.Forms.Button opcionSuscripciones;
        private System.Windows.Forms.Button opcionPrestamos;
        private System.Windows.Forms.Button opcionReportes;
        private System.Windows.Forms.Button opcionConfiguracion;
        private System.Windows.Forms.Button btnCerrarSesion;
        private System.Windows.Forms.TableLayoutPanel contenido;
        private System.Windows.Forms.Label aplicacion;
        private System.Windows.Forms.TableLayoutPanel encabezado;
        private System.Windows.Forms.Label seccion;
        private System.Windows.Forms.Label identidad;
        private System.Windows.Forms.TableLayoutPanel indicadores;
        private System.Windows.Forms.Label indicador0;
        private System.Windows.Forms.Label indicador1;
        private System.Windows.Forms.Label indicador2;
        private System.Windows.Forms.Label indicador3;
        private System.Windows.Forms.TableLayoutPanel movimientos;
        private System.Windows.Forms.Label movimientosTitulo;
        private System.Windows.Forms.Label movimientosEstado;
        private System.Windows.Forms.TableLayoutPanel resumen;
        private System.Windows.Forms.Label resumenTitulo;
        private System.Windows.Forms.Label resumenEstado;

        private void InitializeComponent()
        {
            this.estructura = new System.Windows.Forms.TableLayoutPanel();
            this.menu = new System.Windows.Forms.TableLayoutPanel();
            this.marca = new System.Windows.Forms.Label();
            this.opcionInicio = new System.Windows.Forms.Button();
            this.opcionMovimientos = new System.Windows.Forms.Button();
            this.opcionMetodos = new System.Windows.Forms.Button();
            this.opcionTransferencias = new System.Windows.Forms.Button();
            this.opcionCuentas = new System.Windows.Forms.Button();
            this.opcionCategorias = new System.Windows.Forms.Button();
            this.opcionPresupuestos = new System.Windows.Forms.Button();
            this.opcionSuscripciones = new System.Windows.Forms.Button();
            this.opcionPrestamos = new System.Windows.Forms.Button();
            this.opcionReportes = new System.Windows.Forms.Button();
            this.opcionConfiguracion = new System.Windows.Forms.Button();
            this.btnCerrarSesion = new System.Windows.Forms.Button();
            this.contenido = new System.Windows.Forms.TableLayoutPanel();
            this.aplicacion = new System.Windows.Forms.Label();
            this.encabezado = new System.Windows.Forms.TableLayoutPanel();
            this.seccion = new System.Windows.Forms.Label();
            this.identidad = new System.Windows.Forms.Label();
            this.indicadores = new System.Windows.Forms.TableLayoutPanel();
            this.indicador0 = new System.Windows.Forms.Label();
            this.indicador1 = new System.Windows.Forms.Label();
            this.indicador2 = new System.Windows.Forms.Label();
            this.indicador3 = new System.Windows.Forms.Label();
            this.movimientos = new System.Windows.Forms.TableLayoutPanel();
            this.movimientosTitulo = new System.Windows.Forms.Label();
            this.movimientosEstado = new System.Windows.Forms.Label();
            this.resumen = new System.Windows.Forms.TableLayoutPanel();
            this.resumenTitulo = new System.Windows.Forms.Label();
            this.resumenEstado = new System.Windows.Forms.Label();
            this.estructura.SuspendLayout();
            this.menu.SuspendLayout();
            this.contenido.SuspendLayout();
            this.encabezado.SuspendLayout();
            this.indicadores.SuspendLayout();
            this.movimientos.SuspendLayout();
            this.resumen.SuspendLayout();
            this.SuspendLayout();
            //
            // estructura
            //
            this.estructura.ColumnCount = 2;
            this.estructura.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 220F));
            this.estructura.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.estructura.Controls.Add(this.menu, 0, 0);
            this.estructura.Controls.Add(this.contenido, 1, 0);
            this.estructura.Dock = System.Windows.Forms.DockStyle.Fill;
            this.estructura.Location = new System.Drawing.Point(0, 0);
            this.estructura.Margin = new System.Windows.Forms.Padding(0);
            this.estructura.Name = "estructura";
            this.estructura.RowCount = 1;
            this.estructura.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.estructura.Size = new System.Drawing.Size(1280, 800);
            this.estructura.TabIndex = 0;
            //
            // menu
            //
            this.menu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.menu.ColumnCount = 1;
            this.menu.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.menu.Controls.Add(this.marca, 0, 0);
            this.menu.Controls.Add(this.opcionInicio, 0, 1);
            this.menu.Controls.Add(this.opcionMovimientos, 0, 2);
            this.menu.Controls.Add(this.opcionMetodos, 0, 10);
            this.menu.Controls.Add(this.opcionTransferencias, 0, 11);
            this.menu.Controls.Add(this.opcionCuentas, 0, 3);
            this.menu.Controls.Add(this.opcionCategorias, 0, 4);
            this.menu.Controls.Add(this.opcionPresupuestos, 0, 5);
            this.menu.Controls.Add(this.opcionSuscripciones, 0, 6);
            this.menu.Controls.Add(this.opcionPrestamos, 0, 7);
            this.menu.Controls.Add(this.opcionReportes, 0, 8);
            this.menu.Controls.Add(this.opcionConfiguracion, 0, 9);
            this.menu.Controls.Add(this.btnCerrarSesion, 0, 13);
            this.menu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.menu.Location = new System.Drawing.Point(0, 0);
            this.menu.Margin = new System.Windows.Forms.Padding(0);
            this.menu.Name = "menu";
            this.menu.Padding = new System.Windows.Forms.Padding(16, 14, 16, 14);
            this.menu.RowCount = 14;
            this.menu.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 60F));
            this.menu.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 37F));
            this.menu.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 37F));
            this.menu.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 37F));
            this.menu.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 37F));
            this.menu.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 37F));
            this.menu.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 37F));
            this.menu.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 37F));
            this.menu.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 37F));
            this.menu.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 37F));
            this.menu.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 37F));
            this.menu.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 37F));
            this.menu.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.menu.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 44F));
            this.menu.Size = new System.Drawing.Size(220, 800);
            this.menu.TabIndex = 0;
            //
            // marca
            //
            this.marca.AutoEllipsis = true;
            this.marca.Dock = System.Windows.Forms.DockStyle.Fill;
            this.marca.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.marca.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(115)))), ((int)(((byte)(22)))));
            this.marca.Location = new System.Drawing.Point(19, 14);
            this.marca.Name = "marca";
            this.marca.Size = new System.Drawing.Size(182, 60);
            this.marca.TabIndex = 0;
            this.marca.Text = "FINANCE";
            this.marca.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // opcionInicio
            //
            this.opcionInicio.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.opcionInicio.Dock = System.Windows.Forms.DockStyle.Fill;
            this.opcionInicio.FlatAppearance.BorderSize = 0;
            this.opcionInicio.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.opcionInicio.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.opcionInicio.Location = new System.Drawing.Point(19, 77);
            this.opcionInicio.Name = "opcionInicio";
            this.opcionInicio.Size = new System.Drawing.Size(182, 31);
            this.opcionInicio.TabIndex = 1;
            this.opcionInicio.TabStop = false;
            this.opcionInicio.Text = "Inicio";
            this.opcionInicio.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.opcionInicio.UseVisualStyleBackColor = false;
            //
            // opcionMovimientos
            //
            this.opcionMovimientos.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.opcionMovimientos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.opcionMovimientos.FlatAppearance.BorderSize = 0;
            this.opcionMovimientos.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.opcionMovimientos.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.opcionMovimientos.Location = new System.Drawing.Point(19, 114);
            this.opcionMovimientos.Name = "opcionMovimientos";
            this.opcionMovimientos.Size = new System.Drawing.Size(182, 31);
            this.opcionMovimientos.TabIndex = 2;
            this.opcionMovimientos.Text = "Movimientos";
            this.opcionMovimientos.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.opcionMovimientos.UseVisualStyleBackColor = false;
            this.opcionMovimientos.Click += new System.EventHandler(this.Finanzas_Click);
            //
            // opcionMetodos
            //
            this.opcionMetodos.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.opcionMetodos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.opcionMetodos.FlatAppearance.BorderSize = 0;
            this.opcionMetodos.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.opcionMetodos.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.opcionMetodos.Location = new System.Drawing.Point(19, 410);
            this.opcionMetodos.Name = "opcionMetodos";
            this.opcionMetodos.Size = new System.Drawing.Size(182, 31);
            this.opcionMetodos.TabIndex = 3;
            this.opcionMetodos.Text = "Métodos de pago";
            this.opcionMetodos.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.opcionMetodos.UseVisualStyleBackColor = false;
            this.opcionMetodos.Click += new System.EventHandler(this.Finanzas_Click);
            //
            // opcionTransferencias
            //
            this.opcionTransferencias.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.opcionTransferencias.Dock = System.Windows.Forms.DockStyle.Fill;
            this.opcionTransferencias.FlatAppearance.BorderSize = 0;
            this.opcionTransferencias.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.opcionTransferencias.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.opcionTransferencias.Location = new System.Drawing.Point(19, 447);
            this.opcionTransferencias.Name = "opcionTransferencias";
            this.opcionTransferencias.Size = new System.Drawing.Size(182, 31);
            this.opcionTransferencias.TabIndex = 4;
            this.opcionTransferencias.Text = "Transferencias";
            this.opcionTransferencias.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.opcionTransferencias.UseVisualStyleBackColor = false;
            this.opcionTransferencias.Click += new System.EventHandler(this.Finanzas_Click);
            //
            // opcionCuentas
            //
            this.opcionCuentas.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.opcionCuentas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.opcionCuentas.FlatAppearance.BorderSize = 0;
            this.opcionCuentas.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.opcionCuentas.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.opcionCuentas.Location = new System.Drawing.Point(19, 151);
            this.opcionCuentas.Name = "opcionCuentas";
            this.opcionCuentas.Size = new System.Drawing.Size(182, 31);
            this.opcionCuentas.TabIndex = 5;
            this.opcionCuentas.Text = "Cuentas";
            this.opcionCuentas.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.opcionCuentas.UseVisualStyleBackColor = false;
            this.opcionCuentas.Click += new System.EventHandler(this.Finanzas_Click);
            //
            // opcionCategorias
            //
            this.opcionCategorias.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.opcionCategorias.Dock = System.Windows.Forms.DockStyle.Fill;
            this.opcionCategorias.FlatAppearance.BorderSize = 0;
            this.opcionCategorias.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.opcionCategorias.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.opcionCategorias.Location = new System.Drawing.Point(19, 188);
            this.opcionCategorias.Name = "opcionCategorias";
            this.opcionCategorias.Size = new System.Drawing.Size(182, 31);
            this.opcionCategorias.TabIndex = 6;
            this.opcionCategorias.Text = "Categorías";
            this.opcionCategorias.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.opcionCategorias.UseVisualStyleBackColor = false;
            this.opcionCategorias.Click += new System.EventHandler(this.Finanzas_Click);
            //
            // opcionPresupuestos
            //
            this.opcionPresupuestos.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.opcionPresupuestos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.opcionPresupuestos.FlatAppearance.BorderSize = 0;
            this.opcionPresupuestos.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.opcionPresupuestos.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.opcionPresupuestos.Location = new System.Drawing.Point(19, 225);
            this.opcionPresupuestos.Name = "opcionPresupuestos";
            this.opcionPresupuestos.Size = new System.Drawing.Size(182, 31);
            this.opcionPresupuestos.TabIndex = 7;
            this.opcionPresupuestos.Text = "Presupuestos";
            this.opcionPresupuestos.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.opcionPresupuestos.UseVisualStyleBackColor = false;
            this.opcionPresupuestos.Click += new System.EventHandler(this.ModuloPendiente_Click);
            //
            // opcionSuscripciones
            //
            this.opcionSuscripciones.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.opcionSuscripciones.Dock = System.Windows.Forms.DockStyle.Fill;
            this.opcionSuscripciones.FlatAppearance.BorderSize = 0;
            this.opcionSuscripciones.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.opcionSuscripciones.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.opcionSuscripciones.Location = new System.Drawing.Point(19, 262);
            this.opcionSuscripciones.Name = "opcionSuscripciones";
            this.opcionSuscripciones.Size = new System.Drawing.Size(182, 31);
            this.opcionSuscripciones.TabIndex = 8;
            this.opcionSuscripciones.Text = "Suscripciones";
            this.opcionSuscripciones.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.opcionSuscripciones.UseVisualStyleBackColor = false;
            this.opcionSuscripciones.Click += new System.EventHandler(this.ModuloPendiente_Click);
            //
            // opcionPrestamos
            //
            this.opcionPrestamos.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.opcionPrestamos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.opcionPrestamos.FlatAppearance.BorderSize = 0;
            this.opcionPrestamos.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.opcionPrestamos.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.opcionPrestamos.Location = new System.Drawing.Point(19, 299);
            this.opcionPrestamos.Name = "opcionPrestamos";
            this.opcionPrestamos.Size = new System.Drawing.Size(182, 31);
            this.opcionPrestamos.TabIndex = 9;
            this.opcionPrestamos.Text = "Préstamos";
            this.opcionPrestamos.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.opcionPrestamos.UseVisualStyleBackColor = false;
            this.opcionPrestamos.Click += new System.EventHandler(this.ModuloPendiente_Click);
            //
            // opcionReportes
            //
            this.opcionReportes.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.opcionReportes.Dock = System.Windows.Forms.DockStyle.Fill;
            this.opcionReportes.FlatAppearance.BorderSize = 0;
            this.opcionReportes.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.opcionReportes.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.opcionReportes.Location = new System.Drawing.Point(19, 336);
            this.opcionReportes.Name = "opcionReportes";
            this.opcionReportes.Size = new System.Drawing.Size(182, 31);
            this.opcionReportes.TabIndex = 10;
            this.opcionReportes.Text = "Reportes";
            this.opcionReportes.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.opcionReportes.UseVisualStyleBackColor = false;
            this.opcionReportes.Click += new System.EventHandler(this.ModuloPendiente_Click);
            //
            // opcionConfiguracion
            //
            this.opcionConfiguracion.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.opcionConfiguracion.Dock = System.Windows.Forms.DockStyle.Fill;
            this.opcionConfiguracion.FlatAppearance.BorderSize = 0;
            this.opcionConfiguracion.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.opcionConfiguracion.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.opcionConfiguracion.Location = new System.Drawing.Point(19, 373);
            this.opcionConfiguracion.Name = "opcionConfiguracion";
            this.opcionConfiguracion.Size = new System.Drawing.Size(182, 31);
            this.opcionConfiguracion.TabIndex = 11;
            this.opcionConfiguracion.Text = "Configuración";
            this.opcionConfiguracion.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.opcionConfiguracion.UseVisualStyleBackColor = false;
            this.opcionConfiguracion.Click += new System.EventHandler(this.ModuloPendiente_Click);
            //
            // btnCerrarSesion
            //
            this.btnCerrarSesion.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.btnCerrarSesion.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCerrarSesion.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnCerrarSesion.FlatAppearance.BorderSize = 0;
            this.btnCerrarSesion.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCerrarSesion.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.btnCerrarSesion.Location = new System.Drawing.Point(19, 745);
            this.btnCerrarSesion.Name = "btnCerrarSesion";
            this.btnCerrarSesion.Size = new System.Drawing.Size(182, 38);
            this.btnCerrarSesion.TabIndex = 12;
            this.btnCerrarSesion.Text = "Cerrar sesión";
            this.btnCerrarSesion.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCerrarSesion.UseVisualStyleBackColor = false;
            this.btnCerrarSesion.Click += new System.EventHandler(this.CerrarSesion_Click);
            //
            // contenido
            //
            this.contenido.ColumnCount = 1;
            this.contenido.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.contenido.Controls.Add(this.aplicacion, 0, 0);
            this.contenido.Controls.Add(this.encabezado, 0, 1);
            this.contenido.Controls.Add(this.indicadores, 0, 2);
            this.contenido.Controls.Add(this.movimientos, 0, 3);
            this.contenido.Controls.Add(this.resumen, 0, 4);
            this.contenido.Dock = System.Windows.Forms.DockStyle.Fill;
            this.contenido.Location = new System.Drawing.Point(223, 3);
            this.contenido.Name = "contenido";
            this.contenido.Padding = new System.Windows.Forms.Padding(20);
            this.contenido.RowCount = 5;
            this.contenido.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            this.contenido.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 65F));
            this.contenido.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 100F));
            this.contenido.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 58F));
            this.contenido.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 42F));
            this.contenido.Size = new System.Drawing.Size(1054, 794);
            this.contenido.TabIndex = 1;
            //
            // aplicacion
            //
            this.aplicacion.AutoEllipsis = true;
            this.aplicacion.Dock = System.Windows.Forms.DockStyle.Fill;
            this.aplicacion.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.aplicacion.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.aplicacion.Location = new System.Drawing.Point(23, 20);
            this.aplicacion.Name = "aplicacion";
            this.aplicacion.Size = new System.Drawing.Size(1008, 36);
            this.aplicacion.TabIndex = 0;
            this.aplicacion.Text = "GASTOS PERSONALES";
            this.aplicacion.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // encabezado
            //
            this.encabezado.ColumnCount = 2;
            this.encabezado.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 40F));
            this.encabezado.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 60F));
            this.encabezado.Controls.Add(this.seccion, 0, 0);
            this.encabezado.Controls.Add(this.identidad, 1, 0);
            this.encabezado.Dock = System.Windows.Forms.DockStyle.Fill;
            this.encabezado.Location = new System.Drawing.Point(23, 59);
            this.encabezado.Name = "encabezado";
            this.encabezado.RowCount = 1;
            this.encabezado.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.encabezado.Size = new System.Drawing.Size(1008, 59);
            this.encabezado.TabIndex = 1;
            //
            // seccion
            //
            this.seccion.AutoEllipsis = true;
            this.seccion.Dock = System.Windows.Forms.DockStyle.Fill;
            this.seccion.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.seccion.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.seccion.Location = new System.Drawing.Point(3, 0);
            this.seccion.Name = "seccion";
            this.seccion.Size = new System.Drawing.Size(397, 59);
            this.seccion.TabIndex = 0;
            this.seccion.Text = "Inicio";
            this.seccion.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // identidad
            //
            this.identidad.AutoEllipsis = true;
            this.identidad.Dock = System.Windows.Forms.DockStyle.Fill;
            this.identidad.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.identidad.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.identidad.Location = new System.Drawing.Point(406, 0);
            this.identidad.Name = "identidad";
            this.identidad.Size = new System.Drawing.Size(599, 59);
            this.identidad.TabIndex = 1;
            this.identidad.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // indicadores
            //
            this.indicadores.ColumnCount = 4;
            this.indicadores.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.indicadores.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.indicadores.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.indicadores.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.indicadores.Controls.Add(this.indicador0, 0, 0);
            this.indicadores.Controls.Add(this.indicador1, 1, 0);
            this.indicadores.Controls.Add(this.indicador2, 2, 0);
            this.indicadores.Controls.Add(this.indicador3, 3, 0);
            this.indicadores.Dock = System.Windows.Forms.DockStyle.Fill;
            this.indicadores.Location = new System.Drawing.Point(23, 124);
            this.indicadores.Name = "indicadores";
            this.indicadores.RowCount = 1;
            this.indicadores.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.indicadores.Size = new System.Drawing.Size(1008, 94);
            this.indicadores.TabIndex = 2;
            //
            // indicador0
            //
            this.indicador0.AutoEllipsis = true;
            this.indicador0.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.indicador0.Dock = System.Windows.Forms.DockStyle.Fill;
            this.indicador0.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.indicador0.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.indicador0.Location = new System.Drawing.Point(3, 0);
            this.indicador0.Name = "indicador0";
            this.indicador0.Padding = new System.Windows.Forms.Padding(8);
            this.indicador0.Size = new System.Drawing.Size(246, 94);
            this.indicador0.TabIndex = 0;
            this.indicador0.Text = "Saldo disponible\r\n—";
            this.indicador0.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // indicador1
            //
            this.indicador1.AutoEllipsis = true;
            this.indicador1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.indicador1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.indicador1.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.indicador1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.indicador1.Location = new System.Drawing.Point(255, 0);
            this.indicador1.Name = "indicador1";
            this.indicador1.Padding = new System.Windows.Forms.Padding(8);
            this.indicador1.Size = new System.Drawing.Size(246, 94);
            this.indicador1.TabIndex = 1;
            this.indicador1.Text = "Ingresos\r\n—";
            this.indicador1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // indicador2
            //
            this.indicador2.AutoEllipsis = true;
            this.indicador2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.indicador2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.indicador2.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.indicador2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.indicador2.Location = new System.Drawing.Point(507, 0);
            this.indicador2.Name = "indicador2";
            this.indicador2.Padding = new System.Windows.Forms.Padding(8);
            this.indicador2.Size = new System.Drawing.Size(246, 94);
            this.indicador2.TabIndex = 2;
            this.indicador2.Text = "Gastos\r\n—";
            this.indicador2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // indicador3
            //
            this.indicador3.AutoEllipsis = true;
            this.indicador3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.indicador3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.indicador3.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.indicador3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.indicador3.Location = new System.Drawing.Point(759, 0);
            this.indicador3.Name = "indicador3";
            this.indicador3.Padding = new System.Windows.Forms.Padding(8);
            this.indicador3.Size = new System.Drawing.Size(246, 94);
            this.indicador3.TabIndex = 3;
            this.indicador3.Text = "Presupuesto mensual\r\n—";
            this.indicador3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // movimientos
            //
            this.movimientos.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.movimientos.ColumnCount = 1;
            this.movimientos.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.movimientos.Controls.Add(this.movimientosTitulo, 0, 0);
            this.movimientos.Controls.Add(this.movimientosEstado, 0, 1);
            this.movimientos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.movimientos.Location = new System.Drawing.Point(23, 229);
            this.movimientos.Margin = new System.Windows.Forms.Padding(3, 8, 3, 3);
            this.movimientos.Name = "movimientos";
            this.movimientos.Padding = new System.Windows.Forms.Padding(16);
            this.movimientos.RowCount = 2;
            this.movimientos.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.movimientos.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.movimientos.Size = new System.Drawing.Size(1008, 309);
            this.movimientos.TabIndex = 3;
            this.movimientos.Paint += new System.Windows.Forms.PaintEventHandler(this.movimientos_Paint);
            //
            // movimientosTitulo
            //
            this.movimientosTitulo.AutoEllipsis = true;
            this.movimientosTitulo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.movimientosTitulo.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.movimientosTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.movimientosTitulo.Location = new System.Drawing.Point(19, 16);
            this.movimientosTitulo.Name = "movimientosTitulo";
            this.movimientosTitulo.Size = new System.Drawing.Size(970, 42);
            this.movimientosTitulo.TabIndex = 0;
            this.movimientosTitulo.Text = "Movimientos recientes";
            this.movimientosTitulo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // movimientosEstado
            //
            this.movimientosEstado.AutoEllipsis = true;
            this.movimientosEstado.Dock = System.Windows.Forms.DockStyle.Fill;
            this.movimientosEstado.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.movimientosEstado.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.movimientosEstado.Location = new System.Drawing.Point(19, 58);
            this.movimientosEstado.Name = "movimientosEstado";
            this.movimientosEstado.Size = new System.Drawing.Size(970, 235);
            this.movimientosEstado.TabIndex = 1;
            this.movimientosEstado.Text = "Consulta el historial desde Movimientos.";
            //
            // resumen
            //
            this.resumen.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.resumen.ColumnCount = 1;
            this.resumen.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.resumen.Controls.Add(this.resumenTitulo, 0, 0);
            this.resumen.Controls.Add(this.resumenEstado, 0, 1);
            this.resumen.Dock = System.Windows.Forms.DockStyle.Fill;
            this.resumen.Location = new System.Drawing.Point(23, 549);
            this.resumen.Margin = new System.Windows.Forms.Padding(3, 8, 3, 3);
            this.resumen.Name = "resumen";
            this.resumen.Padding = new System.Windows.Forms.Padding(16);
            this.resumen.RowCount = 2;
            this.resumen.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.resumen.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.resumen.Size = new System.Drawing.Size(1008, 222);
            this.resumen.TabIndex = 4;
            //
            // resumenTitulo
            //
            this.resumenTitulo.AutoEllipsis = true;
            this.resumenTitulo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.resumenTitulo.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.resumenTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.resumenTitulo.Location = new System.Drawing.Point(19, 16);
            this.resumenTitulo.Name = "resumenTitulo";
            this.resumenTitulo.Size = new System.Drawing.Size(970, 42);
            this.resumenTitulo.TabIndex = 0;
            this.resumenTitulo.Text = "Resumen financiero";
            this.resumenTitulo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // resumenEstado
            //
            this.resumenEstado.AutoEllipsis = true;
            this.resumenEstado.Dock = System.Windows.Forms.DockStyle.Fill;
            this.resumenEstado.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.resumenEstado.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.resumenEstado.Location = new System.Drawing.Point(19, 58);
            this.resumenEstado.Name = "resumenEstado";
            this.resumenEstado.Size = new System.Drawing.Size(970, 148);
            this.resumenEstado.TabIndex = 1;
            this.resumenEstado.Text = "El resumen estará disponible cuando se incorporen los módulos financieros.";
            //
            // FrmPrincipal
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 23F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.ClientSize = new System.Drawing.Size(1280, 800);
            this.Controls.Add(this.estructura);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.Icon = global::GASTOS_PERSONALES.Properties.Resources.iconofinal;
            this.MinimumSize = new System.Drawing.Size(900, 600);
            this.Name = "FrmPrincipal";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "GASTOS PERSONALES";
            this.estructura.ResumeLayout(false);
            this.menu.ResumeLayout(false);
            this.contenido.ResumeLayout(false);
            this.encabezado.ResumeLayout(false);
            this.indicadores.ResumeLayout(false);
            this.movimientos.ResumeLayout(false);
            this.resumen.ResumeLayout(false);
            this.ResumeLayout(false);

        }
    }
}

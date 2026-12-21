using System;
using static GastosPersonales.DATA.Repositories.PrevalidacionFinanciera;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Collections.Generic;
using System.Windows.Forms;
using GastosPersonales.CORE.Models;
using GastosPersonales.CORE.Services;
using GastosPersonales.DATA.Database;
using GastosPersonales.DATA.Repositories;

namespace GASTOS_PERSONALES.Forms
{
    public sealed class FrmFinanzas : Form
    {
        private readonly CuentaService cuentas;
        private readonly CategoriaService categorias;
        private readonly MetodoPagoService metodos;
        private readonly MovimientoService movimientos;
        private readonly TransferenciaService transferencias;
        private readonly AutenticacionService acceso;
        private readonly string modulo;
        private readonly FlowLayoutPanel editor = new FlowLayoutPanel();
        private readonly FlowLayoutPanel filtros = new FlowLayoutPanel();
        private readonly DataGridView tabla = new DataGridView();
        private readonly Label mensaje = new Label();
        private readonly TextBox nombre = new TextBox();
        private readonly TextBox detalle = new TextBox();
        private readonly TextBox monto = new TextBox();
        private readonly DateTimePicker fecha = new DateTimePicker();
        private readonly DateTimePicker desde = new DateTimePicker();
        private readonly DateTimePicker hasta = new DateTimePicker();
        private readonly ComboBox tipo = Lista();
        private readonly ComboBox origen = Lista();
        private readonly ComboBox destino = Lista();
        private readonly ComboBox categoria = Lista();
        private readonly ComboBox metodo = Lista();
        private readonly ComboBox filtroCuenta = Lista();
        private readonly ComboBox filtroTipo = Lista();
        private readonly ComboBox filtroCategoria = Lista();
        private readonly Button guardar = new Button();
        private readonly TextBox motivo = new TextBox { MaxLength = 250 };
        private readonly ComboBox estado = Lista();
        private readonly TextBox buscar = new TextBox { Width = 145, AccessibleName = "Buscar por nombre, descripción o ID" };
        private readonly Button editar = new Button(), baja = new Button(), alta = new Button(),
            eliminar = new Button(), anular = new Button(), historial = new Button(), detalles = new Button();
        private long editando, version;
        private string revision, resumen;
        private bool vinculando;
        private bool ocupado;
        private static readonly CultureInfo Peru = CultureInfo.GetCultureInfo("es-PE");

        private bool EsCuenta => modulo == "Cuentas";
        private bool EsCategoria => modulo == "Categorías";
        private bool EsMovimiento => modulo == "Movimientos";
        private bool EsTransferencia => modulo == "Transferencias";
        private bool EsOperacion => EsMovimiento || EsTransferencia;

        public FrmFinanzas() { }

        internal FrmFinanzas(ConexionSQLite db, AutenticacionService acceso, string modulo)
        {
            this.modulo = modulo;
            this.acceso = acceso;
            cuentas = new CuentaService(new CuentaRepository(db), acceso);
            categorias = new CategoriaService(new CategoriaRepository(db), acceso);
            metodos = new MetodoPagoService(new MetodoPagoRepository(db), acceso);
            movimientos = new MovimientoService(new MovimientoRepository(db), acceso);
            transferencias = new TransferenciaService(new TransferenciaRepository(db), acceso);
            Text = modulo;
            Icon = Properties.Resources.iconofinal;
            StartPosition = FormStartPosition.CenterParent;
            Font = new Font("Segoe UI", 10);
            ClientSize = new Size(1100, 680);
            MinimumSize = new Size(900, 590);
            ForeColor = Color.FromArgb(248, 250, 252);
            BackColor = Color.FromArgb(15, 23, 42);
            Padding = new Padding(16);
            tabla.Name = "historial";
            tabla.Dock = DockStyle.Fill;
            tabla.BackgroundColor = BackColor;
            tabla.DefaultCellStyle.BackColor = Color.FromArgb(30, 41, 59);
            tabla.DefaultCellStyle.ForeColor = ForeColor;
            tabla.DefaultCellStyle.SelectionBackColor = Color.FromArgb(37, 99, 235);
            tabla.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 41, 59);
            tabla.ColumnHeadersDefaultCellStyle.ForeColor = ForeColor;
            tabla.EnableHeadersVisualStyles = false;
            tabla.RowHeadersVisible = false;
            tabla.ReadOnly = true;
            tabla.MultiSelect = false;
            tabla.AllowUserToAddRows = false;
            tabla.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            tabla.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
            tabla.AllowUserToDeleteRows = false;
            tabla.RowPrePaint += (s,e) =>
            {
                if (EsOperacion && tabla.Columns.Contains("Anulada") && tabla.Rows[e.RowIndex].Cells["Anulada"].Value is bool anulada && anulada)
                    e.InheritedRowStyle.ForeColor = Color.FromArgb(249, 115, 22);
            };
            mensaje.Dock = DockStyle.Bottom;
            mensaje.Height = 46;
            mensaje.TextAlign = ContentAlignment.MiddleLeft;
            editor.Dock = DockStyle.Left;
            editor.FlowDirection = FlowDirection.TopDown;
            editor.WrapContents = false;
            editor.Width = 310;
            editor.AutoScroll = true;
            editor.BackColor = Color.FromArgb(30, 41, 59);
            editor.Padding = new Padding(10);
            filtros.Dock = DockStyle.Top;
            filtros.AutoSize = true;
            var cuerpo = new Panel { Dock = DockStyle.Fill, Padding = new Padding(12,0,0,0) };
            cuerpo.Controls.Add(tabla);
            cuerpo.Controls.Add(filtros);
            Controls.Add(cuerpo);
            Controls.Add(editor);
            Controls.Add(mensaje);
            editor.Controls.Add(new Label { Text = modulo, AutoSize = true, Font = new Font("Segoe UI", 16, FontStyle.Bold), ForeColor = Color.FromArgb(249,115,22) });
            ConfigurarCampos();
            tabla.SelectionChanged += (s,e) => { if (!vinculando) Disponibilidad(); };
            mensaje.Name = "mensaje";
            monto.Name = "importe";
            nombre.Name = "nombre";
            detalle.Name = "descripcion";
            motivo.Name = "motivo";
            estado.Name = "estado";
            Shown += (s,e) => Ejecutar(Recargar);
        }

        private static ComboBox Lista() => new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };

        private void Campo(string texto, Control control)
        {
            editor.Controls.Add(new Label { Text = texto, AutoSize = true, Margin = new Padding(3,7,3,0) });
            control.Width = 260;
            control.AccessibleName = texto;
            editor.Controls.Add(control);
        }

        private void Accion(FlowLayoutPanel panel, string texto, Action accion, Button boton = null)
        {
            boton = boton ?? new Button();
            boton.Text = texto;
            boton.AutoSize = true;
            boton.FlatStyle = FlatStyle.Flat;
            boton.FlatAppearance.BorderSize = 0;
            boton.BackColor = texto=="Eliminar" ? Color.FromArgb(175,42,52) :
                texto=="Editar" ? Color.FromArgb(13,102,102) : texto=="Cancelar" ? Color.FromArgb(65,78,98) :
                Color.FromArgb(37,99,235);
            boton.ForeColor = Color.White;
            boton.Name = texto;
            boton.Click += (s,e) =>
            {
                boton.Enabled = false;
                try { Ejecutar(accion); }
                finally { boton.Enabled = true; Disponibilidad(); }
            };
            panel.Controls.Add(boton);
        }

        private void ConfigurarCampos()
        {
            if (!EsOperacion) Campo("Nombre *", nombre);
            if (EsCuenta || EsCategoria || EsMovimiento)
            {
                tipo.Items.AddRange(EsCuenta ? new[] { "EFECTIVO", "BANCARIA", "BILLETERA" } : new[] { "INGRESO", "GASTO" });
                tipo.SelectedIndex = 0;
                Campo("Tipo", tipo);
            }
            if (EsOperacion) Campo(EsMovimiento ? "Cuenta y saldo" : "Origen y saldo", origen);
            if (EsTransferencia) Campo("Destino y saldo", destino);
            if (EsMovimiento)
            {
                Campo("Categoría", categoria);
                Campo("Método de pago", metodo);
                tipo.SelectedIndexChanged += (s,e) => Ejecutar(CargarCategorias);
            }
            if (EsCuenta || EsOperacion)
            {
                Campo(EsCuenta ? "Saldo inicial (S/) *" : "Importe (S/) *", monto);
                fecha.Format = DateTimePickerFormat.Short;
                Campo(EsCuenta ? "Apertura" : "Fecha", fecha);
            }
            Campo(EsMovimiento ? "Descripción *" : "Descripción", detalle);
            if (EsOperacion) Campo("Motivo al editar, anular o eliminar *", motivo);
            Accion(editor, "Registrar", Guardar, guardar);
            Accion(editor, "Nuevo", Limpiar);
            Accion(editor, "Cancelar", Limpiar);
            Accion(filtros, "Editar", Editar, editar);
            if (EsOperacion)
            {
                Accion(filtros, "Anular", () => Retirar(false), anular);
                Accion(filtros, "Eliminar", () => Retirar(true), eliminar);
            }
            else
            {
                Accion(filtros, "Desactivar", () => Cambiar(false), baja);
                Accion(filtros, "Reactivar", () => Cambiar(true), alta);
                Accion(filtros, "Eliminar", () => Cambiar(null), eliminar);
            }
            Accion(filtros, "Ver detalles", () => Ver(false), detalles);
            Accion(filtros, "Ver historial", () => Ver(true), historial);
            estado.Items.AddRange(EsOperacion ? new[] { "Todos", "Vigentes", "Anuladas" } : new[] { "Todos", "Activos", "Inactivos" });
            estado.SelectedIndex = 0;
            filtros.Controls.Add(estado);
            filtros.Controls.Add(new Label { Text = "Buscar", AutoSize = true });
            filtros.Controls.Add(buscar);
            if (EsCategoria || EsMovimiento)
            {
                filtroTipo.Items.AddRange(new[] { "Todos los tipos", "INGRESO", "GASTO" });
                filtroTipo.SelectedIndex = 0;
                filtros.Controls.Add(filtroTipo);
            }
            if (EsOperacion)
            {
                filtros.Controls.Add(filtroCuenta);
                if (EsMovimiento) filtros.Controls.Add(filtroCategoria);
                foreach (var control in new[] { desde, hasta })
                {
                    control.Format = DateTimePickerFormat.Short;
                    control.ShowCheckBox = true;
                    control.Checked = false;
                    control.Width = 145;
                    filtros.Controls.Add(new Label { Text = control == desde ? "Desde" : "Hasta", AutoSize = true });
                    filtros.Controls.Add(control);
                }
            }
            Accion(filtros, "Actualizar listado", () => { Limpiar(); Recargar(); });
            Accion(filtros, "Limpiar filtros", () =>
            {
                estado.SelectedIndex = 0;
                buscar.Clear();
                desde.Checked = hasta.Checked = false;
                foreach (var c in new[] { filtroCuenta, filtroTipo, filtroCategoria })
                    if (c.Items.Count > 0) c.SelectedIndex = 0;
                Limpiar();
                Recargar();
            });
        }

        private void Ejecutar(Action accion)
        {
            if (ocupado) return;
            ocupado = true;
            mensaje.Text = "";
            mensaje.ForeColor = Color.FromArgb(239,68,68);
            try { accion(); }
            catch (KeyNotFoundException) { mensaje.Text = "El registro ya no existe. Actualiza el listado."; }
            catch (ArgumentException ex) { mensaje.Text = ex.Source == "System.Windows.Forms" ? "Selección o fecha no válida." : ex.Message.Split('\n')[0]; }
            catch (OverflowException) { mensaje.Text = "El importe o saldo supera el límite permitido."; }
            catch (InvalidOperationException ex) { mensaje.Text = ex.Source == "GastosPersonales.DATA" || ex.Source == "GastosPersonales.CORE" ? ex.Message.Replace("Conflicto de versión.", "El registro cambió. Actualiza el listado.") : "No se pudo realizar la operación."; }
            catch (System.Data.SQLite.SQLiteException ex) { mensaje.Text = ex.ResultCode == System.Data.SQLite.SQLiteErrorCode.Constraint ? "Verifica los datos y que el nombre sea único." : "No se pudo acceder a los datos. Actualiza antes de reintentar."; }
            catch (Exception) { mensaje.Text = "No se pudo completar la acción. Consulta de nuevo los datos."; }
            finally { ocupado = false; }
        }

        private static long Id(ComboBox control)
        {
            if (control.SelectedItem == null) throw new ArgumentException("Selecciona una referencia activa.");
            return ((Opcion)control.SelectedItem).Id;
        }

        private sealed class Opcion
        {
            public long Id;
            public string Texto;
            public override string ToString() => Texto;
        }

        private static void Opciones(ComboBox control, Opcion[] opciones, string todos = null)
        {
            long anterior = (control.SelectedItem as Opcion)?.Id ?? 0;
            control.Items.Clear();
            if (todos != null) control.Items.Add(new Opcion { Texto = todos });
            control.Items.AddRange(opciones);
            if (control.Items.Count > 0)
            {
                var elegida = control.Items.Cast<Opcion>().FirstOrDefault(x => x.Id == anterior);
                control.SelectedIndex = elegida != null ? control.Items.IndexOf(elegida)
                    : anterior == 0 || todos != null ? 0 : -1;
            }
        }

        private void CargarCategorias()
        {
            Opciones(categoria, categorias.Listar().Where(x => x.Estado && x.Tipo == tipo.Text)
                .Select(x => new Opcion { Id = x.IdCategoria, Texto = x.Nombre }).ToArray());
        }

        private static string Soles(decimal valor) => "S/ " + valor.ToString("N2", Peru);

        private bool Coincide(long id, string texto, bool activo)
        {
            string clave = buscar.Text.Trim();
            return (estado.SelectedIndex == 0 || activo == (estado.SelectedIndex == 1))
                && (id.ToString() == clave || (texto ?? "").IndexOf(clave, StringComparison.CurrentCultureIgnoreCase) >= 0);
        }

        private void Recargar()
        {
            vinculando = true;
            try
            {
                tabla.DataSource = null;
                CargarFilas();
                foreach (string columna in new[] { "Revision", "Version", "ConHistorial", "Disponible", "SinSaldo" })
                    if (tabla.Columns.Contains(columna)) tabla.Columns[columna].Visible = false;
            }
            finally { vinculando = false; Disponibilidad(); }
        }

        private void CargarFilas()
        {
            if (EsCategoria)
            {
                tabla.DataSource = categorias.Listar().Where(x => Coincide(x.IdCategoria, x.Nombre, x.Estado)
                    && (filtroTipo.SelectedIndex == 0 || x.Tipo == filtroTipo.Text))
                    .Select(x => new { Id = x.IdCategoria, x.Nombre, x.Tipo, x.Descripcion, x.Estado, x.Revision, x.ConHistorial }).ToList();
                return;
            }
            if (!EsCuenta && !EsOperacion)
            {
                tabla.DataSource = metodos.Listar().Where(x => Coincide(x.IdMetodo, x.Nombre, x.Estado))
                    .Select(x => new { Id = x.IdMetodo, x.Nombre, x.Descripcion, x.Estado, x.Revision, x.ConHistorial }).ToList();
                return;
            }

            var lista = cuentas.Listar();
            var saldos = lista.ToDictionary(x => x.IdCuenta, x => cuentas.Saldo(x.IdCuenta));
            if (EsCuenta)
            {
                tabla.DataSource = lista.Where(x => Coincide(x.IdCuenta, x.Nombre, x.Estado))
                    .Select(x => new { Id = x.IdCuenta, x.Nombre, x.Tipo, Saldo = Soles(saldos[x.IdCuenta]),
                        Inicial = Soles(x.SaldoInicial), Apertura = x.FechaApertura, x.Descripcion, x.Estado,
                        x.Revision, x.ConHistorial, SinSaldo = saldos[x.IdCuenta] == 0 }).ToList();
                return;
            }
            var activas = lista.Where(x => x.Estado).Select(x => new Opcion { Id = x.IdCuenta,
                Texto = x.Nombre + " · " + Soles(saldos[x.IdCuenta]) }).ToArray();
            Opciones(origen, activas);
            var nombres = lista.ToDictionary(x => x.IdCuenta, x => x.Nombre);
            Opciones(filtroCuenta, lista.Select(x => new Opcion { Id = x.IdCuenta, Texto = x.Nombre }).ToArray(), "Todas las cuentas");
            DateTime inicio = desde.Checked ? desde.Value.Date : DateTime.MinValue;
            DateTime fin = hasta.Checked ? hasta.Value.Date : DateTime.MaxValue;
            if (inicio > fin) throw new ArgumentException("El intervalo de fechas no es válido.");
            long cuenta = Id(filtroCuenta);
            if (EsTransferencia)
            {
                Opciones(destino, activas);
                tabla.DataSource = transferencias.Listar().Where(x => Coincide(x.IdTransferencia, x.Descripcion, !x.Anulada)
                    && x.Fecha >= inicio && x.Fecha <= fin && (cuenta == 0 || cuenta == x.IdCuentaOrigen || cuenta == x.IdCuentaDestino))
                    .Select(x => new { Id = x.IdTransferencia, x.Fecha, Origen = nombres[x.IdCuentaOrigen],
                        Destino = nombres[x.IdCuentaDestino], Importe = Soles(x.Monto), x.Descripcion, x.Anulada, x.Version,
                        Disponible = activas.Any(a => a.Id == x.IdCuentaOrigen) && activas.Any(a => a.Id == x.IdCuentaDestino) }).ToList();
                return;
            }
            var cats = categorias.Listar().ToDictionary(x => x.IdCategoria);
            var medios = metodos.Listar().ToDictionary(x => x.IdMetodo);
            Opciones(filtroCategoria, cats.Values.Select(x => new Opcion { Id = x.IdCategoria, Texto = x.Nombre + " · " + x.Tipo }).ToArray(), "Todas las categorías");
            Opciones(metodo, medios.Values.Where(x => x.Estado).Select(x => new Opcion { Id = x.IdMetodo, Texto = x.Nombre }).ToArray());
            CargarCategorias();
            long cat = Id(filtroCategoria);
            tabla.DataSource = movimientos.Listar().Where(x => Coincide(x.IdMovimiento, x.Descripcion, !x.Anulada)
                && x.Fecha >= inicio && x.Fecha <= fin && (cuenta == 0 || cuenta == x.IdCuenta) && (cat == 0 || cat == x.IdCategoria)
                && (filtroTipo.SelectedIndex == 0 || x.Tipo == filtroTipo.Text))
                .Select(x => new { Id = x.IdMovimiento, x.Fecha, Cuenta = nombres[x.IdCuenta], x.Tipo, Importe = Soles(x.Monto),
                    Categoria = cats[x.IdCategoria].Nombre, Metodo = x.MetodoHistorico ?? medios[x.IdMetodo].Nombre, x.Descripcion,
                    x.Anulada, x.Version, x.Vinculado, Disponible = !x.Vinculado && activas.Any(a => a.Id == x.IdCuenta) }).ToList();
        }

        private object Celda(string columna) => tabla.CurrentRow.Cells[columna].Value;
        private long Seleccion => (long)Celda("Id");

        private void Disponibilidad()
        {
            bool fila = tabla.CurrentRow != null && tabla.CurrentRow.DataBoundItem != null && !vinculando;
            historial.Enabled = detalles.Enabled = fila;
            bool libre = fila && editando == 0;
            if (EsOperacion)
            {
                editar.Enabled = anular.Enabled = libre && !(bool)Celda("Anulada") && (bool)Celda("Disponible");
                eliminar.Enabled = libre && (bool)Celda("Disponible");
                if (libre && !editar.Enabled && mensaje.Text.Length == 0)
                    mensaje.Text = (bool)Celda("Anulada") ? "Operación anulada. Puedes consultar su historial."
                        : EsMovimiento && (bool)Celda("Vinculado") ? "Gestiona este pago desde Suscripciones." : "Reactiva las cuentas para corregir.";
            }
            else
            {
                bool sinSaldo = !EsCuenta || (libre && (bool)Celda("SinSaldo"));
                editar.Enabled = libre && (bool)Celda("Estado");
                baja.Enabled = editar.Enabled && sinSaldo;
                alta.Enabled = libre && !(bool)Celda("Estado");
                eliminar.Enabled = libre && sinSaldo && !(bool)Celda("ConHistorial");
                if (libre && !eliminar.Enabled && mensaje.Text.Length == 0)
                    mensaje.Text = !sinSaldo ? "Para eliminar, primero deja el saldo a cero." :
                        "Tiene operaciones o historial protegido. Revisa los vínculos o desactiva el registro.";
            }
        }

        private string ResumenFila() => string.Join("\r\n", tabla.Columns.Cast<DataGridViewColumn>()
            .Where(c => c.Visible).Select(c => c.HeaderText + "  " + (Celda(c.Name) is bool b ? (b ? "Sí" : "No") : Celda(c.Name))));

        private void Ver(bool cambios)
        {
            string texto = ResumenFila();
            if (cambios)
            {
                long id = Seleccion;
                var lineas = EsCuenta ? cuentas.Historial(id) : EsCategoria ? categorias.Historial(id)
                    : EsMovimiento ? movimientos.Historial(id) : EsTransferencia ? transferencias.Historial(id) : metodos.Historial(id);
                if (EsCuenta)
                {
                    lineas.AddRange(movimientos.Listar().Where(x => x.IdCuenta == id)
                        .Select(x => $"#{x.IdMovimiento} {x.Fecha:d} {x.Tipo} {Soles(x.Monto)} {(x.Anulada ? "Anulada" : "Vigente")}"));
                    lineas.AddRange(transferencias.Listar().Where(x => x.IdCuentaOrigen == id || x.IdCuentaDestino == id)
                        .Select(x => $"#{x.IdTransferencia} {x.Fecha:d} {x.IdCuentaOrigen} → {x.IdCuentaDestino} {Soles(x.Monto)} {(x.Anulada ? "Anulada" : "Vigente")}"));
                }
                texto += "\r\n\r\n" + (lineas.Count == 0 ? "Sin cambios registrados." : string.Join("\r\n\r\n", lineas));
            }
            using (var visor = new Form { Text = cambios ? "Historial" : "Detalles", Size = new Size(720, 440),
                StartPosition = FormStartPosition.CenterParent, Font = Font })
            {
                visor.Controls.Add(new TextBox { Multiline = true, Dock = DockStyle.Fill, ReadOnly = true,
                    BackColor = BackColor, ForeColor = ForeColor, ScrollBars = ScrollBars.Vertical, Text = texto });
                visor.ShowDialog(this);
            }
        }

        private static void Elegir(ComboBox control, long id)
        {
            control.SelectedIndex = -1;
            foreach (Opcion item in control.Items)
                if (item.Id == id) { control.SelectedItem = item; break; }
        }

        private void Editar()
        {
            long id = Seleccion;
            try
            {
                resumen = ResumenFila();
                detalle.Text = Convert.ToString(Celda("Descripcion"));
                if (EsOperacion)
                {
                    version = (long)Celda("Version");
                    if (EsMovimiento)
                    {
                        var m = movimientos.Buscar(id);
                        if (m.Version != version) throw new InvalidOperationException("Actualiza el listado.");
                        tipo.SelectedItem = m.Tipo;
                        CargarCategorias();
                        Elegir(origen, m.IdCuenta);
                        Elegir(categoria, m.IdCategoria);
                        Elegir(metodo, m.IdMetodo);
                        monto.Text = m.Monto.ToString("F2", Peru);
                        fecha.Value = m.Fecha;
                    }
                    else
                    {
                        var t = transferencias.Buscar(id);
                        if (t.Version != version) throw new InvalidOperationException("Actualiza el listado.");
                        Elegir(origen, t.IdCuentaOrigen);
                        Elegir(destino, t.IdCuentaDestino);
                        monto.Text = t.Monto.ToString("F2", Peru);
                        fecha.Value = t.Fecha;
                    }
                }
                else
                {
                    revision = (string)Celda("Revision");
                    nombre.Text = (string)Celda("Nombre");
                    if (EsCuenta || EsCategoria) tipo.SelectedItem = Celda("Tipo");
                    tipo.Enabled = !EsCategoria;
                    if (EsCuenta)
                    {
                        var c = cuentas.Buscar(id);
                        if (c.Revision != revision) throw new InvalidOperationException("Actualiza el listado.");
                        fecha.Value = c.FechaApertura;
                        monto.Text = c.SaldoInicial.ToString("F2", Peru);
                        fecha.Enabled = monto.Enabled = !c.ConHistorial;
                    }
                }
                editando = id;
                guardar.Text = "Guardar cambios #" + id;
                tabla.Enabled = false;
                motivo.Clear();
            }
            catch { Limpiar(); throw; }
        }

        private void Limpiar()
        {
            editando = 0;
            nombre.Clear();
            monto.Clear();
            detalle.Clear();
            motivo.Clear();
            tipo.Enabled = fecha.Enabled = monto.Enabled = tabla.Enabled = true;
            fecha.Value = DateTime.Today;
            guardar.Text = "Registrar";
        }

        private bool Acepta(string texto) => MessageBox.Show(this, texto, Text,
            MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes;

        private void Cambiar(bool? activar)
        {
            long id = Seleccion;
            string rev = (string)Celda("Revision");
            string accion = activar == null ? "Eliminar permanentemente" : activar.Value ? "Reactivar" : "Desactivar";
            if (!Acepta(ResumenFila() + "\r\n¿" + accion + " este registro?")) return;
            if (EsCuenta)
            {
                if (activar == null) cuentas.Eliminar(id, rev);
                else if (activar.Value) cuentas.Reactivar(id, rev);
                else cuentas.Desactivar(id, rev);
            }
            else if (EsCategoria)
            {
                if (activar == null) categorias.Eliminar(id, rev);
                else if (activar.Value) categorias.Reactivar(id, rev);
                else categorias.Desactivar(id, rev);
            }
            else if (activar == null) metodos.Eliminar(id, rev);
            else if (activar.Value) metodos.Reactivar(id, rev);
            else metodos.Desactivar(id, rev);
            Confirmar();
        }

        private void Retirar(bool borrar)
        {
            long id = Seleccion;
            long v = (long)Celda("Version");
            string razon = GastosPersonales.CORE.Validators.MovimientoValidator.ValidarCambio(id, v, motivo.Text);
            string efecto = EsTransferencia ? "Se devolverá el importe del destino al origen."
                : (string)Celda("Tipo") == "GASTO" ? "Se restituirá el gasto." : "Se descontará el ingreso.";
            if ((bool)Celda("Anulada")) efecto = "Ya está anulada. El saldo no cambiará.";
            Action aplicar = () =>
            {
                if (EsMovimiento)
                {
                    if (borrar) movimientos.Eliminar(id, v, razon);
                    else movimientos.Anular(id, v, razon);
                }
                else if (borrar) transferencias.Eliminar(id, v, razon);
                else transferencias.Anular(id, v, razon);
            };
            Comprobar(aplicar);
            string pregunta = borrar ? "¿Eliminar definitivamente y conservar su auditoría?" : "¿Anular y conservar en el listado?";
            if (!Acepta(ResumenFila() + "\r\n" + efecto + "\r\nMotivo  " + razon + "\r\n" + pregunta)) return;
            aplicar();
            Confirmar();
        }

        private void Guardar()
        {
            decimal valor = 0;
            if (EsCuenta || EsOperacion)
            {
                valor = GastosPersonales.CORE.Helpers.ConversorMonetario.LeerSoles(monto.Text);
            }
            int titular = acceso.SesionActual?.IdUsuario ?? throw new InvalidOperationException("Sesión cerrada.");
            if (EsOperacion)
            {
                string razon = editando == 0 ? "" : GastosPersonales.CORE.Validators.MovimientoValidator.ValidarCambio(editando, version, motivo.Text);
                string efecto = EsMovimiento ? tipo.Text + " en " + origen.Text + " · " + categoria.Text + " · " + metodo.Text
                    : "Transferir de " + origen.Text + " a " + destino.Text;
                string aviso = (editando == 0 ? "" : "Se revertirá el efecto anterior de " + resumen + "\r\nMotivo: " + razon + "\r\n")
                    + efecto + "\r\nImporte " + Soles(valor) + " · " + fecha.Value.ToShortDateString() + " · " + detalle.Text + "\r\n¿Confirmar?";
                if (EsMovimiento)
                {
                    var m = new Movimiento(titular, Id(origen), Id(categoria), Id(metodo), tipo.Text, valor, fecha.Value, detalle.Text);
                    GastosPersonales.CORE.Validators.MovimientoValidator.Validar(m);
                    Action aplicar = () =>
                    {
                        if (editando == 0) movimientos.Registrar(m);
                        else movimientos.Rectificar(editando, version, m, razon);
                    };
                    Comprobar(aplicar);
                    if (!Acepta(aviso)) return;
                    aplicar();
                }
                else
                {
                    var t = new Transferencia(Id(origen), Id(destino), valor, fecha.Value, detalle.Text);
                    GastosPersonales.CORE.Validators.TransferenciaValidator.Validar(t);
                    Action aplicar = () =>
                    {
                        if (editando == 0) transferencias.Registrar(t);
                        else transferencias.Rectificar(editando, version, t, razon);
                    };
                    Comprobar(aplicar);
                    if (!Acepta(aviso)) return;
                    aplicar();
                }
            }
            else
            {
                if (EsCuenta)
                    GastosPersonales.CORE.Validators.CuentaValidator.Validar(new Cuenta(titular, nombre.Text, tipo.Text, valor, fecha.Value, detalle.Text));
                if ((editando != 0 || EsCuenta) && !Acepta((editando == 0 ? "" : resumen + "\r\n")
                    + "¿Guardar " + nombre.Text + " " + tipo.Text + " " + detalle.Text +
                    (EsCuenta ? " con apertura " + fecha.Value.ToShortDateString() + " y saldo inicial " + Soles(valor) : "") + "?")) return;
                if (EsCuenta)
                {
                    if (editando == 0) cuentas.Registrar(new Cuenta(titular, nombre.Text, tipo.Text, valor, fecha.Value, detalle.Text));
                    else cuentas.Actualizar(editando, nombre.Text, detalle.Text, tipo.Text, revision, valor, fecha.Value);
                }
                else if (EsCategoria)
                {
                    if (editando == 0) categorias.Registrar(new Categoria(nombre.Text, tipo.Text, detalle.Text));
                    else categorias.Actualizar(editando, nombre.Text, detalle.Text, revision);
                }
                else if (editando == 0) metodos.Registrar(new MetodoPago(nombre.Text, detalle.Text));
                else metodos.Actualizar(editando, nombre.Text, detalle.Text, revision);
            }
            Confirmar();
        }

        internal event Action CambioConfirmado;

        private void Confirmar()
        {
            CambioConfirmado?.Invoke();
            Limpiar();
            try { Recargar(); }
            catch (Exception)
            {
                mensaje.Text = "Guardado. Actualiza la consulta antes de continuar.";
                return;
            }
            mensaje.ForeColor = Color.FromArgb(34,197,94);
            mensaje.Text = "Operación guardada.";
        }
    }
}

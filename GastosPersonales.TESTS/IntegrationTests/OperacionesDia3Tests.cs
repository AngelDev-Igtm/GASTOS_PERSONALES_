using System;
using System.Linq;
using System.Threading.Tasks;
using GastosPersonales.CORE.Helpers;
using GastosPersonales.CORE.Interfaces;
using GastosPersonales.CORE.Models;
using GastosPersonales.CORE.Services;
using GastosPersonales.DATA.Repositories;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace GastosPersonales.TESTS
{
    [TestClass]
    public partial class OperacionesDia3Tests
    {
        private sealed class VerificadorSintetico : IPasswordHasher
        {
            public void CrearHash(string clave, out string hash, out string salt, out int iteraciones)
                => throw new NotSupportedException();
            public bool Verificar(string clave, string hash, string salt, int iteraciones) => clave == "prueba local";
        }

        private EntornoSQLite entorno;
        private CuentaService cuentas;
        private CategoriaService categorias;
        private MetodoPagoService metodos;
        private MovimientoService movimientos;
        private TransferenciaService transferencias;
        private AutenticacionService acceso;
        private long origen, destino, gasto, ingreso, metodo;
        private readonly DateTime hoy = DateTime.Today;

        [TestInitialize]
        public void Preparar()
        {
            entorno = new EntornoSQLite();
            entorno.Inicializar();
            var db = entorno.Fabrica;
            var usuarios = new UsuarioRepository(db);
            usuarios.Registrar(new Usuario("Prueba", "sintetico", "sal", 600000));
            acceso = new AutenticacionService(usuarios, new VerificadorSintetico());
            Assert.IsTrue(acceso.IniciarSesion("Prueba", "prueba local"));
            cuentas = new CuentaService(new CuentaRepository(db), acceso);
            categorias = new CategoriaService(new CategoriaRepository(db), acceso);
            metodos = new MetodoPagoService(new MetodoPagoRepository(db), acceso);
            movimientos = new MovimientoService(new MovimientoRepository(db), acceso);
            transferencias = new TransferenciaService(new TransferenciaRepository(db), acceso);
            origen = cuentas.Registrar(new Cuenta(1, "Origen", "EFECTIVO", 100m, hoy.AddDays(-2), null));
            destino = cuentas.Registrar(new Cuenta(1, "Destino", "BANCARIA", 0, hoy.AddDays(-2), null));
            ingreso = categorias.Registrar(new Categoria("Entrada sintética", "INGRESO", null));
            gasto = categorias.Registrar(new Categoria("Salida sintética", "GASTO", null));
            metodo = metodos.Registrar(new MetodoPago("Medio sintético", null));
        }

        [TestCleanup]
        public void Cerrar() => entorno?.Dispose();

        private Movimiento Gasto(decimal importe, int dias = 0) =>
            new Movimiento(1, origen, gasto, metodo, "GASTO", importe, hoy.AddDays(dias), "Ensayo");

        [TestMethod]
        public void EdicionConservaSaldoYRechazaDuplicados()
        {
            cuentas.Actualizar(origen, " Origen ", "Actualizada", "BILLETERA");
            Assert.AreEqual("BILLETERA", cuentas.Listar().Single(x => x.IdCuenta == origen).Tipo);
            Assert.AreEqual(100m, cuentas.Saldo(origen));
            Assert.ThrowsExactly<InvalidOperationException>(() => cuentas.Actualizar(origen, "destino", null, "EFECTIVO"));
            Assert.ThrowsExactly<InvalidOperationException>(() => cuentas.Registrar(new Cuenta(1, "origen", "EFECTIVO", 0, hoy, null)));
            categorias.Actualizar(gasto, "Nueva salida", null);
            metodos.Actualizar(metodo, "Nuevo medio", null);
            Assert.ThrowsExactly<InvalidOperationException>(() => categorias.Registrar(new Categoria("Nueva salida", "GASTO", null)));
            Assert.ThrowsExactly<InvalidOperationException>(() => metodos.Registrar(new MetodoPago("Nuevo medio", null)));
        }

        [TestMethod]
        public void IngresoGastoTransferenciaYConservacion()
        {
            movimientos.Registrar(new Movimiento(1, origen, ingreso, metodo, "INGRESO", 12.34m, hoy, "Entrada"));
            movimientos.Registrar(Gasto(2.33m));
            transferencias.Registrar(new Transferencia(origen, destino, 10m, hoy, null));
            Assert.AreEqual(100.01m, cuentas.Saldo(origen));
            Assert.AreEqual(10m, cuentas.Saldo(destino));
            Assert.AreEqual(110.01m, cuentas.Saldo(origen) + cuentas.Saldo(destino));
            Assert.HasCount(2, movimientos.Listar());
            Assert.AreEqual(10m, transferencias.Listar().Single().Monto);
            using (var db = entorno.Fabrica.Abrir())
                Assert.AreEqual("0", EntornoSQLite.Valor(db, "SELECT count(*) FROM pragma_foreign_key_check"));
        }

        [TestMethod]
        public void FechaDeHoyConHoraDelSelector()
        {
            movimientos.Registrar(new Movimiento(1, origen, gasto, metodo, "GASTO", 1, hoy.AddHours(15), "Selector"));
            Assert.AreEqual(hoy, movimientos.Listar().Single().Fecha);
        }

        [TestMethod]
        public void BajaConcurrenteConGastoConservaUnResultadoCoherente()
        {
            var baja = Task.Run(() =>
            {
                try { cuentas.Desactivar(origen); return true; }
                catch (InvalidOperationException error) when (error.Message.Contains("saldo cero")) { return false; }
            });
            var escritura = Task.Run(() => movimientos.Registrar(Gasto(100)));
            Task.WaitAll(baja, escritura);
            Assert.AreEqual(!baja.Result, cuentas.Buscar(origen).Estado);
            Assert.HasCount(1, movimientos.Listar());
            Assert.AreEqual(0m, cuentas.Saldo(origen));
            if (!baja.Result) cuentas.Desactivar(origen);
            Assert.IsFalse(cuentas.Buscar(origen).Estado);
            Assert.ThrowsExactly<InvalidOperationException>(() => movimientos.Registrar(Gasto(1)));
        }

        [TestMethod]
        public void SinSaldoNoHayEscritura()
        {
            Assert.ThrowsExactly<InvalidOperationException>(() => movimientos.Registrar(Gasto(101)));
            Assert.ThrowsExactly<InvalidOperationException>(() => transferencias.Registrar(new Transferencia(origen, destino, 101, hoy, null)));
            Assert.ThrowsExactly<ArgumentException>(() => transferencias.Registrar(new Transferencia(origen, origen, 1, hoy, null)));
            Assert.AreEqual(100m, cuentas.Saldo(origen));
            Assert.IsEmpty(movimientos.Listar());
            Assert.IsEmpty(transferencias.Listar());
        }

        [TestMethod]
        [DataRow("cuenta")]
        [DataRow("categoria")]
        [DataRow("metodo")]
        public void DesactivarPreservaHistorial(string recurso)
        {
            movimientos.Registrar(Gasto(recurso == "cuenta" ? 100 : 1));
            if (recurso == "cuenta") cuentas.Desactivar(origen);
            if (recurso == "categoria") categorias.Desactivar(gasto);
            if (recurso == "metodo") metodos.Desactivar(metodo);
            Assert.ThrowsExactly<InvalidOperationException>(() => movimientos.Registrar(Gasto(1)));
            Assert.HasCount(1, movimientos.Listar());
            Assert.AreEqual(recurso == "cuenta" ? 0m : 99m, cuentas.Saldo(origen));
            Assert.AreEqual(recurso == "cuenta" ? 100m : 1m, movimientos.Listar().Single().Monto);
        }

        [TestMethod]
        public void RechazaFechasYTitularIncompatibles()
        {
            Assert.ThrowsExactly<ArgumentException>(() => movimientos.Registrar(Gasto(1, 1)));
            Assert.ThrowsExactly<InvalidOperationException>(() => movimientos.Registrar(Gasto(1, -3)));
            movimientos.Registrar(Gasto(1));
            Assert.ThrowsExactly<InvalidOperationException>(() => movimientos.Registrar(Gasto(1, -1)));
            Assert.ThrowsExactly<InvalidOperationException>(() => movimientos.Registrar(new Movimiento(2, origen, gasto, metodo, "GASTO", 1, hoy, "Otro")));
            acceso.CerrarSesion();
            Assert.ThrowsExactly<InvalidOperationException>(() => cuentas.Listar());
        }

        [TestMethod]
        public void DosGastosConcurrentesSoloPermitenUno()
        {
            Func<bool> gastar = () =>
            {
                try { movimientos.Registrar(Gasto(70)); return true; }
                catch (InvalidOperationException error) when (error.Message.Contains("Saldo insuficiente")) { return false; }
            };
            var primero = Task.Run(gastar);
            var segundo = Task.Run(gastar);
            Task.WaitAll(primero, segundo);
            Assert.AreNotEqual(primero.Result, segundo.Result);
            Assert.AreEqual(30m, cuentas.Saldo(origen));
        }

        [TestMethod]
        public void ReversionTrasPerderPrecisionEnVista()
        {
            decimal maximo = ConversorMonetario.ASoles(long.MaxValue);
            long emisor = cuentas.Registrar(new Cuenta(1, "Emisor", "BANCARIA", maximo, hoy, null));
            long receptor = cuentas.Registrar(new Cuenta(1, "Receptor", "BANCARIA", 0, hoy, null));
            transferencias.Registrar(new Transferencia(emisor, destino, maximo, hoy, null));
            transferencias.Registrar(new Transferencia(destino, receptor, maximo, hoy, null));
            // La suma intermedia de la vista excedería Int64 tras insertar el céntimo.
            Assert.ThrowsExactly<InvalidOperationException>(() =>
                movimientos.Registrar(new Movimiento(1, destino, ingreso, metodo, "INGRESO", 0.01m, hoy, "Precisión")));
            Assert.IsEmpty(movimientos.Listar());
            Assert.AreEqual(0m, cuentas.Saldo(destino));
            Assert.AreEqual(maximo, cuentas.Saldo(receptor));
        }

        [TestMethod]
        public void DesbordamientoDestinoPreservaOrigen()
        {
            long lleno = cuentas.Registrar(new Cuenta(1, "Límite", "BANCARIA", ConversorMonetario.ASoles(long.MaxValue), hoy, null));
            Assert.ThrowsExactly<OverflowException>(() => transferencias.Registrar(new Transferencia(origen, lleno, 0.01m, hoy, null)));
            Assert.AreEqual(100m, cuentas.Saldo(origen));
            Assert.IsEmpty(transferencias.Listar());
        }
    }
}

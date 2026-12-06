using System.Data.SQLite;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace GastosPersonales.TESTS
{
    [TestClass]
    public class FinanzasTests
    {
        private BaseSintetica db;

        [TestInitialize]
        public void Preparar()
        {
            db = new BaseSintetica();
            db.Script("schema");
            db.CrearUsuario();
            db.Ejecutar("INSERT INTO Categoria(nombre,tipo) VALUES(@p0,@p1),(@p2,@p3)", "Compra", "GASTO", "Abono", "INGRESO");
            db.Ejecutar("INSERT INTO MetodoPago(nombre) VALUES(@p0)", "Simulado");
            db.Ejecutar("INSERT INTO Cuenta(id_usuario,nombre,tipo,fecha_apertura,saldo_inicial_centimos) VALUES(@p0,@p1,@p2,@p3,@p4),(@p0,@p5,@p2,@p3,@p6)",
                1, "A", "EFECTIVO", "2026-01-01", 10000, "B", 0);
        }

        [TestCleanup]
        public void Limpiar()
        {
            db?.Dispose();
        }

        private void Movimiento(int importe, string fecha, string tipo, int? cuenta)
        {
            db.Ejecutar("INSERT INTO Movimiento(id_usuario,id_categoria,id_metodo,tipo,monto_centimos,fecha,descripcion,id_cuenta) VALUES(@p0,@p1,@p2,@p3,@p4,@p5,@p6,@p7)",
                1, 1, 1, tipo, importe, fecha, "Ejemplo", cuenta);
        }

        private static void Restriccion(System.Action accion)
        {
            var error = Assert.ThrowsExactly<SQLiteException>(accion);
            Assert.AreEqual(SQLiteErrorCode.Constraint, error.ResultCode);
        }

        [TestMethod]
        [DataRow(-1, "2026-01-02", "GASTO", 1)]
        [DataRow(0, "2026-01-02", "GASTO", 1)]
        [DataRow(1, "2026-02-30", "GASTO", 1)]
        [DataRow(1, "2026-01-02", "INGRESO", 1)]
        [DataRow(1, "2026-01-02", "GASTO", 0)]
        public void RechazaMovimientoInvalido(int importe, string fecha, string tipo, int cuenta)
        {
            Restriccion(() => Movimiento(importe, fecha, tipo, cuenta == 0 ? (int?)null : cuenta));
            Assert.AreEqual(0L, db.Entero("SELECT count(*) FROM Movimiento"));
        }

        [TestMethod]
        public void PresupuestoRequiereCategoriaDeGasto()
        {
            Restriccion(() => db.Ejecutar("INSERT INTO Presupuesto(id_usuario,id_categoria,periodo,limite_centimos) VALUES(@p0,@p1,@p2,@p3)",
                1, 2, "2026-01", 100));
        }

        [TestMethod]
        public void TransferenciaRedistribuyeSaldoSinAlterarFlujo()
        {
            Movimiento(200, "2026-01-02", "GASTO", 1);
            const string transferencia = "INSERT INTO Transferencia(id_cuenta_origen,id_cuenta_destino,monto_centimos,fecha) VALUES(@p0,@p1,@p2,@p3)";
            Restriccion(() => db.Ejecutar(transferencia, 1, 1, 300, "2026-01-02"));
            db.Ejecutar(transferencia, 1, 2, 300, "2026-01-02");
            Assert.AreEqual(9500L, db.Entero("SELECT saldo_centimos FROM VW_SaldoCuenta WHERE id_cuenta=1"));
            Assert.AreEqual(300L, db.Entero("SELECT saldo_centimos FROM VW_SaldoCuenta WHERE id_cuenta=2"));
            Assert.AreEqual(1L, db.Entero("SELECT count(*) FROM VW_FlujoIngresosGastos"));
            Assert.AreEqual(200L, db.Entero("SELECT monto_centimos FROM VW_FlujoIngresosGastos WHERE tipo='GASTO'"));
        }

        [TestMethod]
        public void SuscripcionImpideReutilizarMovimientoORepetirPeriodo()
        {
            db.Ejecutar("INSERT INTO Suscripcion(id_usuario,id_categoria,nombre,frecuencia) VALUES(@p0,@p1,@p2,@p3)",
                1, 1, "Servicio ficticio", "MENSUAL");
            Movimiento(150, "2026-01-02", "GASTO", 1);
            Movimiento(150, "2026-01-03", "GASTO", 1);
            const string pago = "INSERT INTO PagoSuscripcion(id_suscripcion,id_movimiento,periodo) VALUES(@p0,@p1,@p2)";
            db.Ejecutar(pago, 1, 1, "2026-01");
            Restriccion(() => db.Ejecutar(pago, 1, 2, "2026-01"));
            Restriccion(() => db.Ejecutar(pago, 1, 1, "2026-02"));
            Assert.AreEqual(150L, db.Entero("SELECT monto_pagado_centimos FROM VW_PagosSuscripcion"));
        }

        [TestMethod]
        public void PrestamoSeparaCapitalInteresYCostos()
        {
            db.Ejecutar("INSERT INTO Prestamo(id_usuario,id_cuenta,entidad,capital_centimos,interes_total_centimos,otros_costos_centimos,fecha_desembolso) VALUES(@p0,@p1,@p2,@p3,@p4,@p5,@p6)",
                1, 1, "Entidad ficticia", 1000, 100, 20, "2026-01-02");
            Assert.AreEqual(0L, db.Entero("SELECT count(*) FROM VW_FlujoIngresosGastos"));
            const string pago = "INSERT INTO PagoPrestamo(id_prestamo,id_cuenta,id_metodo,fecha_pago,capital_pagado_centimos,interes_pagado_centimos,otros_costos_centimos) VALUES(@p0,@p1,@p2,@p3,@p4,@p5,@p6)";
            db.Ejecutar(pago, 1, 1, 1, "2026-01-03", 400, 30, 10);
            Restriccion(() => db.Ejecutar(pago, 1, 1, 1, "2026-01-04", 601, 0, 0));
            Restriccion(() => db.Ejecutar(pago, 1, 1, 1, "2026-01-04", 0, 71, 0));
            Restriccion(() => db.Ejecutar(pago, 1, 1, 1, "2026-01-04", 0, 0, 11));
            Assert.AreEqual(680L, db.Entero("SELECT total_pendiente_centimos FROM VW_DeudaPendiente"));
            Assert.AreEqual(10560L, db.Entero("SELECT saldo_centimos FROM VW_SaldoCuenta WHERE id_cuenta=1"));
            Assert.AreEqual(1L, db.Entero("SELECT count(*) FROM VW_FlujoIngresosGastos"));
            Assert.AreEqual(40L, db.Entero("SELECT monto_centimos FROM VW_FlujoIngresosGastos WHERE tipo='GASTO'"));
        }
    }
}

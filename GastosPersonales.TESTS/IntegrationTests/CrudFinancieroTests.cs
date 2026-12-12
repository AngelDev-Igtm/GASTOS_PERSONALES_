using System;
using System.Data.SQLite;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using GastosPersonales.CORE.Helpers;
using GastosPersonales.CORE.Models;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace GastosPersonales.TESTS
{
    public partial class OperacionesDia3Tests
    {
        private Movimiento Ingreso(decimal monto, int dias = 0) =>
            new Movimiento(1, origen, ingreso, metodo, "INGRESO", monto, hoy.AddDays(dias), "Ingreso");

        private Transferencia Envio(decimal monto) => new Transferencia(origen, destino, monto, hoy, "Envío");

        private void Ejecutar(string sql, params object[] valores)
        {
            using (var db = entorno.Fabrica.Abrir()) EntornoSQLite.Ejecutar(db, sql, valores);
        }

        private string Valor(string sql)
        {
            using (var db = entorno.Fabrica.Abrir()) return EntornoSQLite.Valor(db, sql);
        }

        private void Apertura(long id, decimal saldo)
        {
            var c = cuentas.Buscar(id);
            cuentas.Actualizar(id, c.Nombre, null, c.Tipo, c.Revision, saldo, hoy.AddDays(-3));
        }

        [TestMethod]
        public void AperturaEditableSoloAntesDelHistorial()
        {
            var original = cuentas.Buscar(origen);
            Apertura(origen, 500);
            Assert.AreEqual(hoy.AddDays(-3), cuentas.Buscar(origen).FechaApertura);
            Assert.ThrowsExactly<InvalidOperationException>(() => cuentas.Actualizar(origen, "Otro", null, "BANCARIA", original.Revision));
            movimientos.Registrar(Gasto(300));
            Assert.ThrowsExactly<InvalidOperationException>(() => Apertura(origen, 1000));
            Assert.AreEqual(200m, cuentas.Saldo(origen));
        }

        [TestMethod]
        public void SaldoImpideBajaYEliminacion()
        {
            var rev = cuentas.Buscar(origen).Revision;
            Assert.ThrowsExactly<InvalidOperationException>(() => cuentas.Desactivar(origen, rev));
            Assert.ThrowsExactly<InvalidOperationException>(() => cuentas.Eliminar(origen, rev));
            Assert.AreEqual(100m, cuentas.Saldo(origen));
            Assert.IsTrue(cuentas.Buscar(origen).Estado);
        }

        [TestMethod]
        public void ReactivacionConservaIdYEliminacionSinReferencias()
        {
            cuentas.Desactivar(destino);
            categorias.Desactivar(gasto);
            metodos.Desactivar(metodo);
            Assert.IsFalse(cuentas.Buscar(destino).Estado);
            Assert.IsFalse(categorias.Buscar(gasto).Estado);
            Assert.IsFalse(metodos.Buscar(metodo).Estado);
            cuentas.Reactivar(destino, cuentas.Buscar(destino).Revision);
            categorias.Reactivar(gasto, categorias.Buscar(gasto).Revision);
            metodos.Reactivar(metodo, metodos.Buscar(metodo).Revision);
            Assert.IsTrue(cuentas.Buscar(destino).Estado);
            Assert.IsTrue(categorias.Buscar(gasto).Estado);
            Assert.IsTrue(metodos.Buscar(metodo).Estado);
            Assert.HasCount(2, cuentas.Historial(destino));
            cuentas.Eliminar(destino, cuentas.Buscar(destino).Revision);
            categorias.Eliminar(gasto, categorias.Buscar(gasto).Revision);
            metodos.Eliminar(metodo, metodos.Buscar(metodo).Revision);
            Assert.ThrowsExactly<InvalidOperationException>(() => cuentas.Buscar(destino));
            Assert.ThrowsExactly<InvalidOperationException>(() => categorias.Buscar(gasto));
            Assert.ThrowsExactly<InvalidOperationException>(() => metodos.Buscar(metodo));
        }

        [TestMethod]
        public void DependenciasExternasImpidenEliminar()
        {
            Ejecutar(@"INSERT INTO Presupuesto(id_usuario,id_categoria,periodo,limite_centimos) VALUES(1,@p0,'2020-01',100);
                INSERT INTO Prestamo(id_usuario,id_cuenta,entidad,capital_centimos,fecha_desembolso)
                VALUES(1,@p1,'Prueba',100,@p3);
                INSERT INTO PagoPrestamo(id_prestamo,id_cuenta,id_metodo,fecha_pago,capital_pagado_centimos)
                VALUES(1,@p1,@p2,@p3,100)", gasto, destino, metodo, hoy.ToString("yyyy-MM-dd"));
            Assert.AreEqual(0m, cuentas.Saldo(destino));
            Assert.ThrowsExactly<InvalidOperationException>(() => cuentas.Eliminar(destino, cuentas.Buscar(destino).Revision));
            Assert.ThrowsExactly<InvalidOperationException>(() => categorias.Eliminar(gasto, categorias.Buscar(gasto).Revision));
            Assert.ThrowsExactly<InvalidOperationException>(() => metodos.Eliminar(metodo, metodos.Buscar(metodo).Revision));
        }

        [TestMethod]
        public void GastoRectificadoYAnuladoSinDuplicarFlujo()
        {
            Apertura(origen, 500);
            long id = movimientos.Registrar(Gasto(300));
            Assert.AreEqual(200m, cuentas.Saldo(origen));
            movimientos.Rectificar(id, 0, Gasto(80), "Importe incorrecto");
            Assert.AreEqual(420m, cuentas.Saldo(origen));
            Assert.AreEqual("8000", Valor("SELECT sum(monto_centimos) FROM VW_FlujoIngresosGastos"));
            Assert.AreEqual(1L, movimientos.Buscar(id).Version);
            Assert.ThrowsExactly<InvalidOperationException>(() => movimientos.Rectificar(id, 0, Gasto(10), "Obsoleta"));
            movimientos.Anular(id, 1, "Duplicado");
            Assert.IsTrue(movimientos.Buscar(id).Anulada);
            Assert.AreEqual(500m, cuentas.Saldo(origen));
            Assert.AreEqual("0", Valor("SELECT count(*) FROM VW_FlujoIngresosGastos"));
            Assert.ThrowsExactly<InvalidOperationException>(() => movimientos.Anular(id, 2, "Otra vez"));
            Assert.HasCount(2, movimientos.Historial(id));
            Assert.AreEqual("1", Valor(@"SELECT count(*) FROM AuditoriaFinanciera WHERE id_usuario=1 AND version=1
                AND motivo='Importe incorrecto' AND fecha_utc IS NOT NULL
                AND json_extract(anterior,'$.monto_centimos')=30000 AND json_extract(posterior,'$.monto_centimos')=8000"));
            Assert.ThrowsExactly<SQLiteException>(() => Ejecutar("DELETE FROM AuditoriaFinanciera"));
            Assert.ThrowsExactly<SQLiteException>(() => Ejecutar("UPDATE AuditoriaFinanciera SET motivo='otro'"));
            Assert.ThrowsExactly<SQLiteException>(() => Ejecutar("DELETE FROM Movimiento"));
        }

        [TestMethod]
        public void CambioCompletoConservaReferenciasOriginales()
        {
            long id = movimientos.Registrar(new Movimiento(1, destino, ingreso, metodo, "INGRESO", 50, hoy, "Antes"));
            long otro = metodos.Registrar(new MetodoPago("Alternativo", null));
            movimientos.Rectificar(id, 0, new Movimiento(1, origen, gasto, otro, "GASTO", 10, hoy.AddDays(-1), "Después"), "Reclasificar");
            var m = movimientos.Buscar(id);
            Assert.AreEqual(otro, m.IdMetodo);
            Assert.AreEqual(origen, m.IdCuenta);
            Assert.AreEqual(gasto, m.IdCategoria);
            Assert.AreEqual("GASTO", m.Tipo);
            Assert.AreEqual(hoy.AddDays(-1), m.Fecha);
            Assert.AreEqual("Después", m.Descripcion);
            Assert.AreEqual(90m, cuentas.Saldo(origen));
            Assert.AreEqual(0m, cuentas.Saldo(destino));
            Assert.ThrowsExactly<InvalidOperationException>(() => cuentas.Eliminar(destino, cuentas.Buscar(destino).Revision));
            Assert.ThrowsExactly<InvalidOperationException>(() => categorias.Eliminar(ingreso, categorias.Buscar(ingreso).Revision));
            Assert.ThrowsExactly<InvalidOperationException>(() => metodos.Eliminar(metodo, metodos.Buscar(metodo).Revision));
            Assert.ThrowsExactly<InvalidOperationException>(() => Apertura(destino, 50));
        }

        [TestMethod]
        public void IngresoSinUsoSeAnula()
        {
            long id = movimientos.Registrar(Ingreso(20));
            Assert.ThrowsExactly<ArgumentException>(() => movimientos.Anular(id, 0, "  "));
            movimientos.Anular(id, 0, "Sin efecto");
            Assert.AreEqual(100m, cuentas.Saldo(origen));
            Assert.IsTrue(movimientos.Buscar(id).Anulada);
        }

        [TestMethod]
        [DataRow(false)]
        [DataRow(true)]
        public void IngresoConsumidoNoPuedeAnularseAunqueEntreDineroDespues(bool reponer)
        {
            long id = movimientos.Registrar(Ingreso(200, -1));
            movimientos.Registrar(Gasto(250, -1));
            Assert.AreEqual(50m, cuentas.Saldo(origen));
            if (reponer) movimientos.Registrar(Ingreso(300));
            Assert.ThrowsExactly<InvalidOperationException>(() => movimientos.Anular(id, 0, "Error"));
            Assert.ThrowsExactly<InvalidOperationException>(() => movimientos.Rectificar(id, 0, Ingreso(200), "Diferir"));
            Assert.AreEqual(reponer ? 350m : 50m, cuentas.Saldo(origen));
            Assert.IsEmpty(movimientos.Historial(id));
        }

        [TestMethod]
        public void PagoSuscripcionQuedaProtegido()
        {
            long id = movimientos.Registrar(Gasto(30));
            Ejecutar(@"INSERT INTO Suscripcion(id_usuario,id_categoria,nombre,precio_centimos,frecuencia)
                VALUES(1,@p0,'Plan',3000,'MENSUAL');
                INSERT INTO PagoSuscripcion(id_suscripcion,id_movimiento,periodo) VALUES(1,@p1,@p2)",
                gasto, id, hoy.ToString("yyyy-MM"));
            Assert.IsTrue(movimientos.Buscar(id).Vinculado);
            Assert.ThrowsExactly<InvalidOperationException>(() => movimientos.Rectificar(id, 0, Gasto(1), "Precio"));
            Assert.ThrowsExactly<InvalidOperationException>(() => movimientos.Anular(id, 0, "Error"));
            Assert.AreEqual("3000", Valor("SELECT monto_pagado_centimos FROM VW_PagosSuscripcion"));
            Assert.IsEmpty(movimientos.Historial(id));
        }

        [TestMethod]
        public void TransferenciaRectificadaYAnuladaConservaTotal()
        {
            Apertura(destino, 50);
            long id = transferencias.Registrar(Envio(40));
            Assert.AreEqual(60m, cuentas.Saldo(origen));
            Assert.AreEqual(90m, cuentas.Saldo(destino));
            transferencias.Rectificar(id, 0, Envio(15), "Importe");
            Assert.AreEqual(85m, cuentas.Saldo(origen));
            Assert.AreEqual(65m, cuentas.Saldo(destino));
            Assert.AreEqual(150m, cuentas.Saldo(origen) + cuentas.Saldo(destino));
            transferencias.Anular(id, 1, "Cancelar");
            Assert.IsTrue(transferencias.Buscar(id).Anulada);
            Assert.AreEqual(100m, cuentas.Saldo(origen));
            Assert.AreEqual(50m, cuentas.Saldo(destino));
            Assert.ThrowsExactly<InvalidOperationException>(() => transferencias.Anular(id, 2, "Repetida"));
            Assert.HasCount(2, transferencias.Historial(id));
            Assert.AreEqual("0", Valor("SELECT count(*) FROM VW_FlujoIngresosGastos"));
        }

        [TestMethod]
        public void CambiaAmbosExtremosYFechaDeTransferencia()
        {
            long id = transferencias.Registrar(Envio(40));
            long c = cuentas.Registrar(new Cuenta(1,"C","EFECTIVO",50,hoy.AddDays(-2),null));
            long d = cuentas.Registrar(new Cuenta(1,"D","EFECTIVO",0,hoy.AddDays(-2),null));
            Assert.ThrowsExactly<ArgumentException>(() => transferencias.Rectificar(id, 0, new Transferencia(c,c,5,hoy,null), "Misma"));
            transferencias.Rectificar(id, 0, new Transferencia(c,d,5,hoy.AddDays(-1),"Corregida"), "Cambio");
            Assert.AreEqual(hoy.AddDays(-1), transferencias.Buscar(id).Fecha);
            Assert.AreEqual("Corregida", transferencias.Buscar(id).Descripcion);
            Assert.AreEqual(100m, cuentas.Saldo(origen));
            Assert.AreEqual(0m, cuentas.Saldo(destino));
            Assert.AreEqual(45m, cuentas.Saldo(c));
            Assert.AreEqual(5m, cuentas.Saldo(d));
        }

        [TestMethod]
        public void ReversionDeFondosConsumidosSeRechaza()
        {
            long id = transferencias.Registrar(Envio(40));
            movimientos.Registrar(new Movimiento(1,destino,gasto,metodo,"GASTO",35,hoy,"Consumo"));
            Assert.ThrowsExactly<InvalidOperationException>(() => transferencias.Anular(id, 0, "Sin fondos"));
            Assert.ThrowsExactly<InvalidOperationException>(() => transferencias.Rectificar(id, 0, Envio(10), "Reducir"));
            Assert.AreEqual(5m, cuentas.Saldo(destino));
            Assert.AreEqual(60m, cuentas.Saldo(origen));
            Assert.IsEmpty(transferencias.Historial(id));
        }

        [TestMethod]
        public void FalloDeAuditoriaRevierteLaEscritura()
        {
            long id = movimientos.Registrar(Gasto(5));
            Ejecutar(@"CREATE TRIGGER prueba_fallo BEFORE INSERT ON AuditoriaFinanciera
                BEGIN SELECT RAISE(ABORT,'fallo de auditoría'); END;");
            var error = Assert.ThrowsExactly<SQLiteException>(() => movimientos.Rectificar(id, 0, Gasto(20), "Corrección"));
            StringAssert.Contains(error.Message, "fallo de auditoría");
            Assert.AreEqual(95m, cuentas.Saldo(origen));
            Assert.AreEqual(0L, movimientos.Buscar(id).Version);
            Assert.IsEmpty(movimientos.Historial(id));
        }

        [TestMethod]
        public void DesbordamientoDeRectificacionRevierteAuditoria()
        {
            long id = movimientos.Registrar(Ingreso(5));
            Assert.ThrowsExactly<OverflowException>(() => movimientos.Rectificar(id, 0, Ingreso(ConversorMonetario.ASoles(long.MaxValue)), "Límite"));
            Assert.AreEqual(105m, cuentas.Saldo(origen));
            Assert.IsEmpty(movimientos.Historial(id));
        }

        [TestMethod]
        public void MetodoConservaRotuloOriginalTrasRenombrar()
        {
            long id = movimientos.Registrar(Gasto(4));
            string original = metodos.Buscar(metodo).Nombre;
            metodos.Actualizar(metodo, "Renombrado", null, metodos.Buscar(metodo).Revision);
            movimientos.Rectificar(id, 0, Gasto(8), "Importe");
            Assert.AreEqual(original, movimientos.Buscar(id).MetodoHistorico);
            Assert.AreEqual("Renombrado", metodos.Buscar(metodo).Nombre);
            StringAssert.Contains(movimientos.Historial(id).Single(), original);
        }

        [TestMethod]
        public void IdEliminadoNoSeReutilizaConSelectorObsoleto()
        {
            metodos.Eliminar(metodo, metodos.Buscar(metodo).Revision);
            var nuevo = metodos.Registrar(new MetodoPago("Reemplazo", null));
            Assert.AreNotEqual(metodo, nuevo);
            Assert.ThrowsExactly<InvalidOperationException>(() => movimientos.Registrar(Gasto(5)));
            Assert.IsEmpty(movimientos.Listar());
        }

        [TestMethod]
        public void VerificacionV3YConsultasDeCatalogo()
        {
            movimientos.Registrar(Gasto(2));
            transferencias.Registrar(Envio(1));
            Ejecutar(System.IO.File.ReadAllText(System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "database","verify.sql")));
            Assert.AreEqual("15", Valor("SELECT count(*) FROM sqlite_schema WHERE type='table' AND name NOT GLOB 'sqlite_*'"));
            Assert.AreEqual("11", Valor("SELECT count(*) FROM sqlite_schema WHERE type='index' AND sql IS NOT NULL"));
            Assert.AreEqual("5", Valor("SELECT count(*) FROM sqlite_schema WHERE type='view'"));
            Assert.AreEqual("46", Valor("SELECT count(*) FROM sqlite_schema WHERE type='trigger'"));
            Assert.AreEqual("0", Valor("SELECT count(*) FROM pragma_foreign_key_check"));
        }

        private static bool Carrera(Action primera, Action segunda)
        {
            using (var inicio = new ManualResetEventSlim())
            {
                Func<Action, bool> intentar = accion =>
                {
                    inicio.Wait();
                    try { accion(); return true; }
                    catch (InvalidOperationException ex) when (ex.Message.Contains("saldo histórico negativo") || ex.Message.StartsWith("Saldo insuficiente") ||
                        ex.Message.Contains("referencias") || ex.Message.Contains("versión") ||
                        ex.Message.Contains("cambió") || ex.Message.Contains("método")) { return false; }
                };
                var a = Task.Run(() => intentar(primera));
                var b = Task.Run(() => intentar(segunda));
                inicio.Set();
                Task.WaitAll(a,b);
                Assert.AreNotEqual(a.Result, b.Result);
                return a.Result;
            }
        }

        [TestMethod]
        public void SoloUnaRectificacionDeUnaVersion()
        {
            long id = movimientos.Registrar(Gasto(30));
            bool primera = Carrera(() => movimientos.Rectificar(id,0,Gasto(4),"Uno"),
                () => movimientos.Rectificar(id,0,Gasto(6),"Dos"));
            Assert.HasCount(1, movimientos.Historial(id));
            Assert.AreEqual(primera ? 96m : 94m, cuentas.Saldo(origen));
            Assert.AreEqual(1L, movimientos.Buscar(id).Version);
        }

        [TestMethod]
        public void RectificacionConcurrenteConGasto()
        {
            long id = movimientos.Registrar(Ingreso(50));
            bool cambio = Carrera(() => movimientos.Rectificar(id,0,Ingreso(10),"Menor"),
                () => movimientos.Registrar(Gasto(140)));
            Assert.AreEqual(cambio ? 110m : 10m, cuentas.Saldo(origen));
            Assert.HasCount(cambio ? 1 : 0, movimientos.Historial(id));
            Assert.HasCount(cambio ? 1 : 2, movimientos.Listar());
        }

        [TestMethod]
        public void AnulacionConcurrenteConTransferencia()
        {
            long id = movimientos.Registrar(Ingreso(50));
            bool baja = Carrera(() => movimientos.Anular(id,0,"Duplicado"), () => transferencias.Registrar(Envio(120)));
            Assert.AreEqual(baja, movimientos.Buscar(id).Anulada);
            Assert.AreEqual(baja ? 100m : 30m, cuentas.Saldo(origen));
            Assert.AreEqual(baja ? 0m : 120m, cuentas.Saldo(destino));
        }

        [TestMethod]
        public void BorradoConcurrenteConDependencia()
        {
            string rev = metodos.Buscar(metodo).Revision;
            bool borrado = Carrera(() => metodos.Eliminar(metodo, rev), () => movimientos.Registrar(Gasto(5)));
            Assert.AreEqual(borrado ? 100m : 95m, cuentas.Saldo(origen));
            Assert.AreEqual(!borrado, metodos.Listar().Any(x => x.IdMetodo == metodo));
            Assert.AreEqual("0", Valor("SELECT count(*) FROM pragma_foreign_key_check"));
        }
    }
}

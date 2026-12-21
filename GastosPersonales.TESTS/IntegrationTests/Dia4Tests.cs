using System;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using GastosPersonales.CORE.Models;
using GastosPersonales.CORE.Services;
using GastosPersonales.DATA.Repositories;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace GastosPersonales.TESTS
{
    public partial class OperacionesDia3Tests
    {
        private PlanService Plan => new PlanService(new PlanRepository(entorno.Fabrica),acceso);
        private string MesActual => hoy.ToString("yyyy-MM",CultureInfo.InvariantCulture);
        private Presupuesto Tope() => new Presupuesto { IdCategoria=gasto,Periodo=MesActual,Limite=20 };
        private Suscripcion Servicio() => new Suscripcion { Nombre="Prueba",IdCategoria=gasto,Precio=15,
            Frecuencia="MENSUAL",Vencimiento=hoy };
        private Prestamo Credito(decimal capital=1000,decimal interes=100,decimal costos=0) =>
            new Prestamo { Entidad="Ensayo",Capital=capital,Interes=interes,Costos=costos,Cuotas=2,
                Fecha=hoy,IdCuenta=origen,Vencimiento=hoy.AddMonths(2) };
        private Pago Abono(long id,decimal capital=200,decimal interes=20,decimal costos=0) =>
            new Pago(Plan.BuscarPrestamo(id)) { IdCuenta=origen,IdMetodo=metodo,Importe=capital,Interes=interes,Costos=costos,Fecha=hoy };
        private Pago Cobro(long id,decimal precio=15) => new Pago(Plan.BuscarSuscripcion(id)) { IdCuenta=origen,
            IdMetodo=metodo,Importe=precio,Fecha=hoy,Periodo=MesActual };
        private static void Bloqueada(Action intento) => Assert.ThrowsExactly<InvalidOperationException>(intento);

        [TestMethod]
        public void Dia4SinActividadYProteccionDeSesion()
        {
            var f=Plan.Leer();
            Assert.IsEmpty(f.Partidas);
            Assert.AreEqual(100m,f.Posicion);
            Assert.AreEqual(0m,f.Deuda);
            acceso.CerrarSesion();
            Bloqueada(()=>Plan.Leer());
            Bloqueada(()=>Plan.Guardar(Tope()));
        }

        [TestMethod]
        public void Dia4PresupuestoConsumoVigenteSinBloquearExceso()
        {
            long id=Plan.Guardar(Tope());
            Bloqueada(()=>Plan.Guardar(Tope()));
            var b=Tope();
            b.IdCategoria=ingreso;
            Bloqueada(()=>Plan.Guardar(b));
            transferencias.Registrar(Envio(3));
            long m=movimientos.Registrar(Gasto(23));
            b=Plan.BuscarPresupuesto(id);
            Assert.AreEqual(-3m,b.Disponible);
            Assert.AreEqual("Excedido",b.Estado);
            movimientos.Rectificar(m,0,Gasto(16),"Corregir");
            Assert.AreEqual("Advertencia",Plan.BuscarPresupuesto(id).Estado);
            movimientos.Anular(m,1,"Anular");
            Assert.AreEqual(0m,Plan.BuscarPresupuesto(id).Consumido);
            b.Motivo="Nuevo límite";
            b.Limite=10;
            b.Periodo=hoy.AddMonths(1).ToString("yyyy-MM",CultureInfo.InvariantCulture);
            Plan.Guardar(b);
            Bloqueada(()=>Plan.Guardar(b));
            b=Plan.BuscarPresupuesto(id);
            Assert.AreEqual(10m,b.Disponible);
            Assert.Contains("Nuevo límite",Plan.Historial(b));
            b.Motivo="Retirar";
            Plan.Retirar(b);
            Assert.IsEmpty(Plan.Leer().Presupuestos);
            Assert.Contains("Retirar",Plan.Historial(b));
            Assert.AreEqual("1",Valor("SELECT count(*) FROM Movimiento"));
            Assert.AreNotEqual(id,Plan.Guardar(Tope()));
        }

        [TestMethod]
        public void Dia4SuscripcionEstadosPrecioEHistorial()
        {
            var s=Plan.BuscarSuscripcion(Plan.Guardar(Servicio()));
            s.Motivo="Pausa";
            Plan.CambiarEstado(s,"PAUSADA");
            Bloqueada(()=>Plan.Guardar(Cobro(s.Id)));
            s=Plan.BuscarSuscripcion(s.Id);
            s.Motivo="Reanudar";
            Plan.CambiarEstado(s,"ACTIVA");
            Plan.Guardar(Cobro(s.Id));
            s=Plan.BuscarSuscripcion(s.Id);
            s.Precio=30;
            s.Nombre="Nuevo";
            s.Frecuencia="ANUAL";
            s.Motivo="Nuevo precio";
            Plan.Guardar(s);
            Assert.AreEqual(15m,Plan.Leer().Pagos.Single().Total);
            s=Plan.BuscarSuscripcion(s.Id);
            s.Motivo="Baja";
            Bloqueada(()=>Plan.Retirar(s));
            Plan.CambiarEstado(s,"CANCELADA");
            var pago=Cobro(s.Id);
            pago.Periodo=s.Vencimiento.Value.ToString("yyyy-MM",CultureInfo.InvariantCulture);
            Bloqueada(()=>Plan.Guardar(pago));
            var nueva=Plan.BuscarSuscripcion(Plan.Guardar(Servicio()));
            nueva.Motivo="Sin uso";
            Plan.Retirar(nueva);
            Assert.HasCount(1,Plan.Leer().Suscripciones);
        }

        [TestMethod]
        public void Dia4PagoVinculadoUnicoRectificarAnularYReponer()
        {
            Plan.Guardar(Tope());
            long id=Plan.Guardar(Servicio());
            Plan.Guardar(Cobro(id));
            Bloqueada(()=>Plan.Guardar(Cobro(id)));
            Assert.AreEqual(hoy.AddMonths(1),Plan.BuscarSuscripcion(id).Vencimiento);
            Assert.ThrowsExactly<System.Data.SQLite.SQLiteException>(()=>Ejecutar("DELETE FROM PagoSuscripcion"));
            long m=long.Parse(Valor("SELECT id_movimiento FROM PagoSuscripcion"));
            Bloqueada(()=>movimientos.Anular(m,0,"No permitido"));
            var p=Plan.Leer().Pagos.Single();
            p.Importe=18;
            p.Motivo="Importe real";
            Plan.Guardar(p);
            Assert.AreEqual(18m,Plan.Leer().Presupuestos.Single().Consumido);
            Assert.AreEqual(82m,cuentas.Saldo(origen));
            Assert.Contains("Importe real",Plan.Historial(p));
            Bloqueada(()=>Plan.Retirar(p));
            p=Plan.Leer().Pagos.Single();
            p.Motivo="Revertir";
            Plan.Retirar(p);
            Assert.AreEqual(hoy,Plan.BuscarSuscripcion(id).Vencimiento);
            Assert.AreEqual(100m,cuentas.Saldo(origen));
            Assert.AreEqual("0",Valor("SELECT count(*) FROM PagoSuscripcion"));
            Plan.Guardar(Cobro(id));
            Assert.HasCount(2,Plan.Leer().Pagos);
            Assert.AreEqual(15m,Plan.Leer().Total(new FiltroInforme(),"GASTO"));
        }

        [TestMethod]
        public void Dia4CobroRevierteInclusoSiFallaElUltimoPaso()
        {
            long id=Plan.Guardar(Servicio());
            Bloqueada(()=>Plan.Guardar(Cobro(id,101)));
            Ejecutar("CREATE TRIGGER Fallo BEFORE UPDATE ON Suscripcion BEGIN SELECT RAISE(ABORT,'Prueba'); END;");
            Bloqueada(()=>Plan.Guardar(Cobro(id)));
            Assert.AreEqual("0",Valor("SELECT count(*) FROM RegistroServicio"));
            Assert.AreEqual("0",Valor("SELECT count(*) FROM PagoSuscripcion"));
            Assert.IsEmpty(Plan.Leer().Partidas);
            Assert.AreEqual(hoy,Plan.BuscarSuscripcion(id).Vencimiento);
        }

        [TestMethod]
        public void Dia4EjemploObligatorioYRectificacion()
        {
            long id=Plan.Guardar(Credito());
            var f=Plan.Leer();
            Assert.AreEqual(1100m,f.Disponible);
            Assert.AreEqual(1100m,f.Deuda);
            Plan.Guardar(Abono(id));
            f=Plan.Leer();
            Assert.AreEqual(880m,f.Disponible);
            Assert.AreEqual(800m,f.Prestamos.Single().CapitalPendiente);
            Assert.AreEqual(80m,f.Prestamos.Single().InteresPendiente);
            Assert.AreEqual(880m,f.Deuda);
            Assert.AreEqual(0m,f.Total(new FiltroInforme(),"INGRESO"));
            Assert.AreEqual(20m,f.Total(new FiltroInforme(),"GASTO"));
            Assert.AreEqual("2000",Valor("SELECT sum(monto_centimos) FROM VW_FlujoIngresosGastos"));
            Assert.AreEqual("0",Valor("SELECT count(*) FROM Movimiento"));
            var p=f.Pagos.Single();
            p.Importe=100;
            p.Interes=10;
            p.Motivo="Revisar pago";
            Plan.Guardar(p);
            Assert.AreEqual(990m,Plan.Leer().Deuda);
            Assert.AreEqual(990m,cuentas.Saldo(origen));
            Assert.Contains("Revisar pago",Plan.Historial(p));
            p=Plan.Leer().Pagos.Single();
            p.Motivo="Anular pago";
            Plan.Retirar(p);
            Assert.AreEqual(1100m,Plan.Leer().Deuda);
            Assert.AreEqual(1100m,cuentas.Saldo(origen));
            Assert.AreEqual(0m,Plan.Leer().Total(new FiltroInforme(),"GASTO"));
            var prestamo=Plan.BuscarPrestamo(id);
            prestamo.Motivo="Anular desembolso";
            Plan.Retirar(prestamo);
            Assert.AreEqual(100m,Plan.Leer().Posicion);
            Assert.AreEqual(0m,Plan.Leer().Deuda);
        }

        [TestMethod]
        public void Dia4LiquidacionComponentesYProteccionDelHistorial()
        {
            var b=Plan.BuscarPrestamo(Plan.Guardar(Credito(30,5,7)));
            b.Capital=40;
            b.Motivo="Revisar";
            Plan.Guardar(b);
            Bloqueada(()=>Plan.Guardar(Abono(b.Id,41,0)));
            Bloqueada(()=>Plan.Guardar(Abono(b.Id,0,6)));
            Bloqueada(()=>Plan.Guardar(Abono(b.Id,0,0,8)));
            Plan.Guardar(Abono(b.Id,40,5,7));
            b=Plan.BuscarPrestamo(b.Id);
            Assert.AreEqual("Liquidado",b.Estado);
            Assert.AreEqual(12m,Plan.Leer().Total(new FiltroInforme(),"GASTO"));
            b.Motivo="No permitido";
            b.Capital=50;
            Bloqueada(()=>Plan.Guardar(b));
            Bloqueada(()=>Plan.Retirar(b));
            Assert.AreEqual(88m,cuentas.Saldo(origen));
        }

        [TestMethod]
        public void Dia4OrdenYSaldoHistoricoImpedirAnulacion()
        {
            var b=Plan.BuscarPrestamo(Plan.Guardar(Credito()));
            movimientos.Registrar(Gasto(1090));
            Bloqueada(()=>Plan.Guardar(Abono(b.Id)));
            movimientos.Registrar(Ingreso(1200));
            b.Motivo="Saldo histórico";
            Bloqueada(()=>Plan.Retirar(b));
            Assert.AreEqual(1210m,cuentas.Saldo(origen));
            Assert.AreEqual("3",Valor("SELECT count(*) FROM OrdenFinanciero"));
            Assert.AreEqual(0L,Plan.BuscarPrestamo(b.Id).Version);
        }

        [TestMethod]
        [DataRow(true)]
        [DataRow(false)]
        public void Dia4DosEscritoresUnSoloPago(bool servicio)
        {
            long id=servicio?Plan.Guardar(Servicio()):Plan.Guardar(Credito());
            CompetirPorElMismoPago(servicio?Cobro(id):Abono(id,1000,0));
            Assert.HasCount(1,Plan.Leer().Pagos);
            Assert.AreEqual(servicio?85m:100m,cuentas.Saldo(origen));
        }

        private void CompetirPorElMismoPago(Pago original)
        {
            // La barrera exige ambos escritores antes de que cualquiera llegue a Guardar.
            var hilos=new int[2];
            var delPool=new bool[2];
            var llegada=new long[2];
            var espera=new long[2];
            var rechazo=new string[2];
            string esperado=original.Servicio
                ? "El registro cambió de versión. Actualiza la suscripción antes de continuar."
                : "Los pagos han cambiado. Actualiza la deuda antes de continuar.";
            long previa=original.Servicio ? original.VersionContrato : original.RevisionPagos;
            using (var inicio=new Barrier(2))
            {
                var reloj=System.Diagnostics.Stopwatch.StartNew();
                Task<bool> Lanzar(int i,Pago solicitud) => Task.Factory.StartNew(()=>
                {
                    hilos[i]=Thread.CurrentThread.ManagedThreadId;
                    delPool[i]=Thread.CurrentThread.IsThreadPoolThread;
                    llegada[i]=reloj.ElapsedMilliseconds;
                    bool sincronizado=inicio.SignalAndWait(TimeSpan.FromSeconds(20));
                    espera[i]=reloj.ElapsedMilliseconds-llegada[i];
                    if (!sincronizado)
                        throw new TimeoutException("Los dos escritores no llegaron a la barrera en 20 segundos.");
                    try
                    {
                        Plan.Guardar(solicitud);
                        return true;
                    }
                    catch (InvalidOperationException error) when (error.InnerException==null &&
                        string.Equals(error.Message,esperado,StringComparison.Ordinal))
                    {
                        rechazo[i]=error.Message;
                        return false;
                    }
                },CancellationToken.None,TaskCreationOptions.LongRunning,TaskScheduler.Default);

                var copia=(Pago)original.Copia();
                var primero=Lanzar(0,original);
                var segundo=Lanzar(1,copia);
                try { Task.WaitAll(primero,segundo); }
                finally
                {
                    for (int i=0;i<2;i++)
                        TestContext.WriteLine("Hilo {0}. Pool {1}. Llegada {2} ms. Espera {3} ms.",
                            hilos[i],delPool[i],llegada[i],espera[i]);
                }
                Assert.AreNotEqual(hilos[0],hilos[1]);
                Assert.IsFalse(delPool[0] || delPool[1]);
                Assert.AreNotEqual(primero.Result,segundo.Result);
                long actual=original.Servicio ? Plan.BuscarSuscripcion(original.Contrato).Version
                    : Plan.BuscarPrestamo(original.Contrato).RevisionPagos;
                string mensaje=rechazo[primero.Result ? 1 : 0];
                TestContext.WriteLine("Revisión {0} a {1}. Rechazo: {2}",previa,actual,mensaje);
                Assert.AreEqual(esperado,mensaje);
                Assert.AreEqual(previa+1,actual);
            }
        }

        [TestMethod]
        public void Dia4ServicioHistoricoNoPuedeAnticiparFondosNiSaltarPeriodos()
        {
            long id=Plan.Guardar(Servicio());
            movimientos.Registrar(Ingreso(50));
            var p=Cobro(id,120);
            p.Fecha=hoy.AddDays(-1);
            Bloqueada(()=>Plan.Guardar(p));
            Plan.Guardar(Cobro(id));
            var primero=Plan.Leer().Pagos.Single();
            primero.Motivo="Anterior";
            var otro=Cobro(id);
            otro.Periodo=hoy.AddMonths(1).ToString("yyyy-MM",CultureInfo.InvariantCulture);
            Plan.Guardar(otro);
            Bloqueada(()=>Plan.Retirar(primero));
            Assert.AreEqual(120m,Plan.Leer().Saldo);
            Assert.AreEqual(hoy.AddMonths(2),Plan.BuscarSuscripcion(id).Vencimiento);
        }

        [TestMethod]
        public void Dia4PagoDePrestamoVersionFechaYMetodo()
        {
            long id=Plan.Guardar(Credito());
            var pago=Abono(id);
            pago.Fecha=hoy.AddDays(-1);
            Bloqueada(()=>Plan.Guardar(pago));
            pago.Fecha=hoy;
            Plan.Guardar(pago);
            pago=Plan.Leer().Pagos.Single();
            pago.Motivo="Ajuste";
            pago.Interes=21;
            Plan.Guardar(pago);
            Bloqueada(()=>Plan.Retirar(pago));
            Assert.AreEqual(879m,Plan.Leer().Deuda);
            metodos.Desactivar(metodo);
            Bloqueada(()=>Plan.Guardar(Abono(id)));
            Assert.HasCount(1,Plan.Leer().Pagos);
        }

        [TestMethod]
        public void Dia4ReportesFiltrosYFondosInactivos()
        {
            movimientos.Registrar(Ingreso(10,-1));
            movimientos.Registrar(Gasto(5));
            transferencias.Registrar(Envio(20));
            Bloqueada(()=>cuentas.Desactivar(destino));
            // Simular una cuenta heredada que ya estaba inactiva al comenzar el historial.
            Ejecutar(@"INSERT INTO Cuenta(id_usuario,nombre,tipo,saldo_inicial_centimos,fecha_apertura,estado)
                VALUES(1,'Anterior','EFECTIVO',2000,'2020-01-01',0)");
            var f=Plan.Leer();
            Assert.AreEqual(105m,f.Disponible);
            Assert.AreEqual(20m,f.Inactivo);
            Assert.AreEqual(125m,f.Posicion);
            var filtro=new FiltroInforme { Desde=hoy,Hasta=hoy };
            Assert.AreEqual(0m,f.Total(filtro,"INGRESO"));
            Assert.AreEqual(5m,f.Total(filtro,"GASTO"));
            filtro.Cuenta=destino;
            Assert.AreEqual(20m,f.Total(filtro,"TRANSFERENCIA"));
            Assert.AreEqual(0m,f.Total(filtro,"GASTO"));
            filtro.Cuenta=origen;
            filtro.Categoria=gasto;
            Assert.AreEqual(5m,f.Consultar(filtro).Single().Importe);
        }

        [TestMethod]
        public void CalidadDia4AbonosParcialesExigenReleerLaDeuda()
        {
            long id=Plan.Guardar(Credito());
            var uno=Abono(id,100,5);
            var dos=Abono(id,100,5);
            Plan.Guardar(uno);
            Bloqueada(()=>Plan.Guardar(dos));
            Assert.AreEqual(995m,Plan.Leer().Deuda);
            Assert.AreEqual(995m,cuentas.Saldo(origen));
            Plan.Guardar(Abono(id,100,5));
            Assert.AreEqual(890m,Plan.Leer().Deuda);
            Assert.HasCount(2,Plan.Leer().Pagos);
        }

        [TestMethod]
        public void CalidadDia4NoCobraDesdeUnaSuscripcionDesactualizada()
        {
            var s=Plan.BuscarSuscripcion(Plan.Guardar(Servicio()));
            var pendiente=Cobro(s.Id);
            s.Precio=30;
            s.Motivo="Cambio durante la edición";
            Plan.Guardar(s);
            Bloqueada(()=>Plan.Guardar(pendiente));
            Assert.AreEqual(100m,Plan.Leer().Saldo);
            Assert.IsEmpty(Plan.Leer().Pagos);
        }

        [TestMethod]
        public void CalidadDia4VencimientoHeredadoLoIndicaElTitular()
        {
            long m=movimientos.Registrar(Gasto(2));
            Ejecutar(@"INSERT INTO Suscripcion(id_usuario,id_categoria,nombre,frecuencia)
                VALUES(1,@p0,'Heredada','MENSUAL');
                INSERT INTO PagoSuscripcion(id_suscripcion,id_movimiento,periodo)
                VALUES(1,@p1,'2020-01')",gasto,m);
            var s=Plan.BuscarSuscripcion(1);
            Assert.IsNull(s.Vencimiento);
            s.Motivo="Fecha confirmada por el titular";
            s.Vencimiento=new DateTime(2020,1,20);
            Bloqueada(()=>Plan.Guardar(s));
            s.Vencimiento=hoy;
            Plan.Guardar(s);
            Assert.AreEqual(hoy,Plan.BuscarSuscripcion(1).Vencimiento);
            Assert.AreEqual("1",Valor("SELECT count(*) FROM RegistroServicio WHERE vencimiento IS NULL AND siguiente IS NULL"));
            Plan.Guardar(Cobro(1));
            Assert.AreEqual(83m,cuentas.Saldo(origen));
            var antiguo=Plan.Leer().Pagos.Single(x=>x.Periodo=="2020-01");
            antiguo.Motivo="No hay prueba del calendario original";
            Bloqueada(()=>Plan.Retirar(antiguo));
        }

        [TestMethod]
        public void CalidadDia4NoReabreSiElDetalleDeDeudaDesborda()
        {
            Ejecutar(@"INSERT INTO Prestamo(id_usuario,id_cuenta,entidad,capital_centimos,interes_total_centimos,fecha_desembolso)
                VALUES(1,@p0,'Temporal',1,9223372036854775807,@p1)",origen,hoy.ToString("yyyy-MM-dd",CultureInfo.InvariantCulture));
            Assert.AreEqual("real",Valor("SELECT typeof(total_pendiente_centimos) FROM VW_DeudaPendiente"));
            Assert.ThrowsExactly<System.IO.InvalidDataException>(()=>entorno.Inicializar());
            Assert.ThrowsExactly<System.IO.InvalidDataException>(()=>Plan.Leer());
        }

        [TestMethod]
        public void CalidadDia4RectificacionTardiaRevierteMovimientoVinculoYAuditoria()
        {
            long id=Plan.Guardar(Servicio());
            Plan.Guardar(Cobro(id));
            var p=Plan.Leer().Pagos.Single();
            p.Importe=18;
            p.Motivo="Fallo controlado";
            Ejecutar("CREATE TRIGGER Interrupcion BEFORE UPDATE ON Suscripcion BEGIN SELECT RAISE(ABORT,'Prueba'); END;");
            Bloqueada(()=>Plan.Guardar(p));
            var f=Plan.Leer();
            Assert.AreEqual(85m,f.Saldo);
            Assert.AreEqual(15m,f.Pagos.Single().Importe);
            Assert.AreEqual(0L,f.Pagos.Single().Version);
            Assert.AreEqual(hoy.AddMonths(1),f.Suscripciones.Single().Vencimiento);
            Assert.AreEqual("1500",Valor("SELECT monto_pagado_centimos FROM VW_PagosSuscripcion"));
            Assert.AreEqual("0",Valor("SELECT count(*) FROM AuditoriaFinanciera"));
            Assert.AreEqual("0",Valor("SELECT count(*) FROM RevisionPlan WHERE entidad='RegistroServicio'"));
            Assert.AreEqual("0",Valor("SELECT count(*) FROM pragma_foreign_key_check"));
        }

        [TestMethod]
        public void CalidadDia4PagoParcialConDosEscritoresYLaMismaLectura()
        {
            long id=Plan.Guardar(Credito());
            CompetirPorElMismoPago(Abono(id,100,5));
            Assert.HasCount(1,Plan.Leer().Pagos);
            Assert.AreEqual(995m,Plan.Leer().Deuda);
            Assert.AreEqual(995m,cuentas.Saldo(origen));
        }

        public TestContext TestContext { get; set; }

        internal static void CargarVolumen(EntornoSQLite basePrueba,long origen,long ingreso,long gasto,long metodo,DateTime hoy,int cantidad=10000)
        {
            // Carga en bloque solo para preparar el volumen. Las escrituras de negocio
            // y su control transaccional tienen casos independientes.
            using (var db=basePrueba.Fabrica.Abrir())
                EntornoSQLite.Ejecutar(db,@"WITH RECURSIVE numeros(n) AS (
                    SELECT 1 UNION ALL SELECT n+1 FROM numeros WHERE n<@p5)
                INSERT INTO Movimiento(id_usuario,id_cuenta,id_categoria,id_metodo,tipo,
                    monto_centimos,fecha,descripcion,metodo_historico)
                SELECT 1,@p0,CASE n%2 WHEN 1 THEN @p1 ELSE @p2 END,@p3,
                    CASE n%2 WHEN 1 THEN 'INGRESO' ELSE 'GASTO' END,
                    CASE n%2 WHEN 1 THEN 2 ELSE 1 END,@p4,'Ensayo', 'Medio sintético' FROM numeros",
                origen,ingreso,gasto,metodo,hoy.ToString("yyyy-MM-dd",CultureInfo.InvariantCulture),cantidad);
        }

        [TestMethod]
        public void CalidadDia4ConciliacionConDiezMilMovimientos()
        {
            Plan.Guardar(Tope());
            CargarVolumen(entorno,origen,ingreso,gasto,metodo,hoy);
            var filtro=new FiltroInforme { Desde=hoy,Hasta=hoy };
            var reloj=System.Diagnostics.Stopwatch.StartNew();
            var f=Plan.Leer();
            var lectura=reloj.ElapsedMilliseconds;
            f.CalcularFlujo(filtro,out decimal ingresos,out decimal gastos);
            var filas=f.Consultar(filtro).Take(20).ToList();
            reloj.Stop();
            TestContext.WriteLine("Volumen 10000. Lectura {0} ms. Lectura, flujo y primeras 20 filas {1} ms.",
                lectura,reloj.ElapsedMilliseconds);
            Assert.HasCount(10000,f.Partidas);
            Assert.HasCount(20,filas);
            Assert.AreEqual(100m,ingresos);
            Assert.AreEqual(50m,gastos);
            Assert.AreEqual(150m,f.Saldo);
            Assert.AreEqual(50m,f.Presupuestos.Single().Consumido);
            Assert.AreEqual("15000",Valor("SELECT saldo_centimos FROM VW_SaldoCuenta WHERE nombre='Origen'"));
            Assert.AreEqual("5000",Valor("SELECT sum(monto_centimos) FROM VW_FlujoIngresosGastos WHERE tipo='GASTO'"));
        }
    }
}

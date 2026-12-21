using System;
using System.Data.SQLite;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using GastosPersonales.CORE.Models;
using GastosPersonales.DATA.Repositories;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace GastosPersonales.TESTS
{
    public partial class OperacionesDia3Tests
    {
        [TestMethod]
        public void Dia5GastoEliminadoRecuperaSaldoSinDobleDevolucion()
        {
            Apertura(origen,500);
            Assert.AreEqual(500m,cuentas.Saldo(origen));
            long id=movimientos.Registrar(Gasto(100));
            Assert.AreEqual(400m,cuentas.Saldo(origen));
            PrevalidacionFinanciera.Comprobar(()=>movimientos.Eliminar(id,0,"Duplicado"));
            Assert.AreEqual(400m,cuentas.Saldo(origen));
            movimientos.Eliminar(id,0,"Duplicado");
            Bloqueada(()=>movimientos.Eliminar(id,0,"Repetido"));
            Assert.AreEqual("0",Valor("SELECT count(*) FROM Movimiento"));
            Assert.AreEqual("10000",Valor("SELECT json_extract(anterior,'$.monto_centimos') FROM BajaFinanciera"));
            Assert.ThrowsExactly<SQLiteException>(()=>Ejecutar("DELETE FROM BajaFinanciera"));
            Assert.IsNull(entorno.Inicializar());
            Assert.AreEqual(500m,cuentas.Saldo(origen));
            Assert.AreEqual(500m,Plan.Leer().Saldo);
            Assert.IsEmpty(Plan.Leer().Partidas);
            Assert.AreNotEqual(id,movimientos.Registrar(Gasto(1)));
        }

        [TestMethod]
        public void Dia5PrevalidarSalidasYRevalidarAlConfirmar()
        {
            Action gastoValido=()=>movimientos.Registrar(Gasto(100));
            PrevalidacionFinanciera.Comprobar(gastoValido);
            Assert.IsEmpty(movimientos.Listar());
            Bloqueada(()=>PrevalidacionFinanciera.Comprobar(()=>movimientos.Registrar(Gasto(100.01m))));
            Bloqueada(()=>PrevalidacionFinanciera.Comprobar(()=>transferencias.Registrar(Envio(101))));
            long servicio=Plan.Guardar(Servicio());
            Bloqueada(()=>PrevalidacionFinanciera.Comprobar(()=>Plan.Guardar(Cobro(servicio,101))));
            movimientos.Registrar(Gasto(1));
            Bloqueada(gastoValido);
            long deuda=Plan.Guardar(Credito());
            var pago=Abono(deuda);
            pago.IdCuenta=destino;
            Bloqueada(()=>PrevalidacionFinanciera.Comprobar(()=>Plan.Guardar(pago)));
            Assert.IsEmpty(Plan.Leer().Pagos);
            Assert.HasCount(1,movimientos.Listar());
        }

        [TestMethod]
        public void Dia5CambioDeCuentaYBajaDeIngresoEditado()
        {
            long id=movimientos.Registrar(Ingreso(95));
            movimientos.Rectificar(id,0,new Movimiento(1,destino,ingreso,metodo,"INGRESO",35,hoy,"Cambio"),"Traslado");
            Assert.AreEqual(100m,cuentas.Saldo(origen));
            Assert.AreEqual(35m,cuentas.Saldo(destino));
            Bloqueada(()=>movimientos.Eliminar(id,0,"Obsoleto"));
            movimientos.Eliminar(id,1,"Duplicado");
            Assert.AreEqual(0m,cuentas.Saldo(destino));
            Assert.HasCount(1,movimientos.Historial(id));
            Assert.AreEqual("0",Valor("SELECT count(*) FROM pragma_foreign_key_check"));
            Assert.IsNull(entorno.Inicializar());
        }

        [TestMethod]
        public void Dia5BajaBloqueadaSiElIngresoYaSeConsumio()
        {
            long id=movimientos.Registrar(Ingreso(80,-2));
            movimientos.Registrar(Gasto(140,-1));
            movimientos.Registrar(Ingreso(90));
            Bloqueada(()=>movimientos.Eliminar(id,0,"Saldo histórico"));
            Assert.AreEqual("0",Valor("SELECT count(*) FROM BajaFinanciera"));
            Assert.AreEqual(130m,cuentas.Saldo(origen));
        }

        [TestMethod]
        public void Dia5TransferenciaRectificadaSeRetiraEnAmbasCuentas()
        {
            long id=transferencias.Registrar(Envio(60));
            transferencias.Rectificar(id,0,Envio(42.15m),"Importe");
            Assert.AreEqual(57.85m,cuentas.Saldo(origen));
            Assert.AreEqual(42.15m,cuentas.Saldo(destino));
            Assert.ThrowsExactly<SQLiteException>(()=>Ejecutar("DELETE FROM Transferencia"));
            transferencias.Eliminar(id,1,"Duplicado");
            Assert.AreEqual(0m,cuentas.Saldo(destino));
            Assert.AreEqual(100m,cuentas.Saldo(origen));
            Assert.IsEmpty(transferencias.Listar());
            Assert.AreNotEqual(id,transferencias.Registrar(Envio(1)));
        }

        [TestMethod]
        public void Dia5PagoDeServicioSeRetiraJuntoAlGasto()
        {
            long id=Plan.Guardar(Servicio());
            long primero=Plan.Guardar(Cobro(id));
            long gastoId=movimientos.Listar().Single().IdMovimiento;
            Bloqueada(()=>movimientos.Eliminar(gastoId,0,"Aislado"));
            var pago=Plan.Leer().Pagos.Single();
            pago.Motivo="Corrección";
            Plan.Eliminar(pago);
            Assert.AreEqual(100m,cuentas.Saldo(origen));
            Assert.AreEqual(hoy,Plan.BuscarSuscripcion(id).Vencimiento);
            Assert.IsEmpty(movimientos.Listar());
            Assert.IsEmpty(Plan.Leer().Pagos);
            Assert.AreEqual("2",Valor("SELECT count(*) FROM BajaFinanciera"));
            Assert.AreNotEqual(primero,Plan.Guardar(Cobro(id)));
            Assert.IsNull(entorno.Inicializar());
        }

        [TestMethod]
        public void Dia5AbonoBorradoNoReciclaRevisionYLiberaPrestamo()
        {
            long id=Plan.Guardar(Credito());
            var obsoleto=Abono(id);
            Plan.Guardar(Abono(id));
            var prestamo=Plan.BuscarPrestamo(id);
            prestamo.Motivo="Prueba";
            Bloqueada(()=>Plan.Eliminar(prestamo));
            var pago=Plan.Leer().Pagos.Single();
            pago.Motivo="Duplicado";
            Plan.Eliminar(pago);
            Bloqueada(()=>Plan.Guardar(obsoleto));
            Bloqueada(()=>Plan.Eliminar(prestamo));
            prestamo=Plan.BuscarPrestamo(id);
            Assert.AreEqual(1100m,prestamo.Deuda);
            prestamo.Motivo="Eliminar préstamo";
            Plan.Eliminar(prestamo);
            Assert.AreEqual(100m,cuentas.Saldo(origen));
            Assert.IsEmpty(Plan.Leer().Prestamos);
            Assert.AreNotEqual(id,Plan.Guardar(Credito()));
        }

        [TestMethod]
        public void Dia5EdicionContraEliminacionUnSoloGanador()
        {
            long id=movimientos.Registrar(Gasto(20));
            using (var barrera=new Barrier(2))
            {
                Func<Action,Task<bool>> lanzar=accion=>Task.Factory.StartNew(()=>
                {
                    Assert.IsTrue(barrera.SignalAndWait(TimeSpan.FromSeconds(20)));
                    try { accion(); return true; }
                    catch (InvalidOperationException ex) when (ex.Message.Contains("cambió") ||
                        ex.Message.Contains("inexistente")) { return false; }
                },CancellationToken.None,TaskCreationOptions.LongRunning,TaskScheduler.Default);
                var edicion=lanzar(()=>movimientos.Rectificar(id,0,Gasto(10),"Corregir"));
                var baja=lanzar(()=>movimientos.Eliminar(id,0,"Duplicado"));
                Task.WaitAll(edicion,baja);
                Assert.AreNotEqual(edicion.Result,baja.Result);
                Assert.AreEqual(baja.Result?100m:90m,cuentas.Saldo(origen));
                Assert.AreEqual("1",Valor("SELECT (SELECT count(*) FROM BajaFinanciera)+(SELECT count(*) FROM AuditoriaFinanciera)"));
            }
        }

        [TestMethod]
        public void Dia5CierreDeProcesoRevierteEscrituraYDejaBaseIntegra()
        {
            using (var proceso=ProcesoSQLite.Iniciar(entorno,@"
$db=$f.Abrir()
$cmd=$db.CreateCommand()
$cmd.CommandText=""BEGIN IMMEDIATE; UPDATE Configuracion SET valor='incompleto' WHERE clave='moneda'""
[void]$cmd.ExecuteNonQuery()
[IO.File]::WriteAllText($env:GP_LISTO,'1')
Start-Sleep -Seconds 60"))
            {
                try { ProcesoSQLite.EsperarMarca(proceso,entorno); }
                finally { ProcesoSQLite.Terminar(proceso); }
            }
            Assert.AreEqual("PEN",Valor("SELECT valor FROM Configuracion WHERE clave='moneda'"));
            Assert.AreEqual("ok",Valor("PRAGMA integrity_check"));
            Assert.IsNull(entorno.Inicializar());
        }

        [TestMethod]
        public void Dia5ProcesoIndependienteNoPuedeGastarDosVeces()
        {
            using (var proceso=ProcesoSQLite.Iniciar(entorno,@"
$repo=[GastosPersonales.DATA.Repositories.MovimientoRepository]::new($f)
$db=$f.Abrir()
$cmd=$db.CreateCommand()
$cmd.CommandText=""SELECT id_categoria FROM Categoria WHERE nombre='Salida sintética'""
$cat=$cmd.ExecuteScalar()
$cmd.CommandText=""SELECT id_metodo FROM MetodoPago WHERE nombre='Medio sintético'""
$medio=$cmd.ExecuteScalar()
$db.Dispose()
$m=[GastosPersonales.CORE.Models.Movimiento]::new(1,1,$cat,$medio,'GASTO',75,[DateTime]::Today,'Proceso hijo')
[IO.File]::WriteAllText($env:GP_LISTO,'1')
while(-not [IO.File]::Exists($env:GP_LISTO+'ir')){Start-Sleep -Milliseconds 5}
try { [void]$repo.Registrar($m); exit 0 }
catch { if($_.Exception.GetBaseException().Message.StartsWith('Saldo insuficiente')){exit 3}; throw }"))
            {
                try
                {
                    ProcesoSQLite.EsperarMarca(proceso,entorno);
                    File.WriteAllText(Path.Combine(entorno.Directorio,"listoir"),"1");
                    bool local=true;
                    try { movimientos.Registrar(Gasto(75)); }
                    catch (InvalidOperationException error) when (error.Message.StartsWith("Saldo insuficiente")) { local=false; }
                    Assert.IsTrue(proceso.WaitForExit(20000));
                    Assert.AreEqual(local?3:0,proceso.ExitCode,proceso.StandardError.ReadToEnd());
                    Assert.AreEqual(25m,cuentas.Saldo(origen));
                    Assert.HasCount(1,movimientos.Listar());
                }
                finally { ProcesoSQLite.Terminar(proceso); }
            }
        }
    }
}

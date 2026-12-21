using System;
using System.Data;
using System.Data.SQLite;
using GastosPersonales.CORE.Models;
using GastosPersonales.CORE.Validators;
using GastosPersonales.DATA.Database;
using static GastosPersonales.DATA.Repositories.ControlEscrituraFinanciera;

namespace GastosPersonales.DATA.Repositories
{
    // Solo para una operación financiera síncrona. Nunca se mantiene un bloqueo
    // mientras se espera la respuesta del usuario. El guardado valida de nuevo.
    public static class PrevalidacionFinanciera
    {
        [ThreadStatic] private static bool simulando;

        public static void Comprobar(Action operacion)
        {
            if (simulando) throw new InvalidOperationException("Validación ya iniciada.");
            simulando=true;
            try { operacion(); }
            finally { simulando=false; }
        }

        internal static void Finalizar(SQLiteTransaction tx)
        {
            if (simulando) tx.Rollback();
            else tx.Commit();
        }

        internal static InvalidOperationException Insuficiente(long saldo, decimal solicitado) =>
            new InvalidOperationException($"Saldo insuficiente. Disponible S/ {saldo/100m:N2}. Solicitado S/ {solicitado/100m:N2}.");
    }

    public sealed partial class PlanRepository
    {
        // El trigger V5 exige la imagen exacta y elimina la fila al insertar la baja.
        private static void Baja(Unidad u,string entidad,long id,long version,string motivo)
        {
            u.Escribir(@"INSERT INTO BajaFinanciera(id_usuario,entidad,registro,version,motivo,anterior)
                SELECT @u,entidad,registro,version,@p3,anterior FROM VW_OrigenBaja
                WHERE entidad=@p0 AND registro=@p1 AND version=@p2",entidad,id,version,motivo);
        }

        internal void EliminarOperacion(int titular,bool movimiento,long id,long version,string motivo) =>
            Ejecutar(titular,u =>
            {
                motivo=MovimientoValidator.ValidarCambio(id,version,motivo);
                long origen, destino=0;
                if (movimiento)
                {
                    if (u.Numero("SELECT count(*) FROM RegistroServicio WHERE id_movimiento=@p0",id)!=0)
                        throw new InvalidOperationException("Elimina el pago desde Suscripciones para corregir también el vencimiento.");
                    origen=u.Numero("SELECT id_cuenta FROM Movimiento WHERE id_movimiento=@p0 AND id_usuario=@u AND version=@p1",id,version);
                }
                else
                {
                    origen=u.Numero("SELECT id_cuenta_origen FROM Transferencia WHERE id_transferencia=@p0 AND version=@p1",id,version);
                    destino=u.Numero("SELECT id_cuenta_destino FROM Transferencia WHERE id_transferencia=@p0",id);
                    ValidarCuenta(u.Db,u.Tx,titular,destino,Dia(DateTime.Today),true);
                }
                ValidarCuenta(u.Db,u.Tx,titular,origen,Dia(DateTime.Today),true);
                Baja(u,movimiento?"Movimiento":"Transferencia",id,version,motivo);
                u.Saldo(origen);
                if (!movimiento) u.Saldo(destino);
                return id;
            });

        public void Eliminar(int titular,RegistroPlan registro) => Ejecutar(titular,u =>
        {
            PlanValidator.Motivo(registro.Motivo);
            long cuenta;
            if (registro is Prestamo deuda)
            {
                u.ExigirPagosVigentes(deuda.Id,deuda.RevisionPagos);
                if (u.Numero("SELECT count(*) FROM PagoPrestamo WHERE id_prestamo=@p0",deuda.Id)!=0)
                    throw new InvalidOperationException("Elimina primero los abonos del préstamo, incluidos los anulados.");
                cuenta=u.Numero("SELECT id_cuenta FROM Prestamo WHERE id_usuario=@u AND id_prestamo=@p0 AND version=@p1",
                    deuda.Id,deuda.Version);
                Baja(u,"Prestamo",deuda.Id,deuda.Version,deuda.Motivo);
            }
            else if (registro is Pago pago)
            {
                if (pago.Servicio) return EliminarServicio(u,pago);
                u.ExigirPagosVigentes(pago.Contrato,pago.RevisionPagos);
                cuenta=u.Numero(@"SELECT a.id_cuenta FROM PagoPrestamo a JOIN Prestamo p USING(id_prestamo)
                    WHERE a.id_pago_prestamo=@p0 AND a.version=@p1 AND p.id_prestamo=@p2 AND p.version=@p3 AND p.id_usuario=@u",
                    pago.Id,pago.Version,pago.Contrato,pago.VersionContrato);
                Baja(u,"PagoPrestamo",pago.Id,pago.Version,pago.Motivo);
            }
            else throw Conflicto();
            ValidarCuenta(u.Db,u.Tx,titular,cuenta,Dia(DateTime.Today),true);
            u.Saldo(cuenta);
            return registro.Id;
        });

        private static long EliminarServicio(Unidad u,Pago p)
        {
            long movimiento=0,cuenta=0,version=0;
            string previo=null,siguiente=null,actual=null;
            bool vigente=false;
            u.Filas(@"SELECT r.id_movimiento,m.id_cuenta,m.version,r.vencimiento,r.siguiente,s.proximo_vencimiento,r.anulada
                FROM RegistroServicio r JOIN Movimiento m USING(id_movimiento) JOIN Suscripcion s USING(id_suscripcion)
                WHERE r.id_pago_suscripcion=@p0 AND r.version=@p1 AND s.id_suscripcion=@p2 AND s.version=@p3
                AND s.id_usuario=@u AND m.id_usuario=@u AND r.anulada=m.anulada",r=>
            {
                movimiento=r.GetInt64(0);
                cuenta=r.GetInt64(1);
                version=r.GetInt64(2);
                previo=r[3].ToString();
                siguiente=r[4].ToString();
                actual=r[5].ToString();
                vigente=r.GetInt64(6)==0;
            },p.Id,p.Version,p.Contrato,p.VersionContrato);
            if (movimiento==0) throw Conflicto();
            ValidarCuenta(u.Db,u.Tx,u.Usuario,cuenta,Dia(DateTime.Today),true);
            if (vigente)
            {
                if (string.IsNullOrEmpty(previo) || siguiente!=actual)
                    throw new InvalidOperationException("Solo se puede eliminar el último pago con vencimiento comprobable. Revisa los pagos posteriores y los datos heredados.");
                u.Escribir("DELETE FROM PagoSuscripcion WHERE id_pago_suscripcion=@p0 AND id_movimiento=@p1",p.Id,movimiento);
                actual=previo;
            }
            Baja(u,"RegistroServicio",p.Id,p.Version,p.Motivo);
            Baja(u,"Movimiento",movimiento,version,p.Motivo);
            u.Escribir(@"UPDATE Suscripcion SET version=version+1,motivo=@p0,proximo_vencimiento=@p1
                WHERE id_suscripcion=@p2 AND version=@p3 AND id_usuario=@u",p.Motivo,string.IsNullOrEmpty(actual)?null:actual,p.Contrato,p.VersionContrato);
            u.Saldo(cuenta);
            return p.Id;
        }
    }
}

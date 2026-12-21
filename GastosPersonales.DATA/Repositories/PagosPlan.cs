using System;
using GastosPersonales.CORE.Models;
using GastosPersonales.CORE.Validators;
using static GastosPersonales.CORE.Helpers.ConversorMonetario;
using static GastosPersonales.DATA.Repositories.ControlEscrituraFinanciera;

namespace GastosPersonales.DATA.Repositories
{
    public sealed partial class PlanRepository
    {
        public long Pagar(int titular, Pago pago, bool anular) => Ejecutar(titular,u =>
        {
            if (anular)
            {
                PlanValidator.Motivo(pago.Motivo);
                if (pago.Id<=0) throw Conflicto();
            }
            else PlanValidator.Validar(pago);
            return pago.Servicio ? CobrarServicio(u,pago,anular) : Amortizar(u,pago,anular);
        });

        private static long Amortizar(Unidad u, Pago p, bool anular)
        {
            if (u.Numero(@"SELECT count(*) FROM Prestamo WHERE id_prestamo=@p0 AND id_usuario=@u
                    AND anulado=0 AND version=@p1",p.Contrato,p.VersionContrato)!=1) throw Conflicto();
            u.ExigirPagosVigentes(p.Contrato,p.RevisionPagos);
            long anterior=0;
            if (p.Id!=0)
            {
                anterior=u.Numero(@"SELECT id_cuenta FROM PagoPrestamo WHERE id_pago_prestamo=@p0
                    AND version=@p1 AND anulado=0 AND id_prestamo=@p2",p.Id,p.Version,p.Contrato);
                ValidarCuenta(u.Db,u.Tx,u.Usuario,anterior,Dia(DateTime.Today),true);
            }
            if (anular)
                u.Escribir(@"UPDATE PagoPrestamo SET version=version+1,motivo=@p0,anulado=1
                    WHERE id_pago_prestamo=@p1 AND version=@p2 AND anulado=0",p.Motivo,p.Id,p.Version);
            else
            {
                ValidarCuenta(u.Db,u.Tx,u.Usuario,p.IdCuenta,Dia(p.Fecha),p.Id!=0);
                if (u.Numero("SELECT count(*) FROM MetodoPago WHERE id_metodo=@p0 AND estado=1",p.IdMetodo)!=1)
                    throw new InvalidOperationException("Selecciona un método activo.");
                long capital=ACentimos(p.Importe), interes=ACentimos(p.Interes), costos=ACentimos(p.Costos);
                if (p.Id==0)
                    u.Escribir(@"INSERT INTO PagoPrestamo(id_pago_prestamo,id_prestamo,id_cuenta,id_metodo,fecha_pago,
                        capital_pagado_centimos,interes_pagado_centimos,otros_costos_centimos,observacion)
                        VALUES(@p8,@p0,@p1,@p2,@p3,@p4,@p5,@p6,@p7)",p.Contrato,p.IdCuenta,p.IdMetodo,
                        Dia(p.Fecha),capital,interes,costos,p.Observacion,u.Nuevo("PagoPrestamo","id_pago_prestamo"));
                else
                    u.Escribir(@"UPDATE PagoPrestamo SET id_cuenta=@p0,id_metodo=@p1,fecha_pago=@p2,
                        capital_pagado_centimos=@p3,interes_pagado_centimos=@p4,otros_costos_centimos=@p5,
                        observacion=@p6,motivo=@p7,version=version+1 WHERE id_pago_prestamo=@p8 AND version=@p9 AND anulado=0",
                        p.IdCuenta,p.IdMetodo,Dia(p.Fecha),capital,interes,costos,p.Observacion,p.Motivo,p.Id,p.Version);
                u.Saldo(p.IdCuenta);
            }
            if (anterior!=0 && (anular || p.IdCuenta!=anterior)) u.Saldo(anterior);
            if (u.Numero(@"SELECT count(*) FROM VW_DeudaPendiente WHERE id_prestamo=@p0 AND id_usuario=@u
                AND capital_pendiente_centimos>=0 AND interes_pendiente_centimos>=0 AND otros_pendientes_centimos>=0
                AND typeof(total_pendiente_centimos)='integer'",p.Contrato)!=1)
                throw new InvalidOperationException("La deuda residual no es válida.");
            if (p.Id==0) return u.Numero("SELECT last_insert_rowid()");
            u.Auditoria("PagoPrestamo",p);
            return p.Id;
        }

        private static long CobrarServicio(Unidad u, Pago p, bool anular)
        {
            long categoria=0, revision=0;
            string estado=null, frecuencia=null, nombre=null;
            DateTime? vence=null, ancla=null;
            u.Filas(@"SELECT id_categoria,nombre,estado,frecuencia,proximo_vencimiento,ancla,version FROM Suscripcion
                WHERE id_suscripcion=@p0 AND id_usuario=@u",r=>
            {
                categoria=r.GetInt64(0);
                nombre=r.GetString(1);
                estado=r.GetString(2);
                frecuencia=r.GetString(3);
                if (!r.IsDBNull(4)) vence=Fecha(r.GetString(4));
                if (!r.IsDBNull(5)) ancla=Fecha(r.GetString(5));
                revision=r.GetInt64(6);
            },p.Contrato);
            if (estado==null) throw Conflicto();
            if (revision!=p.VersionContrato)
                throw new InvalidOperationException("El registro cambió de versión. Actualiza la suscripción antes de continuar.");
            var gasto=new Movimiento(u.Usuario,p.IdCuenta,categoria,p.IdMetodo,"GASTO",p.Importe,p.Fecha,
                string.IsNullOrWhiteSpace(p.Observacion) ? "Suscripción · " + nombre : p.Observacion);
            if (!anular) MovimientoValidator.Validar(gasto);
            long id=p.Id;
            long movimiento;
            string observacion=null;
            if (id==0)
            {
                if (estado!="ACTIVA") throw new InvalidOperationException("La suscripción no está activa.");
                if (!vence.HasValue || Mes(vence.Value)!=p.Periodo)
                    throw new InvalidOperationException("El período debe coincidir con el vencimiento pendiente.");
                if (u.Numero(@"SELECT EXISTS(SELECT 1 FROM RegistroServicio
                    WHERE id_suscripcion=@p0 AND anulada=0 AND periodo>=@p1)",p.Contrato,p.Periodo)!=0)
                    throw new InvalidOperationException("Confirma una fecha posterior al último período ya pagado.");
                DateTime siguiente=Suscripcion.Siguiente(vence.Value,frecuencia,(ancla ?? vence.Value).Day);
                movimiento=MovimientoRepository.Registrar(u.Db,u.Tx,gasto);
                u.Saldo(p.IdCuenta);
                u.Escribir(@"INSERT INTO RegistroServicio(id_pago_suscripcion,id_suscripcion,id_movimiento,periodo,vencimiento,siguiente)
                    VALUES(@p5,@p0,@p1,@p2,@p3,@p4)",p.Contrato,movimiento,p.Periodo,Dia(vence),Dia(siguiente),
                    u.Nuevo("RegistroServicio","id_pago_suscripcion"));
                id=u.Numero("SELECT last_insert_rowid()");
                vence=siguiente;
            }
            else
            {
                long vm=0;
                movimiento=0;
                string periodo=null, previo=null, posterior=null;
                u.Filas(@"SELECT s.id_movimiento,m.version,s.periodo,s.vencimiento,s.siguiente,ps.observacion
                    FROM RegistroServicio s JOIN Movimiento m USING(id_movimiento)
                    JOIN PagoSuscripcion ps USING(id_pago_suscripcion,id_movimiento,id_suscripcion,periodo)
                    WHERE s.id_pago_suscripcion=@p0 AND s.version=@p1 AND s.id_suscripcion=@p2 AND s.anulada=0
                    AND m.anulada=0 AND m.id_usuario=@u",r=>
                {
                    movimiento=r.GetInt64(0);
                    vm=r.GetInt64(1);
                    periodo=r.GetString(2);
                    previo=r.IsDBNull(3)?null:r.GetString(3);
                    posterior=r.IsDBNull(4)?null:r.GetString(4);
                    observacion=r.IsDBNull(5)?null:r.GetString(5);
                },id,p.Version,p.Contrato);
                if (movimiento==0) throw Conflicto();
                if (anular)
                {
                    if (previo==null || posterior!=Dia(vence))
                        throw new InvalidOperationException("Solo se revierte el último vencimiento documentado. Revisa los pagos posteriores.");
                    vence=Fecha(previo);
                }
                else if (p.Periodo!=periodo)
                    throw new InvalidOperationException("Para cambiar el período anula el pago y revisa el vencimiento.");
                // Al rectificar o anular solo se retira el enlace activo
                // durante la revisión en la misma transacción que el movimiento protegido.
                u.Escribir("DELETE FROM PagoSuscripcion WHERE id_pago_suscripcion=@p0 AND id_movimiento=@p1",id,movimiento);
                RectificacionFinanciera.Aplicar(u.Db,u.Tx,u.Usuario,movimiento,vm,p.Motivo,true,anular?null:gasto,null);
                u.Escribir(@"UPDATE RegistroServicio SET anulada=@p0,motivo=@p1,version=version+1
                    WHERE id_pago_suscripcion=@p2 AND version=@p3 AND anulada=0",anular?1:0,p.Motivo,id,p.Version);
                u.Auditoria("RegistroServicio",p);
            }
            if (!anular)
                u.Escribir(@"INSERT INTO PagoSuscripcion(id_pago_suscripcion,id_suscripcion,id_movimiento,periodo,observacion)
                    VALUES(@p0,@p1,@p2,@p3,@p4)",id,p.Contrato,movimiento,p.Periodo,observacion);
            u.Escribir(@"UPDATE Suscripcion SET proximo_vencimiento=@p0,version=version+1,motivo=@p1
                WHERE id_suscripcion=@p2 AND id_usuario=@u AND version=@p3",
                Dia(vence),p.Id==0?"Pago de "+p.Periodo:p.Motivo,p.Contrato,revision);
            u.Auditoria("Suscripcion",new Suscripcion { Id=p.Contrato,Version=revision });
            return id;
        }
    }
}

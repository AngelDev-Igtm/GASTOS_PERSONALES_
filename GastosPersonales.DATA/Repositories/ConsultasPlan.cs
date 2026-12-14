using System;
using System.Data.SQLite;
using System.Linq;
using System.IO;
using GastosPersonales.CORE.Models;
using static GastosPersonales.CORE.Helpers.ConversorMonetario;

namespace GastosPersonales.DATA.Repositories
{
    public sealed partial class PlanRepository
    {
        private static DateTime? Opcional(SQLiteDataReader r,int i) =>
            r.IsDBNull(i) ? (DateTime?)null : Fecha(r.GetString(i));

        private static OpcionPlan Opcion(SQLiteDataReader r) => new OpcionPlan {
            Id=r.GetInt64(0), Nombre=r.GetString(1), Activa=r.GetInt64(2)==1 };

        // Las proyecciones comparten la misma instantánea, sin multiplicar filas al cruzar pagos.
        public InformeFinanciero Leer(int titular) => Ejecutar(titular, u =>
        {
            var f=new InformeFinanciero();
            u.Filas(@"SELECT id_cuenta,nombre,estado,saldo_centimos FROM VW_SaldoCuenta WHERE id_usuario=@u
                ORDER BY nombre",r=>
            {
                var cuenta=Opcion(r);
                f.Cuentas.Add(cuenta);
                if (!(r[3] is long saldo) || saldo<0)
                    throw new InvalidDataException("Saldo inválido o fuera del rango entero.");
                if (cuenta.Activa) f.Disponible+=ASoles(saldo);
                else f.Inactivo+=ASoles(saldo);
            });
            u.Filas("SELECT id_categoria,nombre,estado,tipo FROM Categoria ORDER BY nombre",r=>
            {
                var c=Opcion(r);
                c.Tipo=r.GetString(3);
                f.Categorias.Add(c);
            });
            u.Filas("SELECT id_metodo,nombre,estado FROM MetodoPago ORDER BY nombre",r=>f.Metodos.Add(Opcion(r)));
            u.Filas(@"SELECT m.id_movimiento,m.fecha,m.id_cuenta,c.nombre,m.id_categoria,g.nombre,m.tipo,
                    m.monto_centimos,m.descripcion,m.anulada FROM Movimiento m JOIN Cuenta c USING(id_cuenta)
                    JOIN Categoria g USING(id_categoria) WHERE m.id_usuario=@u AND c.id_usuario=@u",r=>
                f.Partidas.Add(new Partida { Id=r.GetInt64(0),Fecha=Fecha(r.GetString(1)),IdCuenta=r.GetInt64(2),
                    Cuenta=r.GetString(3),IdCategoria=r.GetInt64(4),Categoria=r.GetString(5),Tipo=r.GetString(6),
                    Importe=ASoles(r.GetInt64(7)),Concepto=r[8].ToString(),Anulada=r.GetInt64(9)!=0 }));
            u.Filas(@"SELECT t.id_transferencia,t.fecha,a.id_cuenta,a.nombre,b.id_cuenta,b.nombre,
                    t.monto_centimos,t.descripcion,t.anulada FROM Transferencia t
                    JOIN Cuenta a ON a.id_cuenta=t.id_cuenta_origen JOIN Cuenta b ON b.id_cuenta=t.id_cuenta_destino
                    WHERE a.id_usuario=@u AND b.id_usuario=@u",r=>
                f.Partidas.Add(new Partida { Id=r.GetInt64(0),Fecha=Fecha(r.GetString(1)),IdCuenta=r.GetInt64(2),
                    Cuenta=r.GetString(3),IdDestino=r.GetInt64(4),Destino=r.GetString(5),Tipo="TRANSFERENCIA",
                    Importe=ASoles(r.GetInt64(6)),Concepto=r[7].ToString(),Anulada=r.GetInt64(8)!=0 }));
            var consumos=f.Partidas.Where(x=>!x.Anulada && x.Tipo=="GASTO")
                .ToLookup(x=>new { x.IdCategoria,x.Periodo });
            u.Filas(@"SELECT id_presupuesto,id_categoria,c.nombre,periodo,limite_centimos,version FROM Presupuesto
                    JOIN Categoria c USING(id_categoria) WHERE id_usuario=@u ORDER BY periodo DESC,c.nombre",r=>
            {
                var b=new Presupuesto { Id=r.GetInt64(0),IdCategoria=r.GetInt64(1),Categoria=r.GetString(2),
                    Periodo=r.GetString(3),Limite=ASoles(r.GetInt64(4)),Version=r.GetInt64(5) };
                b.Consumido=consumos[new { b.IdCategoria,b.Periodo }].Sum(x=>x.Importe);
                f.Presupuestos.Add(b);
            });
            u.Filas(@"SELECT id_suscripcion,id_categoria,c.nombre,s.nombre,precio_centimos,frecuencia,
                    proximo_vencimiento,s.estado,s.version,coalesce(r.pagos,0),r.ultimo
                    FROM Suscripcion s JOIN Categoria c USING(id_categoria)
                    LEFT JOIN (SELECT id_suscripcion,count(*) pagos,max(CASE WHEN anulada=0 THEN periodo END) ultimo
                        FROM RegistroServicio GROUP BY id_suscripcion) r USING(id_suscripcion)
                    WHERE id_usuario=@u ORDER BY proximo_vencimiento",r=>
                f.Suscripciones.Add(new Suscripcion { Id=r.GetInt64(0),IdCategoria=r.GetInt64(1),Categoria=r.GetString(2),
                    Nombre=r.GetString(3),Precio=r.IsDBNull(4)?(decimal?)null:ASoles(r.GetInt64(4)),Frecuencia=r.GetString(5),
                    Vencimiento=Opcional(r,6),Estado=r.GetString(7),Version=r.GetInt64(8),Pagos=checked((int)r.GetInt64(9)),
                    UltimoPeriodoVigente=r.IsDBNull(10)?null:r.GetString(10) }));
            u.Filas(@"SELECT p.id_prestamo,p.id_cuenta,c.nombre,p.entidad,p.capital_centimos,p.interes_total_centimos,
                    p.otros_costos_centimos,p.fecha_desembolso,p.fecha_vencimiento,p.numero_cuotas,p.version,p.anulado,
                    d.capital_pendiente_centimos,d.interes_pendiente_centimos,d.otros_pendientes_centimos,
                    coalesce(t.revision,0),typeof(d.total_pendiente_centimos)
                    FROM Prestamo p JOIN Cuenta c USING(id_cuenta) LEFT JOIN VW_DeudaPendiente d USING(id_prestamo)
                    LEFT JOIN (SELECT id_prestamo,sum(1+version) revision FROM PagoPrestamo GROUP BY id_prestamo) t USING(id_prestamo)
                    WHERE p.id_usuario=@u ORDER BY p.fecha_vencimiento",r=>
            {
                bool anulado=r.GetInt64(11)!=0;
                if (!anulado && (r.GetString(16)!="integer" || r.GetInt64(12)<0 || r.GetInt64(13)<0 || r.GetInt64(14)<0))
                    throw new InvalidDataException("Deuda inválida o fuera del rango entero.");
                f.Prestamos.Add(new Prestamo { Id=r.GetInt64(0),IdCuenta=r.GetInt64(1),Cuenta=r.GetString(2),
                    Entidad=r.GetString(3),Capital=ASoles(r.GetInt64(4)),Interes=ASoles(r.GetInt64(5)),Costos=ASoles(r.GetInt64(6)),
                    Fecha=Fecha(r.GetString(7)),Vencimiento=Opcional(r,8),Cuotas=r.GetInt64(9),Version=r.GetInt64(10),
                    Anulado=anulado,CapitalPendiente=anulado?0:ASoles(r.GetInt64(12)),
                    InteresPendiente=anulado?0:ASoles(r.GetInt64(13)),CostosPendientes=anulado?0:ASoles(r.GetInt64(14)),
                    RevisionPagos=r.GetInt64(15) });
            });
            LeerPagos(u,f);
            return f;
        },true);

        private static void LeerPagos(Unidad u,InformeFinanciero f)
        {
            var servicios=f.Suscripciones.ToDictionary(x=>x.Id);
            var prestamos=f.Prestamos.ToDictionary(x=>x.Id);
            u.Filas(@"SELECT r.id_pago_suscripcion,r.id_suscripcion,s.nombre,m.id_cuenta,c.nombre,m.id_metodo,
                m.metodo_historico,m.fecha,r.periodo,m.monto_centimos,r.anulada,r.version,m.descripcion,m.id_categoria
                FROM RegistroServicio r JOIN Suscripcion s USING(id_suscripcion) JOIN Movimiento m USING(id_movimiento)
                JOIN Cuenta c ON c.id_cuenta=m.id_cuenta WHERE s.id_usuario=@u AND m.id_usuario=@u",r=>
                f.Pagos.Add(new Pago(servicios[r.GetInt64(1)]) { Id=r.GetInt64(0),
                    IdCuenta=r.GetInt64(3),Cuenta=r.GetString(4),IdMetodo=r.GetInt64(5),Metodo=r[6].ToString(),
                    Fecha=Fecha(r.GetString(7)),Periodo=r.GetString(8),Importe=ASoles(r.GetInt64(9)),Anulado=r.GetInt64(10)!=0,
                    Version=r.GetInt64(11),Observacion=r[12].ToString(),IdCategoria=r.GetInt64(13) }));
            u.Filas(@"SELECT t.id_pago_prestamo,t.id_prestamo,p.entidad,t.id_cuenta,c.nombre,t.id_metodo,
                m.nombre,t.fecha_pago,t.capital_pagado_centimos,t.interes_pagado_centimos,t.otros_costos_centimos,
                t.anulado,t.version,t.observacion FROM PagoPrestamo t JOIN Prestamo p USING(id_prestamo)
                JOIN Cuenta c ON c.id_cuenta=t.id_cuenta JOIN MetodoPago m USING(id_metodo) WHERE p.id_usuario=@u",r=>
            {
                var pago=new Pago(prestamos[r.GetInt64(1)]) { Id=r.GetInt64(0),IdCuenta=r.GetInt64(3),
                    Cuenta=r.GetString(4),IdMetodo=r.GetInt64(5),Metodo=r.GetString(6),Fecha=Fecha(r.GetString(7)),
                    Importe=ASoles(r.GetInt64(8)),Interes=ASoles(r.GetInt64(9)),Costos=ASoles(r.GetInt64(10)),
                    Anulado=r.GetInt64(11)!=0,Version=r.GetInt64(12),Observacion=r[13].ToString() };
                f.Pagos.Add(pago);
                if (pago.Interes+pago.Costos>0)
                    f.Partidas.Add(new Partida { Id=pago.Id,Fecha=pago.Fecha,Tipo="GASTO",IdCuenta=pago.IdCuenta,
                        Cuenta=pago.Cuenta,Categoria="Costos financieros",Importe=pago.Interes+pago.Costos,
                        Concepto="Intereses y costos · "+pago.Nombre,Anulada=pago.Anulado });
            });
        }
    }
}

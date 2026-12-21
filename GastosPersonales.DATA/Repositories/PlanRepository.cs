using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.Globalization;
using GastosPersonales.CORE.Interfaces;
using GastosPersonales.CORE.Models;
using GastosPersonales.CORE.Validators;
using GastosPersonales.DATA.Database;
using static GastosPersonales.CORE.Helpers.ConversorMonetario;
using static GastosPersonales.DATA.Repositories.ControlEscrituraFinanciera;

namespace GastosPersonales.DATA.Repositories
{
    public sealed partial class PlanRepository : IPlanRepository
    {
        private readonly ConexionSQLite fabrica;
        public PlanRepository(ConexionSQLite fabrica)
        {
            this.fabrica = fabrica ?? throw new ArgumentNullException(nameof(fabrica));
        }

        private static string Dia(DateTime? fecha) => fecha?.ToString("yyyy-MM-dd",CultureInfo.InvariantCulture);
        private static DateTime Fecha(string texto) => DateTime.ParseExact(texto,"yyyy-MM-dd",CultureInfo.InvariantCulture);
        private static string Mes(DateTime fecha) => fecha.ToString("yyyy-MM", CultureInfo.InvariantCulture);
        private static InvalidOperationException Conflicto() =>
            new InvalidOperationException("El registro cambió, no existe o no admite esta acción. Actualiza la consulta.");

        // Una unidad por petición. Los identificadores de tablas se eligen exclusivamente en DATA.
        private sealed class Unidad
        {
            internal readonly SQLiteConnection Db;
            internal readonly SQLiteTransaction Tx;
            internal readonly int Usuario;
            internal Unidad(SQLiteConnection db, SQLiteTransaction tx, int usuario)
            {
                Db = db;
                Tx = tx;
                Usuario = usuario;
            }
            private SQLiteCommand Comando(string sql, object[] valores)
            {
                var cmd = new SQLiteCommand(sql,Db,Tx);
                cmd.Parameters.AddWithValue("@u",Usuario);
                for (int i=0; i<valores.Length; i++)
                    cmd.Parameters.AddWithValue("@p"+i,valores[i] ?? DBNull.Value);
                return cmd;
            }
            internal void Escribir(string sql, params object[] valores)
            {
                using (var cmd = Comando(sql,valores))
                    if (cmd.ExecuteNonQuery()!=1) throw Conflicto();
            }
            internal object Valor(string sql, params object[] valores)
            {
                using (var cmd = Comando(sql,valores)) return cmd.ExecuteScalar();
            }
            internal long Numero(string sql, params object[] valores)
            {
                var v=Valor(sql,valores);
                if (!(v is long) && !(v is int)) throw Conflicto();
                return Convert.ToInt64(v);
            }
            internal void Filas(string sql, Action<SQLiteDataReader> leer, params object[] valores)
            {
                using (var cmd=Comando(sql,valores))
                using (var r=cmd.ExecuteReader())
                    while (r.Read()) leer(r);
            }
            internal void Categoria(long id)
            {
                if (Numero("SELECT count(*) FROM Categoria WHERE id_categoria=@p0 AND tipo='GASTO' AND estado=1",id)!=1)
                    throw new InvalidOperationException("Selecciona una categoría activa de gasto.");
            }
            internal long Nuevo(string tabla, string clave) => checked(Numero("SELECT max(coalesce((SELECT max("+
                clave+") FROM "+tabla+"),0),coalesce((SELECT max(registro) FROM RevisionPlan WHERE entidad=@p0),0),"+
                "coalesce((SELECT max(registro) FROM BajaFinanciera WHERE entidad=@p0),0))",tabla)+1);
            internal void ExigirPagosVigentes(long contrato, long revision)
            {
                if (Numero(@"SELECT coalesce((SELECT revision FROM VW_RevisionAbonos
                    WHERE id_prestamo=@p0),0)",contrato)!=revision)
                    throw new InvalidOperationException("Los pagos han cambiado. Actualiza la deuda antes de continuar.");
            }
            internal void Saldo(long cuenta) => RectificacionFinanciera.Reconstruir(Db,Tx,Usuario,cuenta);
            internal void Auditoria(string tabla, RegistroPlan registro)
            {
                if (Numero(@"SELECT count(*) FROM RevisionPlan WHERE entidad=@p0 AND registro=@p1
                    AND version=@p2 AND id_usuario=@u", tabla,registro.Id,checked(registro.Version+1))!=1)
                    throw new InvalidOperationException("Falta evidencia de la revisión.");
            }
        }

        private T Ejecutar<T>(int usuario, Func<Unidad,T> tarea, bool lectura=false)
        {
            if (usuario!=1) throw new InvalidOperationException("Titular no válido.");
            try
            {
                using (var db=fabrica.Abrir())
                using (var tx=db.BeginTransaction(lectura ? IsolationLevel.ReadCommitted : IsolationLevel.Serializable))
                {
                    var valor=tarea(new Unidad(db,tx,usuario));
                    if (lectura) tx.Commit();
                    else PrevalidacionFinanciera.Finalizar(tx);
                    return valor;
                }
            }
            catch (SQLiteException error) when (error.ResultCode==SQLiteErrorCode.Constraint)
            {
                throw new InvalidOperationException("Se incumple una restricción. Revisa duplicados, referencias y componentes pendientes.",error);
            }
        }

        public long Guardar(int titular, Presupuesto b) => Ejecutar(titular, u =>
        {
            PlanValidator.Validar(b);
            u.Categoria(b.IdCategoria);
            if (b.Id==0)
            {
                long id=u.Nuevo("Presupuesto","id_presupuesto");
                u.Escribir(@"INSERT INTO Presupuesto(id_presupuesto,id_usuario,id_categoria,periodo,limite_centimos)
                    VALUES(@p0,@u,@p1,@p2,@p3)",id,b.IdCategoria,b.Periodo,ACentimos(b.Limite));
                return id;
            }
            u.Escribir(@"UPDATE Presupuesto SET limite_centimos=@p0,periodo=@p1,version=version+1,motivo=@p2
                WHERE id_presupuesto=@p3 AND version=@p4 AND id_usuario=@u AND id_categoria=@p5",
                ACentimos(b.Limite),b.Periodo,b.Motivo,b.Id,b.Version,b.IdCategoria);
            u.Auditoria("Presupuesto",b);
            return b.Id;
        });

        public long Guardar(int titular, Suscripcion s) => Ejecutar(titular,u =>
        {
            PlanValidator.Validar(s);
            u.Categoria(s.IdCategoria);
            object precio=s.Precio.HasValue ? (object)ACentimos(s.Precio.Value) : null;
            if (s.Id==0)
            {
                long id=u.Nuevo("Suscripcion","id_suscripcion");
                u.Escribir(@"INSERT INTO Suscripcion(id_suscripcion,id_usuario,id_categoria,nombre,precio_centimos,
                    frecuencia,proximo_vencimiento,ancla) VALUES(@p0,@u,@p1,@p2,@p3,@p4,@p5,@p5)",
                    id,s.IdCategoria,s.Nombre.Trim(),precio,s.Frecuencia,Dia(s.Vencimiento));
                return id;
            }
            u.Escribir(@"UPDATE Suscripcion SET nombre=@p0,precio_centimos=@p1,frecuencia=@p2,
                ancla=CASE WHEN proximo_vencimiento IS @p3 THEN ancla ELSE @p3 END,
                proximo_vencimiento=@p3,version=version+1,motivo=@p4
                WHERE id_usuario=@u AND id_suscripcion=@p5 AND version=@p6 AND id_categoria=@p7
                AND estado<>'CANCELADA' AND (
                    proximo_vencimiento IS @p3 OR NOT EXISTS
                        (SELECT 1 FROM RegistroServicio WHERE id_suscripcion=@p5 AND anulada=0)
                    OR ((proximo_vencimiento IS NULL OR substr(proximo_vencimiento,1,7)<=
                            (SELECT max(periodo) FROM RegistroServicio WHERE id_suscripcion=@p5 AND anulada=0))
                        AND NOT EXISTS (SELECT 1 FROM RegistroServicio WHERE id_suscripcion=@p5 AND anulada=0
                            AND (vencimiento IS NOT NULL OR periodo>=substr(@p3,1,7)))))",
                s.Nombre.Trim(),precio,s.Frecuencia,Dia(s.Vencimiento),s.Motivo,s.Id,s.Version,s.IdCategoria);
            u.Auditoria("Suscripcion",s);
            return s.Id;
        });

        public void CambiarEstado(int titular, Suscripcion s, string estado) => Ejecutar(titular,u =>
        {
            PlanValidator.Motivo(s.Motivo);
            u.Escribir(@"UPDATE Suscripcion SET estado=@p0,version=version+1,motivo=@p1
                WHERE id_usuario=@u AND id_suscripcion=@p2 AND version=@p3 AND
                ((estado='ACTIVA' AND @p0 IN ('PAUSADA','CANCELADA')) OR
                 (estado='PAUSADA' AND @p0 IN ('ACTIVA','CANCELADA')))",estado,s.Motivo,s.Id,s.Version);
            u.Auditoria("Suscripcion",s);
            return s.Id;
        });

        public long Guardar(int titular, Prestamo p) => Ejecutar(titular,u =>
        {
            PlanValidator.Validar(p);
            ValidarCuenta(u.Db,u.Tx,titular,p.IdCuenta,Dia(p.Fecha),p.Id!=0);
            long id=p.Id;
            if (id==0)
            {
                u.Escribir(@"INSERT INTO Prestamo(id_prestamo,id_usuario,id_cuenta,entidad,capital_centimos,interes_total_centimos,
                    otros_costos_centimos,fecha_desembolso,fecha_vencimiento,numero_cuotas)
                    VALUES(@p8,@u,@p0,@p1,@p2,@p3,@p4,@p5,@p6,@p7)",p.IdCuenta,p.Entidad.Trim(),ACentimos(p.Capital),
                    ACentimos(p.Interes),ACentimos(p.Costos),Dia(p.Fecha),Dia(p.Vencimiento),p.Cuotas,u.Nuevo("Prestamo","id_prestamo"));
                id=u.Numero("SELECT last_insert_rowid()");
            }
            else
            {
                u.ExigirPagosVigentes(id,p.RevisionPagos);
                long original=u.Numero("SELECT id_cuenta FROM Prestamo WHERE id_prestamo=@p0 AND id_usuario=@u",id);
                ValidarCuenta(u.Db,u.Tx,titular,original,Dia(DateTime.Today),true);
                u.Escribir(@"UPDATE Prestamo SET id_cuenta=@p0,entidad=@p1,capital_centimos=@p2,
                    interes_total_centimos=@p3,otros_costos_centimos=@p4,fecha_desembolso=@p5,
                    fecha_vencimiento=@p6,numero_cuotas=@p7,motivo=@p8,version=version+1
                    WHERE id_prestamo=@p9 AND version=@p10 AND id_usuario=@u AND anulado=0",
                    p.IdCuenta,p.Entidad.Trim(),ACentimos(p.Capital),ACentimos(p.Interes),ACentimos(p.Costos),
                    Dia(p.Fecha),Dia(p.Vencimiento),p.Cuotas,p.Motivo,id,p.Version);
                u.Auditoria("Prestamo",p);
                if (original!=p.IdCuenta) u.Saldo(original);
            }
            u.Saldo(p.IdCuenta);
            return id;
        });

        public void Retirar(int titular, RegistroPlan valor) => Ejecutar(titular,u =>
        {
            PlanValidator.Motivo(valor.Motivo);
            if (valor is Presupuesto)
            {
                u.Escribir(@"INSERT INTO RevisionPlan(id_usuario,entidad,registro,version,accion,motivo,anterior)
                    SELECT @u,'Presupuesto',id_presupuesto,version+1,'ELIMINAR',@p2,json_object('id_presupuesto',id_presupuesto,
                        'id_usuario',id_usuario,
                        'id_categoria',id_categoria,
                        'periodo',periodo,
                        'limite_centimos',limite_centimos,
                        'version',version)
                    FROM Presupuesto WHERE id_presupuesto=@p0 AND version=@p1 AND id_usuario=@u",
                    valor.Id,valor.Version,valor.Motivo);
                u.Escribir("DELETE FROM Presupuesto WHERE id_presupuesto=@p0 AND version=@p1 AND id_usuario=@u",valor.Id,valor.Version);
            }
            else if (valor is Suscripcion)
            {
                if (u.Numero("SELECT count(*) FROM RegistroServicio WHERE id_suscripcion=@p0",valor.Id)!=0)
                    throw new InvalidOperationException("Elimina antes los pagos desde el más reciente o cancela el servicio para conservarlos.");
                u.Escribir(@"INSERT INTO RevisionPlan(id_usuario,entidad,registro,version,accion,motivo,anterior)
                    SELECT @u,'Suscripcion',id_suscripcion,version+1,'ELIMINAR',@p2,json_object('id_suscripcion',id_suscripcion,
                        'id_usuario',id_usuario,
                        'id_categoria',id_categoria,
                        'nombre',nombre,
                        'precio_centimos',precio_centimos,
                        'frecuencia',frecuencia,
                        'fecha_inicio',fecha_inicio,
                        'proximo_vencimiento',proximo_vencimiento,
                        'descripcion',descripcion,
                        'estado',estado,
                        'ancla',ancla,
                        'version',version)
                    FROM Suscripcion WHERE id_suscripcion=@p0 AND version=@p1 AND id_usuario=@u",
                    valor.Id,valor.Version,valor.Motivo);
                u.Escribir(@"DELETE FROM Suscripcion WHERE id_suscripcion=@p0 AND version=@p1 AND id_usuario=@u
                    AND NOT EXISTS(SELECT 1 FROM RegistroServicio WHERE id_suscripcion=@p0)",valor.Id,valor.Version);
            }
            else if (valor is Prestamo prestamo)
            {
                u.ExigirPagosVigentes(prestamo.Id,prestamo.RevisionPagos);
                long cuenta=u.Numero("SELECT id_cuenta FROM Prestamo WHERE id_prestamo=@p0 AND id_usuario=@u",valor.Id);
                ValidarCuenta(u.Db,u.Tx,titular,cuenta,Dia(DateTime.Today),true);
                u.Escribir(@"UPDATE Prestamo SET anulado=1,version=version+1,motivo=@p0 WHERE id_usuario=@u
                    AND id_prestamo=@p1 AND version=@p2 AND anulado=0",valor.Motivo,valor.Id,valor.Version);
                u.Saldo(cuenta);
            }
            else throw Conflicto();
            u.Auditoria(valor.GetType().Name,valor);
            return valor.Id;
        });

        public string Historial(int titular, RegistroPlan valor) => Ejecutar(titular,u =>
        {
            var lineas=new List<string>();
            string tabla=valor is Pago p ? (p.Servicio ? "RegistroServicio" : "PagoPrestamo") : valor.GetType().Name;
            u.Filas(@"SELECT fecha_utc,accion,motivo,"+RectificacionFinanciera.Antes+","+RectificacionFinanciera.Despues+@" FROM RevisionPlan
                WHERE id_usuario=@u AND entidad=@p0 AND registro=@p1 ORDER BY version",
                r=>lineas.Add($"{r[0]} UTC · {r[1]} · {r[2]}\r\n{r[3]} → {r[4]}"),tabla,valor.Id);
            if (tabla=="RegistroServicio")
                u.Filas(@"SELECT a.fecha_utc,a.motivo,"+RectificacionFinanciera.Antes+","+RectificacionFinanciera.Despues+@" FROM AuditoriaFinanciera a JOIN RegistroServicio s
                    ON s.id_movimiento=a.id_movimiento WHERE a.id_usuario=@u AND s.id_pago_suscripcion=@p0 ORDER BY a.version",
                    r=>lineas.Add($"{r[0]} UTC · {r[1]}\r\n{r[2]} → {r[3]}"),valor.Id);
            return string.Join("\r\n\r\n",lineas);
        },true);
    }
}

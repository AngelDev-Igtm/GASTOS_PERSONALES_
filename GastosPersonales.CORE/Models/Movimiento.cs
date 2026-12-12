using System;

namespace GastosPersonales.CORE.Models
{
    public class Movimiento
    {
        public string MetodoHistorico { get; private set; }
        public long Version { get; private set; }
        public bool Anulada { get; private set; }
        public bool Vinculado { get; private set; }
        public long IdMovimiento { get; private set; }
        public int IdUsuario { get; private set; }
        public long IdCuenta { get; private set; }
        public long IdCategoria {  get; private set; }
        public long IdMetodo { get; private set; }
        public string Tipo { get; private set; }
        public decimal Monto { get; private set; }
        public DateTime Fecha { get; private set; }
        public string Descripcion { get; private set; }
        public DateTime FechaRegistro { get; private set; } = DateTime.UtcNow;
        public DateTime? FechaModificacion { get; private set; }
        public Movimiento(int idUsuario, long idCuenta, long idCategoria, long idMetodo, string tipo, decimal monto, DateTime fecha, string descripcion)
        {
            IdUsuario = idUsuario;
            IdCuenta = idCuenta;
            IdMetodo = idMetodo;
            Tipo = tipo;
            Monto = monto;
            Fecha = fecha.Date;
            Descripcion = descripcion;
            IdCategoria = idCategoria;
        }
        public Movimiento(long idMovimiento, int idUsuario,long idCuenta, long idCategoria, long idMetodo, string tipo, decimal monto, DateTime fecha, string descripcion, DateTime fechaRegistro, DateTime? fechaModificacion,
            long version = 0, bool anulada = false, bool vinculado = false, string metodoHistorico = null) : this(idUsuario, idCuenta, idCategoria, idMetodo, tipo, monto, fecha, descripcion)
        {
            MetodoHistorico = metodoHistorico;
            Version = version;
            Anulada = anulada;
            Vinculado = vinculado;
            IdMovimiento = idMovimiento;
            IdUsuario = idUsuario;
            IdCuenta= idCuenta;
            IdCategoria = idCategoria;
            IdMetodo= idMetodo;
            Tipo= tipo;
            Monto= monto;
            Fecha= fecha.Date;
            Descripcion= descripcion;
            FechaRegistro= fechaRegistro;
            FechaModificacion = fechaModificacion;
        }
    }
}

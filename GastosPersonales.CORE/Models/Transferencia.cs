using System;

namespace GastosPersonales.CORE.Models
{
    public class Transferencia
    {
        public long Version { get; private set; }
        public bool Anulada { get; private set; }
        public long IdTransferencia { get; private set; }
        public long IdCuentaOrigen { get; private set; }
        public long IdCuentaDestino { get; private set; }
        public decimal Monto { get; private set; }
        public DateTime Fecha { get; private set; }
        public string Descripcion { get; private set; }

        public Transferencia(long idCuentaOrigen, long idCuentaDestino, decimal monto, DateTime fecha, string descripcion)
        {
            IdCuentaOrigen = idCuentaOrigen;
            IdCuentaDestino = idCuentaDestino;
            Monto = monto;
            Fecha = fecha.Date;
            Descripcion = descripcion;
        }

        public Transferencia(long idTransferencia, long idCuentaOrigen, long idCuentaDestino, decimal monto, DateTime fecha, string descripcion,
            long version = 0, bool anulada = false) : this(idCuentaOrigen, idCuentaDestino, monto, fecha, descripcion)
        {
            Version = version;
            Anulada = anulada;
            IdTransferencia = idTransferencia;
        }
    }
}

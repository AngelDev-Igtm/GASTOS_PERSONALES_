using System;
using System.ComponentModel;
using System.Globalization;

namespace GastosPersonales.CORE.Models
{
    public abstract class RegistroPlan
    {
        public RegistroPlan Copia() => (RegistroPlan)MemberwiseClone();
        public long Id { get; set; }
        [Browsable(false)] public long Version { get; set; }
        [Browsable(false)] public string Motivo { get; set; }
    }

    public sealed class Presupuesto : RegistroPlan
    {
        [Browsable(false)] public long IdCategoria { get; set; }
        public string Categoria { get; set; }
        public string Periodo { get; set; }
        public decimal Limite { get; set; }
        public decimal Consumido { get; set; }
        public decimal Disponible => Limite - Consumido;
        public decimal Porcentaje => Limite > 0 ? 100m * Consumido / Limite : 0;
        public string Estado => Consumido > Limite ? "Excedido" : Consumido == Limite ? "Agotado"
            : Consumido >= Limite * 0.8m ? "Advertencia" : "Normal";
    }

    public sealed class Suscripcion : RegistroPlan
    {
        public string Nombre { get; set; }
        [Browsable(false)] public long IdCategoria { get; set; }
        public string Categoria { get; set; }
        public decimal? Precio { get; set; }
        public string Frecuencia { get; set; }
        public DateTime? Vencimiento { get; set; }
        public string Estado { get; set; }
        public int Pagos { get; set; }
        [Browsable(false)] public string UltimoPeriodoVigente { get; set; }
        public bool RequiereFecha => !Vencimiento.HasValue || string.CompareOrdinal(
            Vencimiento.Value.ToString("yyyy-MM", CultureInfo.InvariantCulture), UltimoPeriodoVigente) <= 0;

        public static DateTime Siguiente(DateTime vencimiento, string frecuencia, int diaAncla)
        {
            int meses = frecuencia == "MENSUAL" ? 1 : frecuencia == "TRIMESTRAL" ? 3 :
                frecuencia == "ANUAL" ? 12 : throw new ArgumentException("Frecuencia desconocida.");
            var mes = vencimiento.AddMonths(meses);
            return new DateTime(mes.Year, mes.Month, Math.Min(diaAncla, DateTime.DaysInMonth(mes.Year, mes.Month)));
        }
    }

    public sealed class Prestamo : RegistroPlan
    {
        public string Entidad { get; set; }
        [Browsable(false)] public long IdCuenta { get; set; }
        public string Cuenta { get; set; }
        public decimal Capital { get; set; }
        public decimal Interes { get; set; }
        public decimal Costos { get; set; }
        public DateTime Fecha { get; set; }
        public DateTime? Vencimiento { get; set; }
        public long Cuotas { get; set; }
        public decimal CapitalPendiente { get; set; }
        public decimal InteresPendiente { get; set; }
        public decimal CostosPendientes { get; set; }
        public decimal Deuda => CapitalPendiente + InteresPendiente + CostosPendientes;
        public bool Anulado { get; set; }
        public string Estado => Anulado ? "Anulado" : Deuda == 0 ? "Liquidado" : "Pendiente";
        [Browsable(false)] public long RevisionPagos { get; set; }
        [Browsable(false)] public bool ConHistorial => RevisionPagos > 0;
    }

    public sealed class Pago : RegistroPlan
    {
        // Conservar el estado que leyó el titular al abrir el editor.
        public Pago(RegistroPlan contrato)
        {
            if (contrato is Suscripcion servicio)
            {
                Servicio = true;
                Nombre = servicio.Nombre;
            }
            else if (contrato is Prestamo prestamo)
            {
                Nombre = prestamo.Entidad;
                RevisionPagos = prestamo.RevisionPagos;
            }
            else throw new ArgumentException("Selecciona una suscripción o un préstamo.");

            Contrato = contrato.Id;
            VersionContrato = contrato.Version;
        }

        [Browsable(false)] public long VersionContrato { get; }
        [Browsable(false)] public long RevisionPagos { get; }
        [Browsable(false)] public bool Servicio { get; }
        public long Contrato { get; }
        public string Nombre { get; }
        [Browsable(false)] public long IdCuenta { get; set; }
        [Browsable(false)] public long IdMetodo { get; set; }
        [Browsable(false)] public long IdCategoria { get; set; }
        public string Cuenta { get; set; }
        public string Metodo { get; set; }
        public DateTime Fecha { get; set; }
        public string Periodo { get; set; }
        public decimal Importe { get; set; }
        public decimal Interes { get; set; }
        public decimal Costos { get; set; }
        public decimal Total => Importe + Interes + Costos;
        public bool Anulado { get; set; }
        public string Observacion { get; set; }
    }

    public sealed class Partida
    {
        public long Id { get; set; }
        public DateTime Fecha { get; set; }
        public string Tipo { get; set; }
        public string Cuenta { get; set; }
        public string Destino { get; set; }
        public string Categoria { get; set; }
        public decimal Importe { get; set; }
        public string Concepto { get; set; }
        public bool Anulada { get; set; }
        [Browsable(false)] public long IdCuenta { get; set; }
        [Browsable(false)] public long IdDestino { get; set; }
        [Browsable(false)] public long IdCategoria { get; set; }
        [Browsable(false)] public string Periodo => Fecha.ToString("yyyy-MM", CultureInfo.InvariantCulture);
    }
}

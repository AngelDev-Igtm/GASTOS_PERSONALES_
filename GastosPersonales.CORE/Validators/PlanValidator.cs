using System;
using System.Globalization;
using GastosPersonales.CORE.Helpers;
using GastosPersonales.CORE.Models;

namespace GastosPersonales.CORE.Validators
{
    public static class PlanValidator
    {
        public static void Periodo(string valor)
        {
            if (!DateTime.TryParseExact(valor + "-01", "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out _))
                throw new ArgumentException("Indica un período válido en formato AAAA-MM.");
        }

        public static void Motivo(string texto)
        {
            if (string.IsNullOrWhiteSpace(texto) || texto.Trim().Length > 250 || texto.Contains("\0"))
                throw new ArgumentException("Escribe un motivo de hasta 250 caracteres.");
        }

        private static void Positivo(decimal valor)
        {
            if (ConversorMonetario.ACentimos(valor) <= 0) throw new ArgumentException("El importe debe ser positivo.");
        }

        private static void Nombre(string texto)
        {
            if (string.IsNullOrWhiteSpace(texto) || texto.Trim().Length > 100 || texto.Contains("\0"))
                throw new ArgumentException("El nombre debe tener entre 1 y 100 caracteres.");
        }

        private static void Componentes(decimal capital, decimal interes, decimal otros)
        {
            if (ConversorMonetario.ACentimos(capital) < 0 || ConversorMonetario.ACentimos(interes) < 0 ||
                ConversorMonetario.ACentimos(otros) < 0) throw new ArgumentException("Los componentes no admiten importes negativos.");
            Positivo(capital + interes + otros);
        }

        public static void Validar(RegistroPlan valor)
        {
            if (valor == null || valor.Id < 0 || valor.Version < 0) throw new ArgumentException("Registro inválido.");
            if (valor.Id > 0) Motivo(valor.Motivo);
            if (valor is Presupuesto b)
            {
                Periodo(b.Periodo);
                Positivo(b.Limite);
            }
            else if (valor is Suscripcion s)
            {
                Nombre(s.Nombre);
                if (s.Precio.HasValue) Positivo(s.Precio.Value);
                if (!s.Vencimiento.HasValue) throw new ArgumentException("Indica el próximo vencimiento.");
                Suscripcion.Siguiente(s.Vencimiento.Value, s.Frecuencia, s.Vencimiento.Value.Day);
            }
            else if (valor is Prestamo p)
            {
                Nombre(p.Entidad);
                Positivo(p.Capital);
                Componentes(p.Capital, p.Interes, p.Costos);
                if (p.Cuotas < 1 || p.Fecha.Date > DateTime.Today || p.Vencimiento?.Date < p.Fecha.Date)
                    throw new ArgumentException("Revisa las cuotas, el desembolso y el vencimiento.");
            }
            else if (valor is Pago pago)
            {
                if (pago.Servicio)
                {
                    Periodo(pago.Periodo);
                    if (pago.Interes != 0 || pago.Costos != 0) throw new ArgumentException("El servicio tiene un solo importe.");
                }
                Componentes(pago.Importe,pago.Interes,pago.Costos);
                if (pago.Fecha.Date > DateTime.Today) throw new ArgumentException("La fecha no puede ser futura.");
            }
        }
    }
}

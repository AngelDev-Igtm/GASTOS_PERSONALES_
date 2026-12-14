using System;
using System.Globalization;

namespace GastosPersonales.CORE.Helpers
{
    public static class ConversorMonetario
    {
        public static decimal LeerSoles(string texto)
        {
            var entrada = (texto ?? "").Trim().Replace(',', '.');
            int punto = entrada.IndexOf('.');
            if (entrada.Contains("\0") || (punto >= 0 && entrada.Length - punto > 3) ||
                !decimal.TryParse(entrada, NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint,
                    CultureInfo.InvariantCulture, out decimal valor))
                throw new ArgumentException("Introduce soles con punto o coma, hasta dos decimales y sin separador de miles.");

            ACentimos(valor);
            return valor;
        }

        public static long ACentimos(decimal soles)
        {
            if (decimal.Round(soles, 2) != soles)
            {
                throw new ArgumentException("El importe no puede tener fracciones de céntimo.", nameof(soles));
            }

            if (soles > long.MaxValue / 100m || soles < long.MinValue / 100m)
            {
                throw new OverflowException("El importe supera el rango permitido.");
            }

            return (long)(soles * 100m);
        }

        public static decimal ASoles(long centimos)
        {
            return centimos / 100m;
        }
    }
}

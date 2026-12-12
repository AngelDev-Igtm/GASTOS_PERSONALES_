using System;

namespace GastosPersonales.CORE.Helpers
{
    public static class ConversorMonetario
    {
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
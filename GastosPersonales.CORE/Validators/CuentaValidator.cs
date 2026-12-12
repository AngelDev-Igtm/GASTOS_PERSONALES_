using System;
using GastosPersonales.CORE.Models;
using GastosPersonales.CORE.Helpers;

namespace GastosPersonales.CORE.Validators
{
    public static class CuentaValidator
    {
        public static void Validar(Cuenta valor)
        {
            if (valor == null) throw new ArgumentNullException(nameof(valor));
            CuentaValidator.ValidarNombre(valor.Nombre);
            if (valor.Tipo != "EFECTIVO" && valor.Tipo != "BANCARIA" && valor.Tipo != "BILLETERA")
                throw new ArgumentException("Tipo de cuenta inválido.");
            if (valor.FechaApertura > DateTime.Today) throw new ArgumentException("Apertura futura.");
            if (ConversorMonetario.ACentimos(valor.SaldoInicial) < 0)
                throw new ArgumentException("El saldo inicial debe ser no negativo.");
        }

        internal static void ValidarNombre(string nombre)
        {
            if (string.IsNullOrWhiteSpace(nombre) || nombre.Trim().Length > 80 || nombre.Contains("\0"))
                throw new ArgumentException("Nombre obligatorio de hasta 80 caracteres.");
        }
    }
}

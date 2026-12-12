using System;
using GastosPersonales.CORE.Models;
using GastosPersonales.CORE.Helpers;

namespace GastosPersonales.CORE.Validators
{
    public static class TransferenciaValidator
    {
        public static string ValidarCambio(long id, long version, string motivo)
        {
            return MovimientoValidator.ValidarCambio(id, version, motivo);
        }

        public static void Validar(Transferencia valor)
        {
            if (valor == null) throw new ArgumentNullException(nameof(valor));
            if (valor.Fecha > DateTime.Today) throw new ArgumentException("Fecha futura.");
            if (ConversorMonetario.ACentimos(valor.Monto) <= 0)
                throw new ArgumentException("El importe debe ser positivo.");
            if (valor.IdCuentaOrigen <= 0 || valor.IdCuentaDestino <= 0 || valor.IdCuentaOrigen == valor.IdCuentaDestino)
                throw new ArgumentException("Selecciona dos cuentas distintas.");
        }
    }
}

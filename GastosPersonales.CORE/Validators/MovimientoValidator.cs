using System;
using GastosPersonales.CORE.Models;
using GastosPersonales.CORE.Helpers;

namespace GastosPersonales.CORE.Validators
{
    public static class MovimientoValidator
    {
        public static string ValidarCambio(long id, long version, string motivo)
        {
            if (id <= 0 || version < 0) throw new ArgumentException("Operación o versión inválida.");
            if (string.IsNullOrWhiteSpace(motivo) || motivo.Trim().Length > 250 || motivo.Contains("\0"))
                throw new ArgumentException("Indica un motivo de hasta 250 caracteres.");
            return motivo.Trim();
        }

        public static void Validar(Movimiento valor)
        {
            if (valor == null) throw new ArgumentNullException(nameof(valor));
            if (valor.Fecha > DateTime.Today) throw new ArgumentException("Fecha futura.");
            if (ConversorMonetario.ACentimos(valor.Monto) <= 0)
                throw new ArgumentException("El importe debe ser positivo.");
            if (valor.Tipo != "INGRESO" && valor.Tipo != "GASTO")
                throw new ArgumentException("Selecciona ingreso o gasto.");
            if (valor.IdCuenta <= 0 || valor.IdCategoria <= 0 || valor.IdMetodo <= 0)
                throw new ArgumentException("Selecciona cuenta, categoría y método.");
            if (string.IsNullOrWhiteSpace(valor.Descripcion) || valor.Descripcion.Trim().Length > 250 || valor.Descripcion.Contains("\0"))
                throw new ArgumentException("Descripción obligatoria de hasta 250 caracteres.");
        }
    }
}

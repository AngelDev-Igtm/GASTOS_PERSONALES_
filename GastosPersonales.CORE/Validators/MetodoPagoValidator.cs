using System;
using GastosPersonales.CORE.Models;

namespace GastosPersonales.CORE.Validators
{
    public static class MetodoPagoValidator
    {
        public static void Validar(MetodoPago valor)
        {
            if (valor == null) throw new ArgumentNullException(nameof(valor));
            CuentaValidator.ValidarNombre(valor.Nombre);

        }
    }
}

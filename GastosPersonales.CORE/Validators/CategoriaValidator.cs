using System;
using GastosPersonales.CORE.Models;

namespace GastosPersonales.CORE.Validators
{
    public static class CategoriaValidator
    {
        public static void Validar(Categoria valor)
        {
            if (valor == null) throw new ArgumentNullException(nameof(valor));
            CuentaValidator.ValidarNombre(valor.Nombre);
            if (valor.Tipo != "INGRESO" && valor.Tipo != "GASTO")
                throw new ArgumentException("Selecciona ingreso o gasto.");
        }
    }
}

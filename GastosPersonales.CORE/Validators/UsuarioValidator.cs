using System;

namespace GastosPersonales.CORE.Validators
{
    public static class UsuarioValidator
    {
        public static void ValidarNombre(string nombre)
        {
            if (string.IsNullOrWhiteSpace(nombre))
            {
                throw new ArgumentException("El nombre de usuario es obligatorio.");
            }

            nombre = nombre.Trim();
            if (nombre.Length < 3 || nombre.Length > 50)
                throw new ArgumentException("El usuario debe tener entre 3 y 50 caracteres.");
            if (!TieneFormatoDeNombre(nombre))
                throw new ArgumentException("El nombre contiene caracteres no válidos.");
        }

        internal static bool TieneFormatoDeNombre(string nombre)
        {
            if (string.IsNullOrEmpty(nombre) || nombre.Length > 50) return false;
            int caracteres = 0;
            for (int i = 0; i < nombre.Length; i++)
            {
                if (char.IsControl(nombre[i])) return false;
                if (char.IsSurrogate(nombre[i]))
                {
                    if (!char.IsSurrogatePair(nombre, i)) return false;
                    i++;
                }
                caracteres++;
            }
            return caracteres >= 3;
        }

        public static void ValidarPassword(string password)
        {
            if (string.IsNullOrWhiteSpace(password))
            {
                throw new ArgumentException("La contraseña es obligatoria.");
            }

            if (password.Length < 15 || password.Length > 128)
            {
                throw new ArgumentException("La contraseña debe tener una longitud de 15 a 128.");
            }
        }

        public static void ValidarConfirmacion(string password, string confirmacion)
        {
            if (!string.Equals(password, confirmacion,StringComparison.Ordinal))
            {
                throw new ArgumentException("Las contraseñas no coinciden.");
            }
        }
    }
}

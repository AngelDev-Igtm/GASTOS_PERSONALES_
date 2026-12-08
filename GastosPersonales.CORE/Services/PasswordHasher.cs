using System;
using System.Security.Cryptography;
using GastosPersonales.CORE.Interfaces;

namespace GastosPersonales.CORE.Services
{
    public class PasswordHasher : IPasswordHasher
    {
        private const int Iteraciones = 600000;
        private const int MinIteracionesAdmitidas = 600000;
        private const int MaxIteraciones = 2000000;
        private const int TamSalt = 16;
        private const int TamHash = 32;

        public void CrearHash(string password,out string hash,out string salt,out int iteraciones)
        {
            if (string.IsNullOrEmpty(password))
                throw new ArgumentException("La contraseña es obligatoria.",nameof(password));

            byte[] saltBytes = new byte[TamSalt];

            using (RandomNumberGenerator rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(saltBytes);
            }

            using (var pbkdf2 = new Rfc2898DeriveBytes(password,saltBytes,Iteraciones,HashAlgorithmName.SHA256))
            {
                byte[] hashBytes = pbkdf2.GetBytes(TamHash);
                hash = Convert.ToBase64String(hashBytes);
                salt = Convert.ToBase64String(saltBytes);
                iteraciones = Iteraciones;
            }
        }

        public bool Verificar(string password,string hash,string salt,int iteraciones)
        {
            if (string.IsNullOrEmpty(password) || string.IsNullOrEmpty(hash) || string.IsNullOrEmpty(salt) || iteraciones < MinIteracionesAdmitidas || iteraciones > MaxIteraciones)
            {
                return false;
            }

            if (hash.Length != 44 || salt.Length != 24) return false;

            try
            {
                byte[] saltBytes = Convert.FromBase64String(salt);

                byte[] hashOriginal = Convert.FromBase64String(hash);

                if (saltBytes.Length != TamSalt || hashOriginal.Length != TamHash)
                {
                    return false;
                }

                using (var pbkdf2 = new Rfc2898DeriveBytes(password,saltBytes,iteraciones,HashAlgorithmName.SHA256))
                {
                    byte[] hashNuevo = pbkdf2.GetBytes(TamHash);

                    int diferencia = 0;

                    for (int i = 0; i < TamHash; i++)
                    {
                        diferencia |= hashOriginal[i] ^ hashNuevo[i];
                    }

                    return diferencia == 0;
                }
            }
            catch (FormatException)
            {
                return false;
            }
        }
    }
}

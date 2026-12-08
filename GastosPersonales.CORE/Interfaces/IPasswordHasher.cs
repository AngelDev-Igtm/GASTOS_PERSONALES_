namespace GastosPersonales.CORE.Interfaces
{
    public interface IPasswordHasher
    {
        void CrearHash(
            string password,
            out string hash,
            out string salt,
            out int iteraciones);

        bool Verificar(
            string password,
            string hash,
            string salt,
            int iteraciones);
    }
}
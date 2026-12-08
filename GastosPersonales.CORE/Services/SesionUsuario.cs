using System;

namespace GastosPersonales.CORE.Services
{
    public sealed class SesionUsuario
    {
        public int IdUsuario { get; }
        public string NombreUsuario { get; }
        public DateTime FechaInicio { get; }

        internal SesionUsuario(int idUsuario, string nombreUsuario)
        {
            IdUsuario = idUsuario;
            NombreUsuario = nombreUsuario;
            FechaInicio = DateTime.UtcNow;
        }
    }
}
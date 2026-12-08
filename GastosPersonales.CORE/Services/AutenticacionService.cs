using System;
using GastosPersonales.CORE.Models;
using GastosPersonales.CORE.Interfaces;
using GastosPersonales.CORE.Validators;

namespace GastosPersonales.CORE.Services
{
    public class AutenticacionService
    {
        private readonly IUsuarioRepository _repositorio;
        private readonly IPasswordHasher _passwordHasher;

        public SesionUsuario SesionActual { get; private set; }

        public bool SesionActiva
        {
            get { return SesionActual != null; }
        }

        public AutenticacionService(IUsuarioRepository repositorio,IPasswordHasher passwordHasher)
        {
            _repositorio = repositorio?? throw new ArgumentNullException(nameof(repositorio));

            _passwordHasher = passwordHasher ?? throw new ArgumentNullException(nameof(passwordHasher));
        }

        public bool ExisteUsuario()
        {
            return _repositorio.ExisteUsuario();
        }

        public void Registrar(string nombre,string password,string confirmacion)
        {
            UsuarioValidator.ValidarNombre(nombre);
            UsuarioValidator.ValidarPassword(password);
            UsuarioValidator.ValidarConfirmacion(password, confirmacion);

            if (_repositorio.ExisteUsuario())
            {
                throw new InvalidOperationException("Ya existe un usuario registrado.");
            }

            string hash;
            string salt;
            int iteraciones;

            _passwordHasher.CrearHash(password,out hash,out salt,out iteraciones);

            Usuario usuario = new Usuario(nombre.Trim(),hash,salt,iteraciones);

            _repositorio.Registrar(usuario);
        }

        public bool IniciarSesion(string nombre, string password)
        {
            SesionActual = null;

            nombre = nombre?.Trim();
            if (!UsuarioValidator.TieneFormatoDeNombre(nombre) || string.IsNullOrEmpty(password) || password.Length > 128)
            {
                return false;
            }

            Usuario usuario = _repositorio.BuscarPorNombre(nombre);

            if (usuario == null || !usuario.estado)
            {
                return false;
            }

            bool passwordCorrecto = _passwordHasher.Verificar(password,usuario.password_hash,usuario.password_salt,usuario.iteraciones);

            if (!passwordCorrecto)
            {
                return false;
            }

            SesionActual = new SesionUsuario(usuario.id_usuario,usuario.nombre_usuario);

            return true;
        }

        public void CerrarSesion()
        {
            SesionActual = null;
        }
    }
}

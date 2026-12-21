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

        private Usuario Verificado(string actual)
        {
            var sesion = SesionActual ?? throw new InvalidOperationException("Inicia sesión para continuar.");
            var usuario = _repositorio.BuscarPorNombre(sesion.NombreUsuario);
            if (usuario == null || !usuario.estado || string.IsNullOrEmpty(actual) || actual.Length > 128 ||
                !_passwordHasher.Verificar(actual, usuario.password_hash, usuario.password_salt, usuario.iteraciones))
                throw new InvalidOperationException("No se pudo verificar la contraseña actual.");
            if (SesionActual != sesion) throw new InvalidOperationException("La sesión cambió.");
            return usuario;
        }

        public void CambiarPassword(string actual, string nueva, string confirmacion)
        {
            var usuario = Verificado(actual);
            UsuarioValidator.ValidarPassword(nueva);
            UsuarioValidator.ValidarConfirmacion(nueva, confirmacion);
            if (nueva == actual) throw new ArgumentException("Elige una contraseña diferente de la actual.");
            if (!(_repositorio is IActualizacionCredenciales cambios))
                throw new InvalidOperationException("El almacenamiento no admite cambiar la contraseña.");
            _passwordHasher.CrearHash(nueva, out string hash, out string salt, out int iteraciones);
            cambios.Cambiar(usuario, new Usuario(usuario.nombre_usuario, hash, salt, iteraciones));
            CerrarSesion();
        }

        public void CerrarSesion()
        {
            SesionActual = null;
        }
    }
}

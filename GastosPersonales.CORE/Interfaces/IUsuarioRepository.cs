using GastosPersonales.CORE.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GastosPersonales.CORE.Interfaces
{
    public interface IActualizacionCredenciales
    {
        void Cambiar(Usuario vigente, Usuario nuevo);
    }

    public interface IUsuarioRepository
    {
        void Registrar(Usuario usuario);
        bool ExisteUsuario ();
        Usuario BuscarPorNombre(string nombre);
    }
}

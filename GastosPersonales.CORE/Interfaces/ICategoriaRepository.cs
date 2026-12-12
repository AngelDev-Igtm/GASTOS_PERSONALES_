using GastosPersonales.CORE.Models;
using System.Collections.Generic;

namespace GastosPersonales.CORE.Interfaces
{
    public interface ICategoriaRepository
    {
        long Registrar(Categoria categoria);
        List<Categoria> Listar();
        List<Categoria> ListarPorTipo(string tipo);
        Categoria BuscarPorId(long idCategoria);
        bool ExisteNombre(string nombre, string tipo);
        void Actualizar(Categoria categoria);
        void Desactivar(int usuario, long id, string revision);
        void Reactivar(int usuario, long id, string revision);
        void Eliminar(int usuario, long id, string revision);
        List<string> Historial(int usuario, long id);
    }
}

using GastosPersonales.CORE.Models;
using System.Collections.Generic;


namespace GastosPersonales.CORE.Interfaces
{
    public interface IMetodoPagoRepository
    {
        long Registrar(MetodoPago metodoPago);
        List<MetodoPago> Listar();
        MetodoPago BuscarPorId(long idMetodo);
        bool ExisteNombre(string nombre);
        void Actualizar(MetodoPago metodoPago);
        void Desactivar(int usuario, long id, string revision);
        void Reactivar(int usuario, long id, string revision);
        void Eliminar(int usuario, long id, string revision);
        List<string> Historial(int usuario, long id);

    }
}

using System.Collections.Generic;
using GastosPersonales.CORE.Models;

namespace GastosPersonales.CORE.Interfaces
{
    public interface ICuentaRepository
    {
        long Registrar(Cuenta cuenta);
        List<Cuenta> Listar(int idUsuario);
        Cuenta BuscarPorId(int idUsuario, long idCuenta);
        bool ExisteNombre(int idUsuario, string nombre);
        void Actualizar(Cuenta cuenta);
        void Desactivar(int usuario, long id, string revision);
        void Reactivar(int usuario, long id, string revision);
        void Eliminar(int usuario, long id, string revision);
        List<string> Historial(int usuario, long id);
        decimal ObtenerSaldo(int idUsuario, long idCuenta);
    }
}

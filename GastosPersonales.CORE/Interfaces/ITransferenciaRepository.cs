using GastosPersonales.CORE.Models;
using System.Collections.Generic;

namespace GastosPersonales.CORE.Interfaces
{
    public interface ITransferenciaRepository
    {
        void Rectificar(int usuario, long id, long version, Transferencia nuevo, string motivo);
        void Eliminar(int usuario, long id, long version, string motivo);
        void Anular(int usuario, long id, long version, string motivo);
        List<string> Historial(int usuario, long id);
        long Registrar(int idUsuario, Transferencia transferencia);
        List<Transferencia> Listar(int idUsuario);
        Transferencia BuscarPorId(int idUsuario, long idTransferencia);
        List<Transferencia> ListarPorCuenta(int idUsuario, long idCuenta);
    }
}

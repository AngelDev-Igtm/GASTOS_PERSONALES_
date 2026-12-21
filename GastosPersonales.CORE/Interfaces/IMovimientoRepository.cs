using GastosPersonales.CORE.Models;
using System.Collections.Generic;
using System;

namespace GastosPersonales.CORE.Interfaces
{
    public interface IMovimientoRepository
    {
        void Rectificar(int usuario, long id, long version, Movimiento nuevo, string motivo);
        void Eliminar(int usuario, long id, long version, string motivo);
        void Anular(int usuario, long id, long version, string motivo);
        List<string> Historial(int usuario, long id);
        long Registrar(Movimiento movimiento);
        List<Movimiento> Listar(int idUsuario);
        Movimiento BuscarPorId(int idUsuario, long idMovimiento);
        List<Movimiento> ListarPorCuenta(int idUsuario, long idCuenta);
        List<Movimiento> ListarPorFecha(int idUsuario, DateTime desde, DateTime hasta);
    }
}

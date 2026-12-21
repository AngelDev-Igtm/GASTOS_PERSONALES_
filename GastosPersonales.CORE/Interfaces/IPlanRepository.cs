using GastosPersonales.CORE.Models;

namespace GastosPersonales.CORE.Interfaces
{
    public interface IPlanRepository
    {
        InformeFinanciero Leer(int titular);
        long Guardar(int titular, Presupuesto valor);
        long Guardar(int titular, Suscripcion valor);
        long Guardar(int titular, Prestamo valor);
        long Pagar(int titular, Pago pago, bool anular);
        void Eliminar(int titular, RegistroPlan valor);
        void Retirar(int titular, RegistroPlan valor);
        void CambiarEstado(int titular, Suscripcion valor, string estado);
        string Historial(int titular, RegistroPlan valor);
    }
}

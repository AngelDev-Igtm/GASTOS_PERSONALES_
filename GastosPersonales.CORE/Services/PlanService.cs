using System;
using System.Linq;
using GastosPersonales.CORE.Interfaces;
using GastosPersonales.CORE.Models;
using GastosPersonales.CORE.Validators;

namespace GastosPersonales.CORE.Services
{
    public sealed class PlanService
    {
        private readonly IPlanRepository repo;
        private readonly AutenticacionService acceso;
        private int Titular => acceso.SesionActual?.IdUsuario ?? throw new InvalidOperationException("Sesión cerrada.");

        public PlanService(IPlanRepository repo, AutenticacionService acceso)
        {
            this.repo = repo ?? throw new ArgumentNullException(nameof(repo));
            this.acceso = acceso ?? throw new ArgumentNullException(nameof(acceso));
        }

        public InformeFinanciero Leer() => repo.Leer(Titular);
        public Presupuesto BuscarPresupuesto(long id) => Leer().Presupuestos.Single(x => x.Id == id);
        public Prestamo BuscarPrestamo(long id) => Leer().Prestamos.Single(x => x.Id == id);
        public Suscripcion BuscarSuscripcion(long id) => Leer().Suscripciones.Single(x => x.Id == id);
        public string Historial(RegistroPlan valor) => repo.Historial(Titular, valor);

        public long Guardar(RegistroPlan valor)
        {
            PlanValidator.Validar(valor);
            if (valor is Presupuesto b) return repo.Guardar(Titular,b);
            if (valor is Suscripcion s) return repo.Guardar(Titular,s);
            if (valor is Prestamo p) return repo.Guardar(Titular,p);
            if (valor is Pago pago) return repo.Pagar(Titular,pago,false);
            throw new ArgumentException("Entidad desconocida.");
        }

        public void Eliminar(RegistroPlan valor)
        {
            if (valor == null || valor.Id <= 0) throw new ArgumentException("Selecciona un registro.");
            PlanValidator.Motivo(valor.Motivo);
            if (valor is Presupuesto || valor is Suscripcion) repo.Retirar(Titular,valor);
            else repo.Eliminar(Titular,valor);
        }

        public void Retirar(RegistroPlan valor)
        {
            if (valor == null || valor.Id <= 0) throw new ArgumentException("Selecciona un registro.");
            PlanValidator.Motivo(valor.Motivo);
            if (valor is Pago pago) repo.Pagar(Titular,pago,true);
            else repo.Retirar(Titular,valor);
        }

        public void CambiarEstado(Suscripcion valor, string estado)
        {
            PlanValidator.Motivo(valor.Motivo);
            repo.CambiarEstado(Titular,valor,estado);
        }
    }
}

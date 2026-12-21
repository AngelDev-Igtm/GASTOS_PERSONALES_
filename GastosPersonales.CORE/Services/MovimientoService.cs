using System;
using System.Collections.Generic;
using GastosPersonales.CORE.Interfaces;
using GastosPersonales.CORE.Models;
using GastosPersonales.CORE.Validators;

namespace GastosPersonales.CORE.Services
{
    public sealed class MovimientoService
    {
        private readonly IMovimientoRepository repo;
        private readonly AutenticacionService acceso;
        private int Titular => acceso.SesionActual?.IdUsuario ?? throw new InvalidOperationException("Sesión cerrada.");

        public MovimientoService(IMovimientoRepository repo, AutenticacionService acceso)
        {
            this.repo = repo ?? throw new ArgumentNullException(nameof(repo));
            this.acceso = acceso ?? throw new ArgumentNullException(nameof(acceso));
        }

        public List<Movimiento> Listar()
        {
            return repo.Listar(Titular);
        }

        public Movimiento Buscar(long id) =>
            repo.BuscarPorId(Titular, id) ?? throw new InvalidOperationException("Operación inexistente.");

        public List<string> Historial(long id) => repo.Historial(Titular, id);

        public void Rectificar(long id, long version, Movimiento nuevo, string motivo)
        {
            MovimientoValidator.Validar(nuevo);
            if (nuevo.IdUsuario != Titular) throw new InvalidOperationException("Titular incorrecto.");
            repo.Rectificar(Titular, id, version, nuevo, MovimientoValidator.ValidarCambio(id, version, motivo));
        }

        public void Eliminar(long id, long version, string motivo) =>
            repo.Eliminar(Titular, id, version, MovimientoValidator.ValidarCambio(id, version, motivo));

        public void Anular(long id, long version, string motivo) =>
            repo.Anular(Titular, id, version, MovimientoValidator.ValidarCambio(id, version, motivo));

        public long Registrar(Movimiento valor)
        {
            MovimientoValidator.Validar(valor);
            if (valor.IdUsuario != Titular) throw new InvalidOperationException("Titular incorrecto.");

            return repo.Registrar(valor);
        }

    }
}

using System;
using System.Collections.Generic;
using GastosPersonales.CORE.Interfaces;
using GastosPersonales.CORE.Models;
using GastosPersonales.CORE.Validators;

namespace GastosPersonales.CORE.Services
{
    public sealed class TransferenciaService
    {
        private readonly ITransferenciaRepository repo;
        private readonly AutenticacionService acceso;
        private int Titular => acceso.SesionActual?.IdUsuario ?? throw new InvalidOperationException("Sesión cerrada.");

        public TransferenciaService(ITransferenciaRepository repo, AutenticacionService acceso)
        {
            this.repo = repo ?? throw new ArgumentNullException(nameof(repo));
            this.acceso = acceso ?? throw new ArgumentNullException(nameof(acceso));
        }

        public List<Transferencia> Listar()
        {
            return repo.Listar(Titular);
        }

        public Transferencia Buscar(long id) =>
            repo.BuscarPorId(Titular, id) ?? throw new InvalidOperationException("Operación inexistente.");

        public List<string> Historial(long id) => repo.Historial(Titular, id);

        public void Rectificar(long id, long version, Transferencia nuevo, string motivo)
        {
            TransferenciaValidator.Validar(nuevo);
            repo.Rectificar(Titular, id, version, nuevo, TransferenciaValidator.ValidarCambio(id, version, motivo));
        }

        public void Eliminar(long id, long version, string motivo) =>
            repo.Eliminar(Titular, id, version, TransferenciaValidator.ValidarCambio(id, version, motivo));

        public void Anular(long id, long version, string motivo) =>
            repo.Anular(Titular, id, version, TransferenciaValidator.ValidarCambio(id, version, motivo));

        public long Registrar(Transferencia valor)
        {
            TransferenciaValidator.Validar(valor);


            return repo.Registrar(Titular, valor);
        }

    }
}

using System;
using System.Collections.Generic;
using GastosPersonales.CORE.Interfaces;
using GastosPersonales.CORE.Models;
using GastosPersonales.CORE.Validators;

namespace GastosPersonales.CORE.Services
{
    public sealed class MetodoPagoService
    {
        private readonly IMetodoPagoRepository repo;
        private readonly AutenticacionService acceso;
        private int Titular => acceso.SesionActual?.IdUsuario ?? throw new InvalidOperationException("Sesión cerrada.");

        public MetodoPagoService(IMetodoPagoRepository repo, AutenticacionService acceso)
        {
            this.repo = repo ?? throw new ArgumentNullException(nameof(repo));
            this.acceso = acceso ?? throw new ArgumentNullException(nameof(acceso));
        }

        public List<MetodoPago> Listar()
        {
            _ = Titular;
            return repo.Listar();
        }

        public long Registrar(MetodoPago valor)
        {
            MetodoPagoValidator.Validar(valor);
            _ = Titular;
            valor.Nombre = valor.Nombre.Trim();
            if (repo.ExisteNombre(valor.Nombre))
                throw new InvalidOperationException("El nombre ya existe.");
            return repo.Registrar(valor);
        }

        public void Actualizar(long id, string nombre, string descripcion,
            string revision = null)
        {
            _ = Titular;
            var actual = repo.BuscarPorId(id);
            if (actual == null || !actual.Estado) throw new InvalidOperationException("Registro inexistente o inactivo.");
            if (revision != null && revision != actual.Revision)
                throw new InvalidOperationException("Registro modificado. Actualiza el listado.");
            actual.Descripcion = descripcion;
            var anterior = actual.Nombre;
            actual.Nombre = nombre?.Trim();
            MetodoPagoValidator.Validar(actual);
            if (!string.Equals(anterior, actual.Nombre, StringComparison.OrdinalIgnoreCase)
                && repo.ExisteNombre(actual.Nombre))
                throw new InvalidOperationException("El nombre ya existe.");
            repo.Actualizar(actual);
        }

        public MetodoPago Buscar(long id)
        {
            _ = Titular;
            return repo.BuscarPorId(id) ?? throw new InvalidOperationException("Registro inexistente.");
        }

        public void Desactivar(long id, string revision = null) =>
            repo.Desactivar(Titular, id, revision ?? Buscar(id).Revision);

        public void Reactivar(long id, string revision) => repo.Reactivar(Titular, id, revision);
        public void Eliminar(long id, string revision) => repo.Eliminar(Titular, id, revision);
        public List<string> Historial(long id) => repo.Historial(Titular, id);

    }
}

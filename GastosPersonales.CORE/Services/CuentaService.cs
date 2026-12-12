using System;
using System.Collections.Generic;
using GastosPersonales.CORE.Interfaces;
using GastosPersonales.CORE.Models;
using GastosPersonales.CORE.Validators;

namespace GastosPersonales.CORE.Services
{
    public sealed class CuentaService
    {
        private readonly ICuentaRepository repo;
        private readonly AutenticacionService acceso;
        private int Titular => acceso.SesionActual?.IdUsuario ?? throw new InvalidOperationException("Sesión cerrada.");

        public CuentaService(ICuentaRepository repo, AutenticacionService acceso)
        {
            this.repo = repo ?? throw new ArgumentNullException(nameof(repo));
            this.acceso = acceso ?? throw new ArgumentNullException(nameof(acceso));
        }

        public List<Cuenta> Listar()
        {
            return repo.Listar(Titular);
        }

        public long Registrar(Cuenta valor)
        {
            CuentaValidator.Validar(valor);
            if (!valor.Estado) throw new ArgumentException("La cuenta nueva debe estar activa.");
            if (valor.IdUsuario != Titular) throw new InvalidOperationException("Titular incorrecto.");
            valor.Nombre = valor.Nombre.Trim();
            if (repo.ExisteNombre(Titular, valor.Nombre))
                throw new InvalidOperationException("El nombre ya existe.");
            return repo.Registrar(valor);
        }

        public void Actualizar(long id, string nombre, string descripcion, string tipo,
            string revision = null, decimal? saldo = null, DateTime? apertura = null)
        {
            var actual = repo.BuscarPorId(Titular, id);
            if (actual == null || !actual.Estado) throw new InvalidOperationException("Registro inexistente o inactivo.");
            if (revision != null && revision != actual.Revision)
                throw new InvalidOperationException("Registro modificado. Actualiza el listado.");
            if (saldo.HasValue || apertura.HasValue)
            {
                actual = new Cuenta(Titular, actual.Nombre, actual.Tipo, saldo ?? actual.SaldoInicial,
                    apertura ?? actual.FechaApertura, descripcion, id, true, actual.Revision, actual.ConHistorial);
            }
            actual.Descripcion = descripcion;
            actual.Tipo = tipo;
            var anterior = actual.Nombre;
            actual.Nombre = nombre?.Trim();
            CuentaValidator.Validar(actual);
            if (!string.Equals(anterior, actual.Nombre, StringComparison.OrdinalIgnoreCase)
                && repo.ExisteNombre(Titular, actual.Nombre))
                throw new InvalidOperationException("El nombre ya existe.");
            repo.Actualizar(actual);
        }

        public Cuenta Buscar(long id)
        {
            _ = Titular;
            return repo.BuscarPorId(Titular, id) ?? throw new InvalidOperationException("Registro inexistente.");
        }

        public void Desactivar(long id, string revision = null) =>
            repo.Desactivar(Titular, id, revision ?? Buscar(id).Revision);

        public void Reactivar(long id, string revision) => repo.Reactivar(Titular, id, revision);
        public void Eliminar(long id, string revision) => repo.Eliminar(Titular, id, revision);
        public List<string> Historial(long id) => repo.Historial(Titular, id);

        public decimal Saldo(long id) => repo.ObtenerSaldo(Titular, id);

    }
}

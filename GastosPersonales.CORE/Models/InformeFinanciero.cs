using System;
using System.Collections.Generic;
using System.Linq;

namespace GastosPersonales.CORE.Models
{
    public sealed class FiltroInforme
    {
        public DateTime Desde { get; set; } = DateTime.MinValue;
        public DateTime Hasta { get; set; } = DateTime.MaxValue;
        public long Cuenta { get; set; }
        public long Categoria { get; set; }
        public string Tipo { get; set; }
        public bool? Anulada { get; set; }
        public bool Acepta(DateTime fecha, long cuenta, long categoria, bool anulada, long destino = 0) =>
            fecha.Date >= Desde.Date && fecha.Date <= Hasta.Date &&
            (Cuenta == 0 || Cuenta == cuenta || Cuenta == destino) &&
            (Categoria == 0 || Categoria == categoria) && (!Anulada.HasValue || Anulada == anulada);
    }

    public sealed class OpcionPlan
    {
        public long Id { get; set; }
        public string Nombre { get; set; }
        public string Tipo { get; set; }
        public bool Activa { get; set; }
        public override string ToString() => Nombre + (Tipo == null ? "" : " · " + Tipo) + (Activa ? "" : " (inactiva)");
    }

    public sealed class InformeFinanciero
    {
        public List<OpcionPlan> Cuentas { get; } = new List<OpcionPlan>();
        public List<OpcionPlan> Categorias { get; } = new List<OpcionPlan>();
        public List<OpcionPlan> Metodos { get; } = new List<OpcionPlan>();
        public decimal Disponible { get; set; }
        public decimal Inactivo { get; set; }
        public decimal Saldo => Disponible + Inactivo;
        public decimal Deuda => Prestamos.Sum(x => x.Deuda);
        public decimal Posicion => Saldo - Deuda;
        public List<Presupuesto> Presupuestos { get; } = new List<Presupuesto>();
        public List<Suscripcion> Suscripciones { get; } = new List<Suscripcion>();
        public List<Prestamo> Prestamos { get; } = new List<Prestamo>();
        public List<Pago> Pagos { get; } = new List<Pago>();
        public List<Partida> Partidas { get; } = new List<Partida>();

        private IEnumerable<Partida> Filtrar(FiltroInforme filtro)
        {
            if (filtro.Desde.Date > filtro.Hasta.Date) throw new ArgumentException("Intervalo de fechas inválido.");
            return Partidas.Where(x => filtro.Acepta(x.Fecha,x.IdCuenta,x.IdCategoria,x.Anulada,x.IdDestino)
                && (string.IsNullOrEmpty(filtro.Tipo) || filtro.Tipo == x.Tipo));
        }

        public IEnumerable<Partida> Consultar(FiltroInforme filtro) =>
            Filtrar(filtro).OrderByDescending(x => x.Fecha).ThenByDescending(x => x.Id);

        public void CalcularFlujo(FiltroInforme filtro, out decimal ingresos, out decimal gastos)
        {
            ingresos = gastos = 0;
            foreach (var partida in Filtrar(filtro))
            {
                if (partida.Anulada) continue;
                if (partida.Tipo == "INGRESO") ingresos += partida.Importe;
                if (partida.Tipo == "GASTO") gastos += partida.Importe;
            }
        }

        public decimal Total(FiltroInforme filtro, string tipo) =>
            Filtrar(filtro).Where(x => !x.Anulada && x.Tipo == tipo).Sum(x => x.Importe);
    }
}

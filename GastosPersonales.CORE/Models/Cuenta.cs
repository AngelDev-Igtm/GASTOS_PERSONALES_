using System;

namespace GastosPersonales.CORE.Models
{
    public class Cuenta
    {
        public long IdCuenta { get; private set; }
        public int IdUsuario { get; private set; }
        public string Nombre { get; set; }
        public string Tipo { get; set; }
        public decimal SaldoInicial { get; private set; }
        public DateTime FechaApertura { get; private set; } = DateTime.Today;
        public string Descripcion { get; set; }
        public string Revision { get; private set; }
        public bool ConHistorial { get; private set; }
        public bool Estado { get; set; } = true;

        public Cuenta()
        {

        }
        public Cuenta(int idUsuario, string nombre, string tipo,decimal saldoInicial, DateTime fechaApertura, string descripcion)
        {
            IdUsuario = idUsuario;
            Nombre = nombre;
            Tipo = tipo;
            SaldoInicial = saldoInicial;
            FechaApertura = fechaApertura.Date;
            Descripcion = descripcion;
        }
        public Cuenta(int idUsuario, string nombre, string tipo, decimal saldoInicial, DateTime fechaApertura, string descripcion, long idCuenta, bool estado, string revision = null, bool conHistorial = false) : this(idUsuario, nombre, tipo, saldoInicial, fechaApertura, descripcion)
        {
            IdCuenta = idCuenta;
            Estado = estado;
            Revision = revision;
            ConHistorial = conHistorial;
        }
    }
}

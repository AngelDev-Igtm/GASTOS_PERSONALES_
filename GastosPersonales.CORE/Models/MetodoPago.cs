namespace GastosPersonales.CORE.Models
{
    public class MetodoPago
    {
        public long IdMetodo { get; private set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public string Revision { get; private set; }
        public bool ConHistorial { get; private set; }
        public bool Estado { get; set; } = true;

        public MetodoPago()
        {

        }

        public MetodoPago(string nombre, string descripcion)
        {
            Nombre = nombre;
            Descripcion = descripcion;
        }

        public MetodoPago(long idMetodo, string nombre, string descripcion, bool estado, string revision = null, bool conHistorial = false) : this(nombre, descripcion)
        {
            IdMetodo = idMetodo;
            Estado = estado;
            Revision = revision;
            ConHistorial = conHistorial;
        }
    }
}

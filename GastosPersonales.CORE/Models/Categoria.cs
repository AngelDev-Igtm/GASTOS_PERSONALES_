namespace GastosPersonales.CORE.Models
{
    public class Categoria
    {
        public long IdCategoria { get; private set; }
        public string Nombre { get; set; }
        public string Tipo { get; private set; }
        public string Descripcion { get; set; }
        public string Revision { get; private set; }
        public bool ConHistorial { get; private set; }
        public bool Estado { get; set; } = true;

        public Categoria()
        {

        }

        public Categoria(string nombre, string tipo, string descripcion)
        {
            Nombre = nombre;
            Tipo = tipo;
            Descripcion = descripcion;
        }

        public Categoria(long idCategoria, string nombre, string tipo, string descripcion, bool estado, string revision = null, bool conHistorial = false) : this(nombre, tipo, descripcion)
        {
            IdCategoria = idCategoria;
            Estado = estado;
            Revision = revision;
            ConHistorial = conHistorial;
        }
    }
}

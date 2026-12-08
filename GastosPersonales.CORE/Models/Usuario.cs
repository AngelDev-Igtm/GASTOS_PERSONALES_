using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GastosPersonales.CORE.Models
{
    public class Usuario
    {
        public int id_usuario { get; private set; } = 1;
        public string nombre_usuario { get; set; }
        public string password_hash { get; }
        public string password_salt { get; }
        public int iteraciones { get; }
        public DateTime fecha_creacion { get; set; } = DateTime.UtcNow;
        public bool estado { get; set; } = true;

        public Usuario()
        {

        }

        public Usuario(string user, string hash, string salt, int iteracion)
        {
            this.nombre_usuario = user;
            this.password_hash = hash;
            this.password_salt = salt;
            this.iteraciones = iteracion;
        }
    }
}

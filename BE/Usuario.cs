using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE
{
    public class Usuario
    {
        public int idUsuario { get; set; }
        public string nombre { get; set; }
        public string apellido { get; set; }
        public int dni { get; set; }
        public int ce { get; set; }
        public string usuario { get; set; }
        public string contrasena { get; set; }
        public string mail { get; set; }
        public bool estadoBloqueado { get; set; }
        public string dvh { get; set; }
        public Division division { get; set; }
        public int idIdioma { get; set; }
        public bool eliminar { get; set; }
        public int intentoFallido { get; set; }
    }
}
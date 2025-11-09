using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE
{
    public class UsuarioPatente
    {
        public int idUsuarioPatente { get; set; }
        public Usuario usuario { get; set; }
        public Patente patente { get; set; }
        public string dvh { get; set; }
        public bool eliminar { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE
{
    public class UsuarioFamilia
    {
        public int idUsuarioFamilia { get; set; }
        public Usuario usuario { get; set; }
        public Familia familia { get; set; }
        public string dvh { get; set; }
        public bool eliminar { get; set; }
    }
}

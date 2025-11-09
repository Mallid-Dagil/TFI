using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE
{
    public class FamiliaPatente
    {
        public int idFamiliaPatente { get; set; }
        public string dvh { get; set; }
        public bool eliminar { get; set; }
        public Familia familia { get; set; }
        public Patente patente { get; set; }
    }
}

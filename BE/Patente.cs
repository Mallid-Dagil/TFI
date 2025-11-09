using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE
{
    public class Patente
    {
        public int idPatente { get; set; }
        public string nombre { get; set; }
        public string dvh { get; set; }
        public bool eliminar { get; set; }

        public override string ToString()
        {
            return nombre;
        }
    }
}


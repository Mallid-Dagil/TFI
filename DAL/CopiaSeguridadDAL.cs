using DAL.AccesoDatos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class CopiaSeguridadDAL
    {
        private CopiaSeguridadDAO copiaSeguridadDAO = new CopiaSeguridadDAO();
        public void GenerarCopiaSeguridad(string ruta1, string ruta2)
        {
            copiaSeguridadDAO.GenerarCopiaSeguridad(ruta1, ruta2);
        }

        public void RestaurarCopiaSeguridad(string ruta1, string ruta2)
        {
            copiaSeguridadDAO.RestaurarCopiaSeguridad(ruta1, ruta2);
        }
    }
}

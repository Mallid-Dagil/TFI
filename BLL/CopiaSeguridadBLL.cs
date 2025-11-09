using DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class CopiaSeguridadBLL
    {
        private CopiaSeguridadDAL copiaSeguridadDAL = new CopiaSeguridadDAL();
        private BitacoraBLL bitacoraBLL = new BitacoraBLL();
        public void GenerarCopiaSeguridad(string ruta1, string ruta2, int idUsuarioLogueado)
        {
            copiaSeguridadDAL.GenerarCopiaSeguridad(ruta1, ruta2);
            
            bitacoraBLL.Agregar($"Se realizo copia de seguridad de la Base de Datos", 1, idUsuarioLogueado);
        }

        public void RestaurarCopiaSeguridad(string ruta1, string ruta2, int idUsuarioLogueado)
        {
            copiaSeguridadDAL.RestaurarCopiaSeguridad(ruta1, ruta2);

            bitacoraBLL.Agregar($"Se realizo una Restauracion de la base de datos", 1, idUsuarioLogueado);
        }

    }
}

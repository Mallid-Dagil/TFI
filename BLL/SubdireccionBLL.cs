using BE;
using DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class SubdireccionBLL
    {
        private SubdireccionDAL subdireccionDAL = new SubdireccionDAL();
        private BitacoraBLL bitacoraBLL = new BitacoraBLL();

        public List<Subdireccion> ObtenerTodo()
        {
            return subdireccionDAL.ObtenerTodo();
        }
        public void Agregar(Subdireccion subdireccion, int idUsuarioLogueado)
        {
            subdireccion.eliminar = false;
            subdireccionDAL.Agregar(subdireccion);

            // Registrar en bitácora
            bitacoraBLL.Agregar($"Se creo la subdireccion {subdireccion.nombre}", 2, idUsuarioLogueado);

        }

        public bool Existe(string nombre)
        {
            return subdireccionDAL.Existe(nombre);
        }

        public bool Existe(string nombre, int idSubdireccion)
        {
            return subdireccionDAL.Existe(nombre, idSubdireccion);
        }



        public List<Subdireccion> BuscarPorNombre(string nombre)
        {
            return subdireccionDAL.BuscarPorNombre(nombre);
        }

        public void EliminarEnCascada(Subdireccion subdireccion, int idUsarioLogueado)
        {
            subdireccionDAL.EliminarEnCascada(subdireccion.idSubdireccion);
            // Registrar en Bitacora
            bitacoraBLL.Agregar($"Se elimino la subdireccion {subdireccion.nombre}", 2, idUsarioLogueado);
        }

        public void Modificar(Subdireccion subdireccion, int idUsuarioLogueado)
        {
            subdireccionDAL.Modificar(subdireccion);
            //Registrar en Bitacora
            bitacoraBLL.Agregar($"Se modificó la subdireccion {subdireccion.nombre}", 2, idUsuarioLogueado);
        }

    }
}

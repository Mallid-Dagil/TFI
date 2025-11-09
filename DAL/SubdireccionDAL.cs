using BE;
using DAL.AccesoDatos;
using DAL.Mapeadores;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class SubdireccionDAL
    {
        SubdireccionMaper subdireccionMaper = new SubdireccionMaper();
        SubdireccionDAO subdireccionDAO = new SubdireccionDAO();
        public List<Subdireccion> ObtenerTodo()
        {
            return subdireccionMaper.ObtenerTodo();
        }

        public List<Subdireccion> BuscarPorNombre(string nombre)
        {
            return subdireccionMaper.BuscarPorNombre(nombre);
        }

        public void Agregar(Subdireccion subdireccion)
        {
            subdireccionDAO.Agregar(subdireccion);
        }

        public bool Existe(string nombre)
        {
            return subdireccionMaper.Existe(nombre);
        }

        public bool Existe(string nombre, int idSubdireccion)
        {
            return subdireccionMaper.Existe(nombre, idSubdireccion);
        }


        public void Eliminar(Subdireccion eliminar)
        {
            throw new NotImplementedException();
        }

        public void Modificar(Subdireccion subdireccion)
        {
            subdireccionDAO.Modificar(subdireccion);
        }

        public void EliminarEnCascada(int idSubdireccion)
        {
            subdireccionDAO.EliminarEnCascada(idSubdireccion);
        }

    }
}

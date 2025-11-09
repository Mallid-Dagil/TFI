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
    public class DepartamentoDAL
    {

        DepartamentoMaper departamentoMaper = new DepartamentoMaper();
        DepartamentoDAO departamentoDAO = new DepartamentoDAO();


        public List<Departamento> ObtenerPorSubdireccion (int idSubdireccion)
        {
            return departamentoDAO.ObtenerPorSubdireccion(idSubdireccion);
        }

        public void Agregar(Departamento departamento)
        {
            departamentoDAO.Agregar(departamento);
        }

        public bool ExisteDepartamento(string nombre, int idSubdireccion)
        {
            return departamentoMaper.ExisteDepartamento(nombre, idSubdireccion);
        }

        public void EliminarConDivisiones(int idDepartamento)
        {
            departamentoDAO.EliminarConDivisiones(idDepartamento);
        }


        public List<Departamento> ObtenerDepartamentoConSubdireccion()
        {
            return departamentoMaper.ObtenerDepartamentoConSubdireccion();
        }

        public bool ExisteDepartamentoParaModificar(string nombre, int idSubdireccion, int idDepartamento)
        {
            return departamentoMaper.ExisteDepartamentoParaModificar(nombre, idSubdireccion, idDepartamento);
        }

        public void Modificar(Departamento departamento)
        {
            departamentoDAO.Modificar(departamento);
        }

        public List<Departamento> BuscarPorNombre(string nombre)
        {
            return departamentoMaper.BuscarPorNombre(nombre);
        }

        public Departamento BuscarPorId(int idDepartamento)
        {
            return departamentoDAO.BuscarPorId(idDepartamento);
        }

    }
}

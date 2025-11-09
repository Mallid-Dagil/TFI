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
    public class DivisionDAL
    {
        private DivisionDAO divisionDAO = new DivisionDAO();
        private DivisionMaper divisionMaper = new DivisionMaper();

        public List<Division> ObtenerPorDepartamento(int idDepartamento)
        {
            return divisionDAO.ObtenerPorDepartamento(idDepartamento);
        }

        public Division ObtenerPorId(int idDivision)
        {
            return divisionDAO.ObtenerPorId(idDivision);
        }

        public void Agregar(Division division)
        {
            divisionDAO.Agregar(division);
        }

        public bool ExisteDivision(string nombre, int idDepartamento)
        {
            return divisionMaper.ExisteDivision(nombre, idDepartamento);
        }

        public List<Division> ObtenerTodasConDepartamento()
        {
            return divisionMaper.ObtenerTodasConDepartamento();
        }

        public void Eliminar(int idDivision)
        {
            divisionDAO.Eliminar(idDivision);
        }

        public void Modificar(Division division)
        {
            divisionDAO.Modificar(division);
        }

        public bool ExisteDivisionConOtroId(string nombre, int idDepartamento, int idDivisionExcluido)
        {
            return divisionMaper.ExisteDivisionConOtroId(nombre, idDepartamento, idDivisionExcluido);
        }
        public List<Division> BuscarPorNombre(string nombreParcial)
        {
            return divisionMaper.BuscarPorNombre(nombreParcial);
        }
    }
}

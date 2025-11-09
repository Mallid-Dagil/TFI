using BE;
using DAL;
using DAL.AccesoDatos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class DivisionBLL
    {
        private DivisionDAL divisionDAL = new DivisionDAL();
        private BitacoraBLL bitacoraBLL = new BitacoraBLL();
        public List<Division> ObtenerPorDepartamento(int idDepartamento)
        {
            return divisionDAL.ObtenerPorDepartamento(idDepartamento);
        }

        public Division ObtenerPorId(int idDivision)
        {
            return divisionDAL.ObtenerPorId(idDivision);
        }

        public void Agregar(Division division, int idUsuarioLogueado)
        {
            division.eliminar = false;

            // Validar duplicado
            if (divisionDAL.ExisteDivision(division.nombre, division.departamento.idDepartamento))
            {
                throw new Exception("La división ya existe en este departamento.");
            }

            divisionDAL.Agregar(division);

            // Registra en bitácora
            bitacoraBLL.Agregar($"Se dio de alta la división {division.nombre} en el departamento {division.departamento.idDepartamento}", 2, idUsuarioLogueado);
        }

        public List<Division> ObtenerTodasConDepartamento()
        {
            return divisionDAL.ObtenerTodasConDepartamento();
        }

        public void Eliminar(int idDivision, int idUsuarioLogueado)
        {
            Division division = divisionDAL.ObtenerPorId(idDivision);

            if (division == null)
            {
                throw new Exception("No se encontro la division que quieres eliminar");
            }

            divisionDAL.Eliminar(idDivision);

            //Registra en bitácora
            bitacoraBLL.Agregar($"Se eliminó la división {division.nombre} del departamento {division.departamento.idDepartamento}", 2, idUsuarioLogueado);

        }

        public void Modificar(Division division, int idUsuarioLogueado)
        {
            // Validar duplicado excluyendo el propio id
            if (divisionDAL.ExisteDivisionConOtroId(
                    division.nombre,
                    division.departamento.idDepartamento,
                    division.idDivision))
            {
                throw new Exception("Ya existe otra división con ese nombre en este departamento.");
            }

            divisionDAL.Modificar(division);

            // Registra en bitácora
            bitacoraBLL.Agregar($"Se modificó la división {division.nombre} en el departamento {division.departamento.idDepartamento}", 2, idUsuarioLogueado);
        }

        public List<Division> BuscarPorNombre(string nombreParcial)
        {
            return divisionDAL.BuscarPorNombre(nombreParcial);
        }
    }
}

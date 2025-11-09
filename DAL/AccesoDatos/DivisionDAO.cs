using BE;
using DAL.Mapeadores;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.AccesoDatos
{
    internal class DivisionDAO
    {
        public List<Division> ObtenerPorDepartamento(int idDepartamento)
        {
            DivisionMaper divisionMaper = new DivisionMaper();
            return divisionMaper.ObtenerPorDepartamento(idDepartamento);
        }

        public Division ObtenerPorId(int idDivision)
        {
            DivisionMaper divisionMaper = new DivisionMaper();
            return divisionMaper.ObtenerPorId(idDivision);
        }

        public void Agregar(Division division)
        {
            Conexion datos = new Conexion();
            try
            {
                datos.SetearConsulta(
                    "INSERT INTO Division (nombre, idDepartamento, eliminar) " +
                    "VALUES (@Nombre, @IdDepartamento, @Eliminar)");
                datos.SetearParametro("@Nombre", division.nombre);
                datos.SetearParametro("@IdDepartamento", division.departamento.idDepartamento);
                datos.SetearParametro("@Eliminar", division.eliminar);
                datos.EjecutarAccion();
            }
            finally
            {
                datos.CerrarConexion();
            }
        }

        public void Eliminar(int idDivision)
        {
            Conexion datos = new Conexion();
            try
            {
                datos.SetearConsulta(
                    "UPDATE Division SET eliminar = 1 WHERE idDivision = @IdDivision"
                );
                datos.SetearParametro("@IdDivision", idDivision);
                datos.EjecutarAccion();
            }
            finally
            {
                datos.CerrarConexion();
            }
        }

        public void Modificar(Division division)
        {
            Conexion datos = new Conexion();
            try
            {
                datos.SetearConsulta(
                    "UPDATE Division " +
                    "SET nombre = @Nombre, idDepartamento = @IdDepartamento " +
                    "WHERE idDivision = @IdDivision"
                );

                datos.SetearParametro("@Nombre", division.nombre);
                datos.SetearParametro("@IdDepartamento", division.departamento.idDepartamento);
                datos.SetearParametro("@IdDivision", division.idDivision);

                datos.EjecutarAccion();
            }
            finally
            {
                datos.CerrarConexion();
            }
        }
    }
}

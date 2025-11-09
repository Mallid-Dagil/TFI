using BE;
using DAL.Mapeadores;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace DAL.AccesoDatos
{
    public class DepartamentoDAO
    {
        //Obtener todos los departamentos de una subdireccion especifica

        public List<Departamento> ObtenerTodo()
        {
            throw new NotImplementedException();
        }

        public List<Departamento> ObtenerPorSubdireccion(int idSubdireccion)
        {
            DepartamentoMaper departamentoMaper = new DepartamentoMaper();
            return departamentoMaper.ObtenerPorSubdireccion(idSubdireccion);
        }

        public void Agregar(Departamento departamento)
        {
            Conexion datos = new Conexion();
            try
            {
                datos.SetearConsulta("INSERT INTO Departamento (nombre, idSubdireccion, eliminar) VALUES (@Nombre, @IdSubdireccion, @Eliminar)");
                datos.SetearParametro("@Nombre", departamento.nombre);
                datos.SetearParametro("@IdSubdireccion", departamento.subdireccion.idSubdireccion);
                datos.SetearParametro("@Eliminar", departamento.eliminar);
                datos.EjecutarAccion();
            }
            catch (Exception ex)
            {

                throw ex;
            }

            finally
            {
                datos.CerrarConexion();
            }
        }

        public void EliminarConDivisiones(int idDepartamento)
        {
            Conexion datos = new Conexion();

            try
            {
                // Marcar Divisiones del departamento como eliminadas
                datos.SetearConsulta(
                    "UPDATE Division SET eliminar = 1 WHERE idDepartamento = @IdDepartamento;"
                );
                datos.SetearParametro("@IdDepartamento", idDepartamento);
                datos.EjecutarAccion();
            }
            finally
            {
                datos.CerrarConexion();
            }

            try
            {
                // Marcar Departamento como eliminado
                datos.SetearConsulta(
                    "UPDATE Departamento SET eliminar = 1 WHERE idDepartamento = @IdDepartamento;"
                );
                datos.SetearParametro("@IdDepartamento", idDepartamento);
                datos.EjecutarAccion();
            }
            finally
            {
                datos.CerrarConexion();
            }
        }

        public void Modificar(Departamento depto)
        {
            Conexion datos = new Conexion();
            try
            {
                datos.SetearConsulta(
                    "UPDATE Departamento " +
                    "SET nombre = @Nombre, idSubdireccion = @IdSubdireccion " +
                    "WHERE idDepartamento = @IdDepartamento"
                );
                datos.SetearParametro("@Nombre", depto.nombre);
                datos.SetearParametro("@IdSubdireccion", depto.subdireccion.idSubdireccion);
                datos.SetearParametro("@IdDepartamento", depto.idDepartamento);
                datos.EjecutarAccion();
            }
            finally
            {
                datos.CerrarConexion();
            }
        }

        public Departamento BuscarPorId(int idDepartamento)
        {
            Conexion datos = new Conexion();
            try
            {
                datos.SetearConsulta("SELECT idDepartamento, nombre, idSubdireccion, eliminar FROM Departamento WHERE idDepartamento = @IdDepartamento");
                datos.SetearParametro("@IdDepartamento", idDepartamento);
                datos.EjecutarLectura();

                if (datos.Lector.Read())
                {
                    Departamento depto = new Departamento();
                    depto.idDepartamento = (int)datos.Lector["idDepartamento"];
                    depto.nombre = (string)datos.Lector["nombre"];
                    depto.eliminar = (bool)datos.Lector["eliminar"];
                    depto.subdireccion = new Subdireccion
                    {
                        idSubdireccion = (int)datos.Lector["idSubdireccion"]
                    };
                    return depto;
                }

                return null;
            }
            finally
            {
                datos.CerrarConexion();
            }
        }

    }
}

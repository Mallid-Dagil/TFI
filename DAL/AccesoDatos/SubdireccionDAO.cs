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
    internal class SubdireccionDAO
    {
        public List<Subdireccion> ObtenerTodo()
        {
            SubdireccionMaper subdireccionMaper = new SubdireccionMaper();
            return subdireccionMaper.ObtenerTodo();
        }
        //Obtener todas las subdirecciones
        public void Agregar(Subdireccion subdireccion)
        {
            Conexion datos = new Conexion();
            try
            {
                datos.SetearConsulta("INSERT INTO Subdireccion (nombre, eliminar) values (@Nombre, @Eliminar)");
                datos.SetearParametro("@Nombre", subdireccion.nombre);
                datos.SetearParametro("@Eliminar", subdireccion.eliminar);
                datos.EjecutarAccion();
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public void Modificar(Subdireccion subdireccion)
        {
            Conexion datos = new Conexion();
            try
            {
                datos.SetearConsulta("UPDATE Subdireccion SET nombre = @Nombre WHERE idSubdireccion = @Id");
                datos.SetearParametro("@Nombre", subdireccion.nombre);
                datos.SetearParametro("@Id", subdireccion.idSubdireccion);
                datos.EjecutarAccion();
            }
            catch (Exception)
            {

                throw;
            }
        }

        public void EliminarEnCascada(int idSubdireccion)
        {
            Conexion datos = new Conexion();
            try
            {
                // Divisiones
                datos.SetearConsulta(
                    "UPDATE Division SET eliminar = 1 " +
                    "WHERE idDepartamento IN (SELECT idDepartamento FROM Departamento WHERE idSubdireccion = @Id)");
                datos.SetearParametro("@Id", idSubdireccion);
                datos.EjecutarAccion();
            }
            finally
            {
                datos.CerrarConexion();
            }

            try
            {
                // Departamentos
                datos.SetearConsulta("UPDATE Departamento SET eliminar = 1 WHERE idSubdireccion = @Id");
                datos.SetearParametro("@Id", idSubdireccion);
                datos.EjecutarAccion();
            }
            finally
            {
                datos.CerrarConexion();
            }
            try
            {
                // Subdirección
                datos.SetearConsulta("UPDATE Subdireccion SET eliminar = 1 WHERE idSubdireccion = @Id");
                datos.SetearParametro("@Id", idSubdireccion);
                datos.EjecutarAccion();
            }
            finally
            {
                datos.CerrarConexion();
            }


        }
    }
}

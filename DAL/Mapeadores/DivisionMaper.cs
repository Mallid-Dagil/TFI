using BE;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Mapeadores
{
    internal class DivisionMaper
    {
        public List<Division> ObtenerPorDepartamento(int idDepartamento)
        {
            List<Division> lista = new List<Division>();
            Conexion conexion = new Conexion();
            try
            {
                conexion.SetearConsulta("SELECT * FROM Division WHERE idDepartamento = @idDepartamento");
                conexion.SetearParametro("@idDepartamento", idDepartamento);
                conexion.EjecutarLectura();

                while (conexion.Lector.Read())
                {
                    Division division = new Division();
                    division.idDivision = (int)conexion.Lector["idDivision"];
                    division.nombre = (string)conexion.Lector["nombre"];
                    division.departamento = new Departamento();
                    division.departamento.idDepartamento = (int)conexion.Lector["idDepartamento"];
                    lista.Add(division);
                }
                return lista;
            }
            catch (Exception)
            {

                throw;
            }
            finally
            {
                conexion.CerrarConexion();
            }
        }

        public Division ObtenerPorId(int idDivision)
        {
            Conexion conexion = new Conexion();
            try
            {
                conexion.SetearConsulta("SELECT d.*, dep.idSubdireccion FROM Division d " +
                                       "INNER JOIN Departamento dep ON d.idDepartamento = dep.idDepartamento " +
                                       "WHERE d.idDivision = @idDivision");
                conexion.SetearParametro("@idDivision", idDivision);
                conexion.EjecutarLectura();

                if (conexion.Lector.Read())
                {
                    Division division = new Division();
                    division.idDivision = (int)conexion.Lector["idDivision"];
                    division.nombre = (string)conexion.Lector["nombre"];
                    division.departamento = new Departamento();
                    division.departamento.idDepartamento = (int)conexion.Lector["idDepartamento"];
                    division.departamento.subdireccion = new Subdireccion();
                    division.departamento.subdireccion.idSubdireccion = (int)conexion.Lector["idSubdireccion"];
                    return division;
                }
                return null;
            }
            finally
            {
                conexion.CerrarConexion();
            }
        }

        public bool ExisteDivision(string nombre, int idDepartamento)
        {
            Conexion datos = new Conexion();
            try
            {
                datos.SetearConsulta(
                    "SELECT COUNT(*) AS Cantidad FROM Division " +
                    "WHERE nombre = @Nombre AND idDepartamento = @IdDepartamento AND eliminar = 0");
                datos.SetearParametro("@Nombre", nombre);
                datos.SetearParametro("@IdDepartamento", idDepartamento);
                datos.EjecutarLectura();

                if (datos.Lector.Read())
                {
                    int cantidad = Convert.ToInt32(datos.Lector["Cantidad"]);
                    return cantidad > 0;
                }
                return false;
            }
            finally
            {
                datos.CerrarConexion();
            }
        }

        public List<Division> ObtenerTodasConDepartamento()
        {
            List<Division> lista = new List<Division>();
            Conexion conexion = new Conexion();
            try
            {
                conexion.SetearConsulta(
                    "SELECT d.idDivision, d.nombre AS DivisionNombre, d.eliminar, " +
                    "dep.idDepartamento, dep.nombre AS DepartamentoNombre, " +
                    "s.idSubdireccion, s.nombre AS SubdireccionNombre " +
                    "FROM Division d " +
                    "INNER JOIN Departamento dep ON d.idDepartamento = dep.idDepartamento " +
                    "INNER JOIN Subdireccion s ON dep.idSubdireccion = s.idSubdireccion " +
                    "WHERE d.eliminar = 0 AND dep.eliminar = 0 AND s.eliminar = 0");

                conexion.EjecutarLectura();

                while (conexion.Lector.Read())
                {
                    Division division = new Division
                    {
                        idDivision = Convert.ToInt32(conexion.Lector["idDivision"]),
                        nombre = conexion.Lector["DivisionNombre"].ToString(),
                        eliminar = Convert.ToBoolean(conexion.Lector["eliminar"]),
                        departamento = new Departamento
                        {
                            idDepartamento = Convert.ToInt32(conexion.Lector["idDepartamento"]),
                            nombre = conexion.Lector["DepartamentoNombre"].ToString(),
                            subdireccion = new Subdireccion
                            {
                                idSubdireccion = Convert.ToInt32(conexion.Lector["idSubdireccion"]),
                                nombre = conexion.Lector["SubdireccionNombre"].ToString()
                            }
                        }
                    };
                    lista.Add(division);
                }
                return lista;
            }
            finally
            {
                conexion.CerrarConexion();
            }
        }

        public bool ExisteDivisionConOtroId(string nombre, int idDepartamento, int idDivisionExcluido)
        {
            Conexion datos = new Conexion();
            try
            {
                datos.SetearConsulta(
                    "SELECT COUNT(*) AS Cantidad FROM Division " +
                    "WHERE nombre = @Nombre AND idDepartamento = @IdDepartamento " +
                    "AND eliminar = 0 AND idDivision <> @IdDivision");
                datos.SetearParametro("@Nombre", nombre);
                datos.SetearParametro("@IdDepartamento", idDepartamento);
                datos.SetearParametro("@IdDivision", idDivisionExcluido);
                datos.EjecutarLectura();

                if (datos.Lector.Read())
                {
                    int cantidad = Convert.ToInt32(datos.Lector["Cantidad"]);
                    return cantidad > 0;
                }
                return false;
            }
            finally
            {
                datos.CerrarConexion();
            }
        }

        public List<Division> BuscarPorNombre(string nombreParcial)
        {
            List<Division> lista = new List<Division>();
            Conexion conexion = new Conexion();
            try
            {
                conexion.SetearConsulta(
                    "SELECT d.idDivision, d.nombre AS DivisionNombre, d.eliminar, " +
                    "dep.idDepartamento, dep.nombre AS DepartamentoNombre, " +
                    "s.idSubdireccion, s.nombre AS SubdireccionNombre " +
                    "FROM Division d " +
                    "INNER JOIN Departamento dep ON d.idDepartamento = dep.idDepartamento " +
                    "INNER JOIN Subdireccion s ON dep.idSubdireccion = s.idSubdireccion " +
                    "WHERE d.eliminar = 0 AND dep.eliminar = 0 AND s.eliminar = 0 " +
                    "AND d.nombre LIKE @Nombre");
                // % para búsqueda parcial
                conexion.SetearParametro("@Nombre", "%" + nombreParcial + "%");
                conexion.EjecutarLectura();

                while (conexion.Lector.Read())
                {
                    Division division = new Division
                    {
                        idDivision = Convert.ToInt32(conexion.Lector["idDivision"]),
                        nombre = conexion.Lector["DivisionNombre"].ToString(),
                        eliminar = Convert.ToBoolean(conexion.Lector["eliminar"]),
                        departamento = new Departamento
                        {
                            idDepartamento = Convert.ToInt32(conexion.Lector["idDepartamento"]),
                            nombre = conexion.Lector["DepartamentoNombre"].ToString(),
                            subdireccion = new Subdireccion
                            {
                                idSubdireccion = Convert.ToInt32(conexion.Lector["idSubdireccion"]),
                                nombre = conexion.Lector["SubdireccionNombre"].ToString()
                            }
                        }
                    };
                    lista.Add(division);
                }
                return lista;
            }
            finally
            {
                conexion.CerrarConexion();
            }
        }
    }
}

using BE;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Mapeadores
{
    public class DepartamentoMaper
    {
        public List<Departamento> ObtenerPorSubdireccion(int idSubdireccion)
        {
            List<Departamento> lista = new List<Departamento>();
            Conexion conexion = new Conexion();
            try
            {
                conexion.SetearConsulta("SELECT * FROM Departamento WHERE idSubdireccion = @idSubdireccion AND eliminar = 0");
                conexion.SetearParametro("@idSubdireccion", idSubdireccion);
                conexion.EjecutarLectura();

                while (conexion.Lector.Read())
                {
                    Departamento departamento = new Departamento();
                    departamento.idDepartamento = (int)conexion.Lector["idDepartamento"];
                    departamento.nombre = (string)conexion.Lector["nombre"];
                    departamento.eliminar = (bool)conexion.Lector["eliminar"];
                    departamento.subdireccion = new Subdireccion();
                    departamento.subdireccion.idSubdireccion = (int)conexion.Lector["idSubdireccion"];
                    lista.Add(departamento);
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

        public bool ExisteDepartamento(string nombre, int idSubdireccion)
        {
            Conexion datos = new Conexion();
            try
            {
                datos.SetearConsulta("SELECT COUNT (*) AS Cantidad " +
                    "FROM Departamento " +
                    "WHERE nombre = @Nombre AND idSubdireccion = @IdSubdireccion AND eliminar = 0");
                datos.SetearParametro("@Nombre", nombre);
                datos.SetearParametro("@IdSubdireccion", idSubdireccion);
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

        public List<Departamento> ObtenerDepartamentoConSubdireccion()
        {
            List<Departamento> lista = new List<Departamento>();
            Conexion conexion = new Conexion();
            try
            {
                conexion.SetearConsulta(
                    "SELECT d.idDepartamento, d.nombre AS DepartamentoNombre, d.eliminar, " +
                    "s.idSubdireccion, s.nombre AS SubdireccionNombre " +
                    "FROM Departamento d " +
                    "INNER JOIN Subdireccion s ON d.idSubdireccion = s.idSubdireccion " +
                    "WHERE d.eliminar = 0 AND s.eliminar = 0");
                conexion.EjecutarLectura();

                while (conexion.Lector.Read())
                {
                    Departamento depto = new Departamento
                    {
                        idDepartamento = Convert.ToInt32(conexion.Lector["idDepartamento"]),
                        nombre = conexion.Lector["DepartamentoNombre"].ToString(),
                        eliminar = Convert.ToBoolean(conexion.Lector["eliminar"]),
                        subdireccion = new Subdireccion
                        {
                            idSubdireccion = Convert.ToInt32(conexion.Lector["idSubdireccion"]),
                            nombre = conexion.Lector["SubdireccionNombre"].ToString()
                        }
                    };
                    lista.Add(depto);
                }
                return lista;
            }
            finally
            {
                conexion.CerrarConexion();
            }
        }

        public bool ExisteDepartamentoParaModificar(string nombre, int idSubdireccion, int idDepartamento)
        {
            Conexion datos = new Conexion();
            try
            {
                datos.SetearConsulta(
                    "SELECT COUNT(*) AS Cantidad " +
                    "FROM Departamento " +
                    "WHERE nombre = @Nombre AND idSubdireccion = @IdSubdireccion " +
                    "AND idDepartamento <> @IdDepartamento AND eliminar = 0"
                );
                datos.SetearParametro("@Nombre", nombre);
                datos.SetearParametro("@IdSubdireccion", idSubdireccion);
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

        public List<Departamento> BuscarPorNombre(string nombre)
        {
            List<Departamento> lista = new List<Departamento>();
            Conexion conexion = new Conexion();
            try
            {
                conexion.SetearConsulta(
                    "SELECT d.idDepartamento, d.nombre AS DepartamentoNombre, d.eliminar, " +
                    "s.idSubdireccion, s.nombre AS SubdireccionNombre " +
                    "FROM Departamento d " +
                    "INNER JOIN Subdireccion s ON d.idSubdireccion = s.idSubdireccion " +
                    "WHERE d.eliminar = 0 AND s.eliminar = 0 " +
                    "AND d.nombre LIKE @Nombre"
                );
                conexion.SetearParametro("@Nombre", "%" + nombre + "%");
                conexion.EjecutarLectura();

                while (conexion.Lector.Read())
                {
                    Departamento depto = new Departamento
                    {
                        idDepartamento = Convert.ToInt32(conexion.Lector["idDepartamento"]),
                        nombre = conexion.Lector["DepartamentoNombre"].ToString(),
                        eliminar = Convert.ToBoolean(conexion.Lector["eliminar"]),
                        subdireccion = new Subdireccion
                        {
                            idSubdireccion = Convert.ToInt32(conexion.Lector["idSubdireccion"]),
                            nombre = conexion.Lector["SubdireccionNombre"].ToString()
                        }
                    };
                    lista.Add(depto);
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

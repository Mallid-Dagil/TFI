using BE;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Mapeadores
{
    internal class SubdireccionMaper
    {
        public List<Subdireccion> ObtenerTodo()
        {
            List<Subdireccion> lista = new List<Subdireccion>();
            Conexion conexion = new Conexion();
            try
            {
                // Solo obtenemos registros donde eliminar = 0
                conexion.SetearConsulta("SELECT * FROM Subdireccion WHERE eliminar = 0");
                conexion.EjecutarLectura();

                while (conexion.Lector.Read())
                {
                    Subdireccion subdireccion = new Subdireccion
                    {
                        idSubdireccion = (int)conexion.Lector["idSubdireccion"],
                        nombre = (string)conexion.Lector["nombre"],
                        eliminar = (bool)conexion.Lector["eliminar"]
                    };
                    lista.Add(subdireccion);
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

        public List<Subdireccion> BuscarPorNombre(string nombre)
        {
            List<Subdireccion> lista = new List<Subdireccion>();
            Conexion conexion = new Conexion();
            try
            {
                // Filtramos por eliminar = 0
                conexion.SetearConsulta("SELECT * FROM Subdireccion WHERE nombre LIKE @Nombre AND eliminar = 0");
                conexion.SetearParametro("@Nombre", "%" + nombre + "%");
                conexion.EjecutarLectura();

                while (conexion.Lector.Read())
                {
                    Subdireccion subdireccion = new Subdireccion
                    {
                        idSubdireccion = (int)conexion.Lector["idSubdireccion"],
                        nombre = (string)conexion.Lector["nombre"],
                        eliminar = (bool)conexion.Lector["eliminar"]
                    };
                    lista.Add(subdireccion);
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

        public bool Existe(string nombre)
        {
            Conexion datos = new Conexion();
            try
            {
                datos.SetearConsulta(
                    "SELECT COUNT(*) AS Cantidad " +
                    "FROM Subdireccion " +
                    "WHERE LOWER(nombre) = LOWER(@Nombre) AND eliminar = 0");

                datos.SetearParametro("@Nombre", nombre);
                datos.EjecutarLectura();

                if (datos.Lector.Read())
                {
                    int cantidad = Convert.ToInt32(datos.Lector["Cantidad"]);
                    return cantidad > 0;
                }
                return false;
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                datos.CerrarConexion();
            }
        }

        public bool Existe(string nombre, int idSubdireccion)
        {
            Conexion datos = new Conexion();
            try
            {
                datos.SetearConsulta(
                    "SELECT COUNT(*) AS Cantidad " +
                    "FROM Subdireccion " +
                    "WHERE LOWER(nombre) = LOWER(@Nombre) " +
                    "AND eliminar = 0 " +
                    "AND idSubdireccion <> @Id");
                datos.SetearParametro("@Nombre", nombre);
                datos.SetearParametro("@Id", idSubdireccion);
                datos.EjecutarLectura();

                if (datos.Lector.Read())
                {
                    int cantidad = Convert.ToInt32(datos.Lector["Cantidad"]);
                    return cantidad > 0;
                }
                return false;
            }
            catch
            {
                throw;
            }
            finally
            {
                datos.CerrarConexion();
            }
        }
    }
}

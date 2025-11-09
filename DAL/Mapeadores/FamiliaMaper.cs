using BE;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Mapeadores
{
    internal class FamiliaMaper
    {
        public List<Familia> ObtenerTodo()
        {
                       List<Familia> lista = new List<Familia>();
            Conexion conexion = new Conexion();
            try
            {
                conexion.SetearConsulta("SELECT * FROM Familia WHERE eliminar = 0");
                conexion.EjecutarLectura();
                while (conexion.Lector.Read())
                {
                    Familia familia = new Familia();
                    familia.idFamilia = (int)conexion.Lector["idFamilia"];
                    familia.nombre = (string)conexion.Lector["nombre"];
                    familia.dvh = (string)conexion.Lector["dvh"];
                    familia.eliminar = (bool)conexion.Lector["eliminar"];
                    lista.Add(familia);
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

        public Familia ObtenerPorId(int idFamilia)
        {
            Familia familia = null;
            Conexion datos = new Conexion();

            try
            {
                datos.SetearConsulta("SELECT idFamilia, nombre, dvh, eliminar FROM Familia WHERE idFamilia = @id");
                datos.SetearParametro("@id", idFamilia);
                datos.EjecutarLectura();

                if (datos.Lector.Read())
                {
                    familia = new Familia();
                    familia.idFamilia = (int)datos.Lector["idFamilia"];
                    familia.nombre = datos.Lector["nombre"].ToString();
                    familia.dvh = datos.Lector["dvh"].ToString();
                    familia.eliminar = (bool)datos.Lector["eliminar"];
                }

                return familia;
            }
            finally
            {
                datos.CerrarConexion();
            }
        }

        public Familia ObtenerPorNombre(string nombre)
        {
            Familia familia = null;
            Conexion datos = new Conexion();

            try
            {
                datos.SetearConsulta("SELECT * FROM Familia WHERE nombre = @nombre");
                datos.SetearParametro("@nombre", nombre);
                datos.EjecutarLectura();

                if (datos.Lector.Read())
                {
                    familia = new Familia();
                    familia.idFamilia = (int)datos.Lector["idFamilia"];
                    familia.nombre = (string)datos.Lector["nombre"];
                    familia.dvh = (string)datos.Lector["dvh"];
                    familia.eliminar = (bool)datos.Lector["eliminar"];
                }
            }
            finally
            {
                datos.CerrarConexion();
            }

            return familia;
        }

    }
}

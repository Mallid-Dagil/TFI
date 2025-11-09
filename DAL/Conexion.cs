using System;
using System.Configuration;  // Necesario para ConfigurationManager
using System.Data.SqlClient;

namespace DAL
{
    public class Conexion
    {
        private SqlConnection conexion;
        private SqlCommand comando;
        private SqlDataReader lector;

        public SqlDataReader Lector => lector;

        public Conexion()
        {
            try
            {
                // ✅ Lee la cadena de conexión desde App.config
                string cadena = ConfigurationManager
                    .ConnectionStrings["MiConexionSQL"]
                    .ConnectionString;

                conexion = new SqlConnection(cadena);
                comando = new SqlCommand();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al inicializar la conexión: " + ex.Message, ex);
            }
        }

        public void SetearConsulta(string consulta)
        {
            comando.CommandType = System.Data.CommandType.Text;
            comando.CommandText = consulta;
            comando.Parameters.Clear();
        }

        public void EjecutarLectura()
        {
            comando.Connection = conexion;
            try
            {
                conexion.Open();
                lector = comando.ExecuteReader();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al ejecutar la lectura: " + ex.Message, ex);
            }
        }

        public void EjecutarAccion()
        {
            comando.Connection = conexion;
            try
            {
                conexion.Open();
                comando.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al ejecutar la acción: " + ex.Message, ex);
            }
        }

        public void SetearParametro(string nombre, object valor)
        {
            comando.Parameters.AddWithValue(nombre, valor ?? DBNull.Value);
        }

        public void CerrarConexion()
        {
            try
            {
                if (lector != null && !lector.IsClosed)
                    lector.Close();

                if (conexion.State == System.Data.ConnectionState.Open)
                    conexion.Close();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al cerrar la conexión: " + ex.Message, ex);
            }
        }

        public object EjecutarEscalar()
        {
            comando.Connection = conexion;
            try
            {
                conexion.Open();
                return comando.ExecuteScalar();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al ejecutar escalar: " + ex.Message, ex);
            }
            finally
            {
                if (conexion.State == System.Data.ConnectionState.Open)
                    conexion.Close();
            }
        }

    }
}


using BE;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Mapeadores
{
    internal class UsuarioMaper
    {
        public List<Usuario> ObtenerTotalidad()
        {
            List<Usuario> lista = new List<Usuario>();
            Conexion conexion = new Conexion();
            try
            {
                conexion.SetearConsulta("SELECT * FROM Usuario");
                conexion.EjecutarLectura();

                while (conexion.Lector.Read())
                {
                    Usuario usuario = new Usuario();
                    usuario.idUsuario = (int)conexion.Lector["idUsuario"];
                    usuario.nombre = (string)conexion.Lector["nombre"];
                    usuario.apellido = (string)conexion.Lector["apellido"];
                    usuario.dni = (int)conexion.Lector["dni"];
                    usuario.ce = (int)conexion.Lector["ce"];
                    usuario.usuario = (string)conexion.Lector["usuario"];
                    usuario.contrasena = (string)conexion.Lector["contrasena"];
                    usuario.mail = (string)conexion.Lector["correoElectronico"];
                    usuario.estadoBloqueado = (bool)conexion.Lector["estadoBloqueado"];
                    usuario.dvh = (string)conexion.Lector["dvh"];
                    usuario.division = new Division();
                    usuario.division.idDivision = (int)conexion.Lector["idDivision"];
                    usuario.idIdioma = (int)conexion.Lector["idIdioma"];
                    usuario.eliminar = (bool)conexion.Lector["eliminar"];
                    usuario.intentoFallido = (int)conexion.Lector["intentoFallido"];
                    lista.Add(usuario);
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

        public List<Usuario> ObtenerTodo()
        {
            List<Usuario> lista = new List<Usuario>();
            Conexion conexion = new Conexion();
            try
            {
                conexion.SetearConsulta("SELECT * FROM Usuario WHERE eliminar = 0");
                conexion.EjecutarLectura();

                while (conexion.Lector.Read())
                {
                    Usuario usuario = new Usuario();
                    usuario.idUsuario = (int)conexion.Lector["idUsuario"];
                    usuario.nombre = (string)conexion.Lector["nombre"];
                    usuario.apellido = (string)conexion.Lector["apellido"];
                    usuario.dni = (int)conexion.Lector["dni"];
                    usuario.ce = (int)conexion.Lector["ce"];
                    usuario.usuario = (string)conexion.Lector["usuario"];
                    usuario.contrasena = (string)conexion.Lector["contrasena"];
                    usuario.mail = (string)conexion.Lector["correoElectronico"];
                    usuario.estadoBloqueado = (bool)conexion.Lector["estadoBloqueado"];
                    usuario.dvh = (string)conexion.Lector["dvh"];
                    usuario.division = new Division();
                    usuario.division.idDivision = (int)conexion.Lector["idDivision"];
                    usuario.eliminar = (bool)conexion.Lector["eliminar"];
                    lista.Add(usuario);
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

        public string ObtenerDVV(string tabla)
        {
            Conexion datos = new Conexion();
            try
            {
                datos.SetearConsulta($"SELECT TOP 1 dvv{tabla} AS dvv FROM DvVertical");
                datos.EjecutarLectura();

                if (datos.Lector.Read())
                    return datos.Lector["dvv"].ToString();

                return "";
            }
            finally
            {
                datos.CerrarConexion();
            }
        }
    }
}

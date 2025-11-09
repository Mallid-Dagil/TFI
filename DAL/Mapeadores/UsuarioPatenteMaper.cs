using BE;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Mapeadores
{
    internal class UsuarioPatenteMaper
    {
        public List<UsuarioPatente> ObtenerTodo()
        {
            List<UsuarioPatente> lista = new List<UsuarioPatente>();
            Conexion conexion = new Conexion();

            try
            {
                conexion.SetearConsulta("SELECT * FROM UsuarioPatente");
                conexion.EjecutarLectura();

                while (conexion.Lector.Read())
                {
                    UsuarioPatente usuarioPatente = new UsuarioPatente();
                    usuarioPatente.idUsuarioPatente = (int)conexion.Lector["idUsuarioPatente"];
                    usuarioPatente.usuario = new Usuario();
                    usuarioPatente.usuario.idUsuario = (int)conexion.Lector["idUsuario"];
                    usuarioPatente.patente = new Patente();
                    usuarioPatente.patente.idPatente = (int)conexion.Lector["idPatente"];
                    usuarioPatente.dvh = (string)conexion.Lector["dvh"];
                    usuarioPatente.eliminar = (bool)conexion.Lector["eliminar"];
                    lista.Add(usuarioPatente);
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

        public UsuarioPatente ObtenerPorUsuarioYPatente(int idUsuario, int idPatente)
        {
            Conexion datos = new Conexion();
            try
            {
                datos.SetearConsulta(@"
            SELECT idUsuarioPatente, idUsuario, idPatente, eliminar, dvh
            FROM UsuarioPatente
            WHERE idUsuario = @idUsuario AND idPatente = @idPatente");

                datos.SetearParametro("@idUsuario", idUsuario);
                datos.SetearParametro("@idPatente", idPatente);
                datos.EjecutarLectura();

                if (datos.Lector.Read())
                {
                    return new UsuarioPatente
                    {
                        idUsuarioPatente = (int)datos.Lector["idUsuarioPatente"],
                        usuario = new Usuario { idUsuario = (int)datos.Lector["idUsuario"] },
                        patente = new Patente { idPatente = (int)datos.Lector["idPatente"] },
                        eliminar = (bool)datos.Lector["eliminar"],
                        dvh = datos.Lector["dvh"].ToString()
                    };
                }

                return null;
            }
            finally
            {
                datos.CerrarConexion();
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

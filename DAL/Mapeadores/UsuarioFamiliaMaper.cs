using BE;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Mapeadores
{
    internal class UsuarioFamiliaMaper
    {
        public List<UsuarioFamilia> ObtenerTodo()
        {
                       List<UsuarioFamilia> lista = new List<UsuarioFamilia>();
            Conexion conexion = new Conexion();
            try
            {
                conexion.SetearConsulta("SELECT * FROM UsuarioFamilia");
                conexion.EjecutarLectura();
                while (conexion.Lector.Read())
                {
                    UsuarioFamilia usuarioFamilia = new UsuarioFamilia();
                    usuarioFamilia.idUsuarioFamilia = (int)conexion.Lector["idUsuarioFamilia"];
                    usuarioFamilia.usuario = new Usuario();
                    usuarioFamilia.usuario.idUsuario = (int)conexion.Lector["idUsuario"];
                    usuarioFamilia.familia = new Familia();
                    usuarioFamilia.familia.idFamilia = (int)conexion.Lector["idFamilia"];
                    usuarioFamilia.dvh = (string)conexion.Lector["dvh"];
                    usuarioFamilia.eliminar = (bool)conexion.Lector["eliminar"];
                    lista.Add(usuarioFamilia);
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

        public List<UsuarioFamilia> ObtenerUsuariosConFamilia()
        {
            List<UsuarioFamilia> lista = new List<UsuarioFamilia>();
            Conexion datos = new Conexion();

            try
            {
                datos.SetearConsulta(@"
            SELECT UF.idUsuarioFamilia,
                   U.idUsuario, U.nombre AS NombreUsuario, U.apellido, U.dni,
                   F.idFamilia, F.nombre AS NombreFamilia
            FROM UsuarioFamilia UF
            INNER JOIN Usuario U ON UF.idUsuario = U.idUsuario
            INNER JOIN Familia F ON UF.idFamilia = F.idFamilia
            WHERE U.eliminar = 0 AND F.eliminar = 0 AND UF.eliminar = 0");

                datos.EjecutarLectura();

                while (datos.Lector.Read())
                {
                    UsuarioFamilia uf = new UsuarioFamilia();

                    uf.idUsuarioFamilia = (int)datos.Lector["idUsuarioFamilia"];
                    uf.usuario = new Usuario
                    {
                        idUsuario = (int)datos.Lector["idUsuario"],
                        nombre = datos.Lector["NombreUsuario"].ToString(),
                        apellido = datos.Lector["apellido"].ToString(),
                        dni = (int)datos.Lector["dni"]
                    };
                    uf.familia = new Familia
                    {
                        idFamilia = (int)datos.Lector["idFamilia"],
                        nombre = datos.Lector["NombreFamilia"].ToString()
                    };

                    lista.Add(uf);
                }

                return lista;
            }
            finally
            {
                datos.CerrarConexion();
            }
        }

        public UsuarioFamilia ObtenerPorUsuarioYFamilia(int idUsuario, int idFamilia)
        {
            Conexion datos = new Conexion();
            try
            {
                datos.SetearConsulta(@"
            SELECT idUsuarioFamilia, idUsuario, idFamilia, eliminar, dvh
            FROM UsuarioFamilia
            WHERE idUsuario = @idUsuario AND idFamilia = @idFamilia");

                datos.SetearParametro("@idUsuario", idUsuario);
                datos.SetearParametro("@idFamilia", idFamilia);
                datos.EjecutarLectura();

                if (datos.Lector.Read())
                {
                    return new UsuarioFamilia
                    {
                        idUsuarioFamilia = (int)datos.Lector["idUsuarioFamilia"],
                        usuario = new Usuario { idUsuario = (int)datos.Lector["idUsuario"] },
                        familia = new Familia { idFamilia = (int)datos.Lector["idFamilia"] },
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

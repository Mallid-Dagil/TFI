using BE;
using DAL.Mapeadores;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Text;
using System.Threading.Tasks;

namespace DAL.AccesoDatos
{
    internal class UsuarioDAO
    {

        public List<Usuario> ObtenerTodo()
        {
            UsuarioMaper usuarioMaper = new UsuarioMaper();
            return usuarioMaper.ObtenerTodo();
        }
        public int Agregar(Usuario usuario)
        {
            Conexion datos = new Conexion();
            try
            {
                // 1) Insertamos SIN DVH definitivo (ponemos un placeholder)
                datos.SetearConsulta(@"
            INSERT INTO Usuario (nombre, apellido, dni, ce, usuario, contrasena, correoElectronico, estadoBloqueado, dvh, idDivision, idIdioma, eliminar, intentoFallido)
            OUTPUT INSERTED.idUsuario
            VALUES (@Nombre, @Apellido, @Dni, @Ce, @Usuario, @Contrasena, @CorreoElectronico, @EstadoBloqueado, @Dvh, @IdDivision, @IdIdioma, @Eliminar, @IntentoFallido)
        ");
                datos.SetearParametro("@Nombre", usuario.nombre);
                datos.SetearParametro("@Apellido", usuario.apellido);
                datos.SetearParametro("@Dni", usuario.dni);
                datos.SetearParametro("@Ce", usuario.ce);
                datos.SetearParametro("@Usuario", usuario.usuario);
                datos.SetearParametro("@CorreoElectronico", usuario.mail);
                datos.SetearParametro("@Contrasena", usuario.contrasena);
                datos.SetearParametro("@EstadoBloqueado", usuario.estadoBloqueado);
                datos.SetearParametro("@Dvh", usuario.dvh ?? "");  // placeholder temporal
                datos.SetearParametro("@IdDivision", usuario.division.idDivision);
                datos.SetearParametro("@IdIdioma", usuario.idIdioma);
                datos.SetearParametro("@Eliminar", usuario.eliminar);
                datos.SetearParametro("@IntentoFallido", usuario.intentoFallido);

                int nuevoId = Convert.ToInt32(datos.EjecutarEscalar());
                return nuevoId;
            }
            finally
            {
                datos.CerrarConexion();
            }
        }


        public Usuario BuscarPorCe(int ce)
        {
            Conexion datos = new Conexion();

            try
            {
                datos.SetearConsulta("SELECT * FROM Usuario WHERE ce = @Ce");
                datos.SetearParametro("@Ce", ce);
                datos.EjecutarLectura();

                if (datos.Lector.Read())
                {
                    Usuario usuario = new Usuario();
                    usuario.idUsuario = (int)datos.Lector["idUsuario"];
                    usuario.nombre = (string)datos.Lector["nombre"];
                    usuario.apellido = (string)datos.Lector["apellido"];
                    usuario.dni = (int)datos.Lector["dni"];
                    usuario.ce = (int)datos.Lector["ce"];
                    usuario.usuario = (string)datos.Lector["usuario"];
                    usuario.contrasena = (string)datos.Lector["contrasena"];
                    usuario.mail = (string)datos.Lector["correoElectronico"];
                    usuario.estadoBloqueado = (bool)datos.Lector["estadoBloqueado"];
                    usuario.dvh = (string)datos.Lector["dvh"];
                    usuario.division = new Division();
                    usuario.division.idDivision = (int)datos.Lector["idDivision"];
                    usuario.eliminar = (bool)datos.Lector["eliminar"];

                    return usuario;
                }

                return null;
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

        public void Eliminar(Usuario usuario)
        {
            Conexion datos = new Conexion();
            try
            {
                datos.SetearConsulta("UPDATE Usuario SET eliminar = 1, dvh = @DVH WHERE idUsuario = @IdUsuario");
                datos.SetearParametro("@DVH", usuario.dvh);
                datos.SetearParametro("@IdUsuario", usuario.idUsuario);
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

        public Usuario BuscarPorId(int idUsuario)
        {
            Conexion datos = new Conexion();
            try
            {
                datos.SetearConsulta("SELECT * FROM Usuario WHERE idUsuario = @IdUsuario");
                datos.SetearParametro("@IdUsuario", idUsuario);
                datos.EjecutarLectura();

                if (datos.Lector.Read())
                {
                    Usuario usuario = new Usuario();
                    usuario.idUsuario = (int)datos.Lector["idUsuario"];
                    usuario.nombre = (string)datos.Lector["nombre"];
                    usuario.apellido = (string)datos.Lector["apellido"];
                    usuario.dni = (int)datos.Lector["dni"];
                    usuario.ce = (int)datos.Lector["ce"];
                    usuario.usuario = (string)datos.Lector["usuario"];
                    usuario.contrasena = (string)datos.Lector["contrasena"];
                    usuario.mail = (string)datos.Lector["correoElectronico"];
                    usuario.estadoBloqueado = (bool)datos.Lector["estadoBloqueado"];
                    usuario.dvh = (string)datos.Lector["dvh"];
                    usuario.division = new Division();
                    usuario.division.idDivision = (int)datos.Lector["idDivision"];
                    usuario.idIdioma = (int)datos.Lector["idIdioma"];
                    usuario.eliminar = (bool)datos.Lector["eliminar"];
                    return usuario;
                }

                return null;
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

        public Usuario BuscarPorDni(int dni)
        {
            Conexion datos = new Conexion();
            try
            {
                datos.SetearConsulta("SELECT * FROM Usuario WHERE dni = @Dni AND eliminar = 0");
                datos.SetearParametro("@Dni", dni);
                datos.EjecutarLectura();

                if (datos.Lector.Read())
                {
                    Usuario usuario = new Usuario();
                    usuario.idUsuario = (int)datos.Lector["idUsuario"];
                    usuario.dni = (int)datos.Lector["dni"];
                    return usuario;
                }
                return null;
            }
            finally
            {
                datos.CerrarConexion();
            }
        }

        public Usuario BuscarPorMail(string mailEncriptado)
        {
            Conexion datos = new Conexion();
            try
            {
                datos.SetearConsulta("SELECT * FROM Usuario WHERE correoElectronico = @Mail AND eliminar = 0");
                datos.SetearParametro("@Mail", mailEncriptado);
                datos.EjecutarLectura();

                if (datos.Lector.Read())
                {
                    Usuario usuario = new Usuario();
                    usuario.idUsuario = (int)datos.Lector["idUsuario"];
                    usuario.mail = (string)datos.Lector["correoElectronico"];
                    return usuario;
                }
                return null;
            }
            finally
            {
                datos.CerrarConexion();
            }
        }

        public void Modificar(Usuario usuario)
        {
            Conexion datos = new Conexion();
            try
            {
                datos.SetearConsulta(@"UPDATE Usuario 
                               SET nombre = @Nombre,
                                   apellido = @Apellido,
                                   dni = @Dni,
                                   ce = @Ce,
                                   correoElectronico = @Mail,
                                   idDivision = @IdDivision,
                                   dvh = @DVH
                               WHERE idUsuario = @IdUsuario");

                datos.SetearParametro("@Nombre", usuario.nombre);
                datos.SetearParametro("@Apellido", usuario.apellido);
                datos.SetearParametro("@Dni", usuario.dni);
                datos.SetearParametro("@Ce", usuario.ce);
                datos.SetearParametro("@Mail", usuario.mail);
                datos.SetearParametro("@IdDivision", usuario.division.idDivision);
                datos.SetearParametro("@DVH", usuario.dvh);
                datos.SetearParametro("@IdUsuario", usuario.idUsuario);

                datos.EjecutarAccion();
            }
            finally
            {
                datos.CerrarConexion();
            }
        }


        public void ActualizarDVV(string tabla, string dvv)
        {
            Conexion datos = new Conexion();
            try
            {
                datos.SetearConsulta(@"
                IF EXISTS (SELECT 1 FROM DvVertical) 
                    UPDATE DvVertical SET dvvUsuario = @DVV 
                ELSE 
                    INSERT INTO DvVertical (dvvUsuario) VALUES (@DVV)");
                datos.SetearParametro("@DVV", dvv);
                datos.EjecutarAccion();
            }
            finally
            {
                datos.CerrarConexion();
            }
        }

        public Usuario Login(string usuario, string contrasena)
        {
            Conexion datos = new Conexion();
            try
            {
                datos.SetearConsulta(@"
                SELECT u.*, i.codigo AS CodigoIdioma
                FROM Usuario u
                INNER JOIN Idioma i ON u.idIdioma = i.idIdioma
                WHERE u.usuario = @Usuario 
                AND u.contrasena = @Contrasena 
                AND u.eliminar = 0");

                datos.SetearParametro("@Usuario", usuario);
                datos.SetearParametro("@Contrasena", contrasena);
                datos.EjecutarLectura();

                if (datos.Lector.Read())
                {
                    Usuario user = new Usuario();
                    user.idUsuario = (int)datos.Lector["idUsuario"];
                    user.nombre = (string)datos.Lector["nombre"];
                    user.apellido = (string)datos.Lector["apellido"];
                    user.usuario = (string)datos.Lector["usuario"];
                    user.contrasena = (string)datos.Lector["contrasena"];
                    user.idIdioma = (int)datos.Lector["idIdioma"];
                    user.intentoFallido = (int)datos.Lector["intentoFallido"];
                    user.estadoBloqueado = (bool)datos.Lector["estadoBloqueado"];
                    return user;
                }
                return null;
            }
            finally
            {
                datos.CerrarConexion();
            }
        }

        public Usuario BuscarPorUsuario(string usuario)
        {
            Conexion datos = new Conexion();
            try
            {
                datos.SetearConsulta("SELECT * FROM Usuario WHERE usuario = @Usuario AND eliminar = 0");
                datos.SetearParametro("@Usuario", usuario);
                datos.EjecutarLectura();

                if (datos.Lector.Read())
                {
                    Usuario user = new Usuario();
                    user.idUsuario = (int)datos.Lector["idUsuario"];
                    user.usuario = (string)datos.Lector["usuario"];
                    user.intentoFallido = (int)datos.Lector["intentoFallido"];
                    user.estadoBloqueado = (bool)datos.Lector["estadoBloqueado"];
                    return user;
                }
                return null;
            }
            finally
            {
                datos.CerrarConexion();
            }
        }

        public void ActualizarIntentos(Usuario usuario)
        {
            Conexion datos = new Conexion();
            try
            {
                datos.SetearConsulta(@"UPDATE Usuario 
                                   SET intentoFallido = @Intentos,
                                       estadoBloqueado = @Bloqueado
                                   WHERE idUsuario = @IdUsuario");
                datos.SetearParametro("@Intentos", usuario.intentoFallido);
                datos.SetearParametro("@Bloqueado", usuario.estadoBloqueado);
                datos.SetearParametro("@IdUsuario", usuario.idUsuario);
                datos.EjecutarAccion();
            }
            finally
            {
                datos.CerrarConexion();
            }
        }

        public void ModificarContrasena(Usuario usuario)
        {
            Conexion datos = new Conexion();
            try
            {
                datos.SetearConsulta(@"UPDATE Usuario 
                               SET contrasena = @Contrasena, dvh = @DVH
                               WHERE idUsuario = @IdUsuario");
                datos.SetearParametro("@Contrasena", usuario.contrasena);
                datos.SetearParametro("@DVH", usuario.dvh);
                datos.SetearParametro("@IdUsuario", usuario.idUsuario);
                datos.EjecutarAccion();
            }
            finally
            {
                datos.CerrarConexion();
            }
        }

        //Asignar Familia a Usuario
        public List<Familia> ObtenerFamilias(int idUsuario)
        {
            List<Familia> lista = new List<Familia>();
            Conexion datos = new Conexion();

            try
            {
                datos.SetearConsulta(
                    "SELECT F.idFamilia, F.nombre, F.dvh, F.eliminar " +
                    "FROM UsuarioFamilia UF " +
                    "INNER JOIN Familia F ON UF.idFamilia = F.idFamilia " +
                    "WHERE UF.idUsuario = @idUsuario AND F.eliminar = 0"
                );
                datos.SetearParametro("@idUsuario", idUsuario);
                datos.EjecutarLectura();

                while (datos.Lector.Read())
                {
                    Familia fam = new Familia();
                    fam.idFamilia = (int)datos.Lector["idFamilia"];
                    fam.nombre = (string)datos.Lector["nombre"];
                    fam.dvh = (string)datos.Lector["dvh"];
                    fam.eliminar = (bool)datos.Lector["eliminar"];
                    lista.Add(fam);
                }
                return lista;
            }
            finally
            {
                datos.CerrarConexion();
            }
        }

        public void ActualizarDVH(int idUsuario, string nuevoDVH)
        {
            Conexion datos = new Conexion();
            try
            {
                datos.SetearConsulta("UPDATE Usuario SET dvh = @dvh WHERE idUsuario = @idUsuario");
                datos.SetearParametro("@dvh", nuevoDVH);
                datos.SetearParametro("@idUsuario", idUsuario);
                datos.EjecutarAccion();
            }
            finally
            {
                datos.CerrarConexion();
            }
        }
    }
}

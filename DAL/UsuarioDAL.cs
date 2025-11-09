using BE;
using DAL.AccesoDatos;
using DAL.Mapeadores;
using Microsoft.SqlServer.Server;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class UsuarioDAL
    {
        UsuarioMaper usuarioMaper = new UsuarioMaper();
        UsuarioDAO usuarioDAO = new UsuarioDAO();
        public List<Usuario> ObtenerTodo()
        {
            return usuarioMaper.ObtenerTodo();
        }

        public int Agregar(Usuario usuario)
        {
            return usuarioDAO.Agregar(usuario);
        }


        public Usuario InicarSesion(string usuario, string contrasena)
        {
            return usuarioDAO.Login(usuario, contrasena);
        }

        public Usuario BuscarPorUsuario(string usuario)
        {
            return usuarioDAO.BuscarPorUsuario(usuario);
        }

        public void ActualizarIntentosFallidos(Usuario usuario)
        {
            usuarioDAO.ActualizarIntentos(usuario);
        }

        public Usuario BuscarPorCE(int ce)
        {
            return usuarioDAO.BuscarPorCe(ce);
        }

        public void Eliminar(Usuario usuario)
        {
            usuarioDAO.Eliminar(usuario);
        }

        public Usuario BuscarPorId(int idUsuario)
        {
            return usuarioDAO.BuscarPorId(idUsuario); // Método en DAO
        }

        public Usuario BuscarPorDni(int dni)
        {
            return usuarioDAO.BuscarPorDni(dni);
        }

        public Usuario BuscarPorMail(string mailEncriptado)
        {
            return usuarioDAO.BuscarPorMail(mailEncriptado);
        }

        public void Modificar(Usuario usuario)
        {
            usuarioDAO.Modificar(usuario);
        }
        public void ActualizarDVV(string tabla, string dvv)
        {
            usuarioDAO.ActualizarDVV(tabla, dvv);
        }

        public void ModificarContrasena(Usuario usuario)
        {
            usuarioDAO.ModificarContrasena(usuario);
        }

        //Familias
        public List<Familia> ObtenerFamilias(int idUsuario)
        {
            return usuarioDAO.ObtenerFamilias(idUsuario);
        }

        public List<Usuario> ObtenerTotalidad()
        {
            return usuarioMaper.ObtenerTotalidad();
        }

        public string ObtenerDVV(string tabla)
        {
            return usuarioMaper.ObtenerDVV(tabla);
        }

        public void ActualizarDVH(int idUsuario, string nuevoDVH)
        {
           usuarioDAO.ActualizarDVH(idUsuario, nuevoDVH);
        }
    }
}

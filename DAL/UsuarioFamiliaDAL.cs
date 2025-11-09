using BE;
using DAL.AccesoDatos;
using DAL.Mapeadores;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class UsuarioFamiliaDAL
    {
        private UsuarioFamiliaDAO usuarioFamiliaDAO = new UsuarioFamiliaDAO();
        private UsuarioFamiliaMaper usuarioFamiliaMaper = new UsuarioFamiliaMaper();
        private PatenteDAL patenteDAL = new PatenteDAL();

        public int Agregar(UsuarioFamilia uf)
        {
            return usuarioFamiliaDAO.Agregar(uf);
        }

        public List<UsuarioFamilia> ObtenerUsuariosConFamilia()
        {
            return usuarioFamiliaMaper.ObtenerUsuariosConFamilia();
        }

        public bool PatentesQuedarianHuerfanasAlQuitarFamilia(int idUsuario, int idFamilia)
        {
            return usuarioFamiliaDAO.PatentesQuedarianHuerfanasAlQuitarFamilia(idUsuario, idFamilia);
        }

        public bool PatenteCubiertaPorOtroUsuario(int idPatente, int idUsuarioExcluir)
        {
            return usuarioFamiliaDAO.PatenteCubiertaPorOtroUsuario(idPatente, idUsuarioExcluir);
        }


        public void Eliminar(int idUsuario, int idFamilia)
        {
            usuarioFamiliaDAO.Eliminar(idUsuario, idFamilia);
        }

        public bool ExisteUsuarioFamilia(int idUsuario, int idFamilia)
        {
            return usuarioFamiliaDAO.ExisteUsuarioFamilia(idUsuario, idFamilia);
        }

        public void ActualizarDVV(string tabla, string dvv)
        {
            usuarioFamiliaDAO.ActualizarDVV(tabla, dvv);
        }

        public List<UsuarioFamilia> ObtenerTodo()
        {
            return usuarioFamiliaMaper.ObtenerTodo();
        }

        public void ActualizarDVH(int idUsuario, int idFamilia, string nuevoDVH)
        {
            usuarioFamiliaDAO.ActualizarDVH(idUsuario, idFamilia, nuevoDVH);
        }

        public UsuarioFamilia ObtenerPorUsuarioYFamilia(int idUsuario, int idFamilia)
        {
            return usuarioFamiliaMaper.ObtenerPorUsuarioYFamilia(idUsuario, idFamilia);
        }

        public string ObtenerDVV(string tabla)
        {
            return usuarioFamiliaMaper.ObtenerDVV(tabla);
        }
    }
}

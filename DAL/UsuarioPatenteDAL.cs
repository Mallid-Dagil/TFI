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
    public class UsuarioPatenteDAL
    {
        UsuarioPatenteDAO usuarioPatenteDAO = new UsuarioPatenteDAO();
        UsuarioPatenteMaper usurioPatenteMaper = new UsuarioPatenteMaper();
        public int Agregar(UsuarioPatente up)
        {
            return usuarioPatenteDAO.Agregar(up);
        }


        public bool ExistePatenteUsuario(int idUsuario, int idPatente)
        {
            return usuarioPatenteDAO.ExistePatenteUsuario(idUsuario, idPatente);
        }

        public int ContarUsuariosConPatente(int idPatente, int idUsuarioExcluir)
        {
           return usuarioPatenteDAO.ContarUsuariosConPatente(idPatente, idUsuarioExcluir);
        }

        public void EliminarLogico(int idUsuario, int idPatente)
        {
            usuarioPatenteDAO.EliminarLogico(idUsuario, idPatente);
        }

        public bool PatenteQuedaHuerfana(int idPatente, int idUsuarioExcluir)
        {
            return usuarioPatenteDAO.PatenteQuedaHuerfana(idPatente, idUsuarioExcluir);
        }

        public bool PatenteQuedaHuerfanaFamilia(int idPatente, int idFamilia, int idUsuarioExcluido)
        {
            return usuarioPatenteDAO.PatenteQuedaHuerfanaPraFamilia(idPatente, idFamilia, idUsuarioExcluido);
        }

        public int ContarTitularesOtrosUsuarios(int idPatente, int idUsuarioExcluir)
        {
            return usuarioPatenteDAO.ContarTitularesOtrosUsuarios(idPatente, idUsuarioExcluir);
        }

        public bool UsuarioPoseePatenteIndirecta(int idUsuario, int idPatente)
        {
            return usuarioPatenteDAO.UsuarioPoseePatenteIndirecta(idUsuario, idPatente);
        }

        public bool PatenteQuedaHuerfanaUsuario(int idPatente, int idUsuarioExcluir)
        {
            return usuarioPatenteDAO.PatenteQuedaHuerfanaUsuario(idPatente, idUsuarioExcluir);
        }

        public List<UsuarioPatente> ObtenerTodo()
        {
            return usurioPatenteMaper.ObtenerTodo();
        }

        public void ActualizarDVV(string tabla, string dvv)
        {
            usuarioPatenteDAO.ActualizarDVV(tabla, dvv);
        }

        public void ActualizarDVH(int idUsuario, int idPatente, string nuevoDVH)
        {
            usuarioPatenteDAO.ActualizarDVH(idUsuario, idPatente, nuevoDVH);
        }

        public UsuarioPatente ObtenerPorUsuarioYPatente(int idUsuario, int idPatente)
        {
            return usurioPatenteMaper.ObtenerPorUsuarioYPatente(idUsuario, idPatente);
        }

        public string ObtenerDVV(string tabla)
        {
            return usurioPatenteMaper.ObtenerDVV(tabla);
        }
    }
}

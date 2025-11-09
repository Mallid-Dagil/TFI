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
    public class PatenteDAL
    {
        PatenteDAO patenteDAO = new PatenteDAO();
        PatenteMaper patenteMaper = new PatenteMaper();

        public List<Patente> ObtenerTodo()
        {
            return patenteMaper.ObtenerTodo();
        }

        public void Agregar(Patente patente)
        {
            patenteDAO.Agregar(patente);
        }

        public Patente ObtenerPorId(int idPatente)
        {
            return patenteMaper.ObtenerPorId(idPatente);
        }

        public void ActualizarDVV(string tabla, string dvv)
        {
            patenteDAO.ActualizarDVV(tabla, dvv);
        }

        public Patente ObtenerPorNombre(string nombre)
        {
            return patenteMaper.ObtenerPorNombre(nombre);
        }

        public List<Patente> ObtenerPatentesPorFamilia(int idUsuario)
        {
            return patenteMaper.ObtenerPatentesPorFamilia(idUsuario);
        }

        public List<Patente> ObtenerPatentesDirectas(int idUsuario)
        {
            return patenteMaper.ObtenerPatentesDirectas(idUsuario);
        }

        public bool ExistePatenteAsignadaPorFamilia(int idPatente)
        {
            return patenteMaper.ExistePatenteAsignadaPorFamilia(idPatente);
        }

        public List<Patente> ObtenerPatentesDeFamilia(int idFamilia)
        {
            return patenteMaper.ObtenerPatentesDeFamilia(idFamilia);
        }

        public void Modificar(Patente patente)
        {
            patenteDAO.Modificar(patente);
        }
    }
}

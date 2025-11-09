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
    public class FamiliaPatenteDAL
    {
        private FamiliaPatenteDAO familiaPatenteDAO = new FamiliaPatenteDAO();
        private FamiliaPatenteMaper familiaPatenteMaper = new FamiliaPatenteMaper();

        public int Agregar(FamiliaPatente familiaPatente)
        {
            return familiaPatenteDAO.Agregar(familiaPatente);
        }

        public List<FamiliaPatente> ObtenerTodo()
        {
            return familiaPatenteMaper.ObtenerTodo();
        }

        public void Eliminar(int idFamilia, int idPatente)
        {
            familiaPatenteDAO.Eliminar(idFamilia, idPatente);
        }

        public void ActualizarDVV(string tabla, string dvv)
        {
            familiaPatenteDAO.ActualizarDVV(tabla, dvv);
        }

        public List<int> ObtenerPatentesPorFamilia(int idFamilia)
        {
            return familiaPatenteMaper.ObtenerPatentesPorFamilia(idFamilia);
        }

        public bool ExistePatenteEnOtraFamilia(int idPatente, int idFamiliaActual)
        {
            return familiaPatenteDAO.ExistePatenteEnOtraFamilia(idPatente, idFamiliaActual);
        }

        public void ActualizarDVH(int idFamilia, int idPatente, string nuevoDVH)
        {
            familiaPatenteDAO.ActualizarDVH(idFamilia, idPatente, nuevoDVH);
        }

        public void ActualizarDVH(int idFamiliaPatente, string nuevoDVH)
        {
            familiaPatenteDAO.ActualizarDVH(idFamiliaPatente, nuevoDVH);
        }

        public FamiliaPatente ObtenerPorFamiliaYPatente(int idFamilia, int idPatente)
        {
            return familiaPatenteMaper.ObtenerPorFamiliaYPatente(idFamilia, idPatente);
        }
        public string ObtenerDVV(string tabla)
        {
            return familiaPatenteMaper.ObtenerDVV(tabla);
        }
    }
}

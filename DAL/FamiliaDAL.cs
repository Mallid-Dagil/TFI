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
    public class FamiliaDAL
    {
        FamiliaDAO familiaDAO = new FamiliaDAO();
        FamiliaMaper familiaMaper = new FamiliaMaper();

        public List<Familia> ObtenerTodo()
        {
            return familiaMaper.ObtenerTodo();
        }

        public void Agregar(Familia familia)
        {
            familiaDAO.Agregar(familia);
        }

        public void ActualizarDVV(string tabla, string dvv)
        {
            familiaDAO.ActualizarDVV(tabla, dvv);
        }

        public Familia ObtenerPorId(int idFamilia)
        {
           return familiaMaper.ObtenerPorId(idFamilia);
        }

        public List<Patente> ObtenerPatentes(int idFamilia)
        {
           return familiaDAO.ObtenerPatentes(idFamilia);
        }

        public void Eliminar(int idFamilia)
        {
            familiaDAO.Eliminar(idFamilia);
        }

        public Familia ObtenerPorNombre(string nombre)
        {
            return familiaMaper.ObtenerPorNombre(nombre);
        }

        public void ActualizarDVH(int idFamilia, string nuevoDVH)
        {
            familiaDAO.ActualizarDVH(idFamilia, nuevoDVH);
        }

    }
}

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
    public class BitacoraDAL
    {
        BitacoraDAO bitacoraDAO = new BitacoraDAO();
        BitacoraMaper bitacoraMaper = new BitacoraMaper();

        public List<Bitacora> ObtenerTodo()
        {
            return bitacoraMaper.ObtenerTodo();
        }

        public void Agregar(Bitacora bitacora)
        {
            bitacoraDAO.Agregar(bitacora);
        }

        public void ActualizarDVV(string dvv)
        {
            bitacoraDAO.ActualizarDVV(dvv);
        }

        public List<Bitacora> Buscar(DateTime? desde, DateTime? hasta, string usuario, int? criticidad)
        {
            return bitacoraMaper.Buscar(desde, hasta, usuario, criticidad);
        }
    }
}

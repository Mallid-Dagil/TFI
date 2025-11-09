using BE;
using DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BLL
{
    public class BitacoraBLL
    {

        private BitacoraDAL bitacoraDAL = new BitacoraDAL();
        private SeguridadBLL seguridad = new SeguridadBLL();

        public List<Bitacora> ObtenerTodo()
        {
            var lista = bitacoraDAL.ObtenerTodo();
            foreach (var item in lista)
            {
                item.detalle = seguridad.Desencriptar(item.detalle);
            }
            return lista;
        }   

        public void Agregar(string detalle, int criticidad, int idUsuario)
        {
            Bitacora bitacora = new Bitacora();
            bitacora.fechaHora = DateTime.Now;
            bitacora.detalle = seguridad.Encriptar(detalle);
            bitacora.criticidad = criticidad;

            if (idUsuario > 0) // solo asignar si existe
            {
                bitacora.usuario = new Usuario();
                bitacora.usuario.idUsuario = idUsuario;
            }
            else
            {
                bitacora.usuario = null; // acá va NULL en la FK
            }

            string datos = $"{bitacora.idBitacora}|{bitacora.fechaHora}|{bitacora.detalle}|{bitacora.criticidad}|{idUsuario}";
            bitacora.dvh = seguridad.CalcularDVH(datos);

            bitacoraDAL.Agregar(bitacora);
            ActualizarDVV();
        }

        public List<Bitacora> Buscar(DateTime? desde, DateTime? hasta, string usuario, int? criticidad)
        {
            var lista = bitacoraDAL.Buscar(desde, hasta, usuario, criticidad);

            // Desencriptar los detalles
            foreach (var item in lista)
            {
                item.detalle = seguridad.Desencriptar(item.detalle);
            }

            return lista;
        }


        private void ActualizarDVV()
        {
            List<Bitacora> bitacoras = ObtenerTodo();
            List<string> dvhs = bitacoras.Select(b => b.dvh).ToList();
            string dvv = seguridad.CalcularDVV(dvhs);
            bitacoraDAL.ActualizarDVV(dvv);
        }
    }
}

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
    public class PatenteBLL
    {
        private PatenteDAL patenteDAL = new PatenteDAL();
        private SeguridadBLL seguridad = new SeguridadBLL();
        private BitacoraBLL bitacoraBLL = new BitacoraBLL();

        public List<Patente> Listar()
        {
            var lista = patenteDAL.ObtenerTodo();
            foreach (var item in lista)
            {
                item.nombre = seguridad.Desencriptar(item.nombre);
            }
            return lista;
        }

        public string ObtenerNombrePorId(int idPatente)
        {
            var patente = patenteDAL.ObtenerPorId(idPatente);
            return seguridad.Desencriptar(patente.nombre);
        }


        public void Agregar(Patente patente, int idUsuarioLogueado)
        {
            string nombre = patente.nombre.Trim();

            // 🔍 Verificar si ya existe una patente con ese nombre
            var existente = ObtenerPorNombre(nombre);
            if (existente != null)
                throw new Exception($"Ya existe una patente con el nombre '{nombre}'.");

            // 🔐 Encriptar y preparar para guardar
            patente.nombre = seguridad.Encriptar(nombre);
            patente.eliminar = false;

            string datos = $"{patente.idPatente}|{patente.nombre}|{patente.eliminar}";
            patente.dvh = seguridad.CalcularDVH(datos);

            patenteDAL.Agregar(patente);
            ActualizarDVV();

            bitacoraBLL.Agregar($"Se dio de alta la patente '{nombre}'", 2, idUsuarioLogueado);
        }

        public void Modificar(Patente patente, int idUsuarioLogueado)
        {
            string nombre = patente.nombre.Trim();

            // 🔍 Verificar duplicado
            var existente = ObtenerPorNombre(nombre);
            if (existente != null && existente.idPatente != patente.idPatente)
                throw new Exception($"Ya existe una patente con el nombre '{nombre}'.");

            // 🔐 Encriptar y recalcular DVH
            patente.nombre = seguridad.Encriptar(nombre);
            patente.eliminar = false;

            string datos = $"{patente.idPatente}|{patente.nombre}|{patente.eliminar}";
            patente.dvh = seguridad.CalcularDVH(datos);

            patenteDAL.Modificar(patente);
            ActualizarDVV();

            bitacoraBLL.Agregar($"Se modificó la patente '{nombre}'", 2, idUsuarioLogueado);
        }

        private void ActualizarDVV()
        {
            List<Patente> patentes = Listar();
            List<string> dvhs = patentes.Select(p => p.dvh).ToList();
            string dvv = seguridad.CalcularDVV(dvhs);
            patenteDAL.ActualizarDVV("Patente", dvv);
        }

        //Metodo nuevo si no funciona se elimina
        public Patente ObtenerPorNombre(string nombreDesencriptado)
        {
            string nombreEncriptado = seguridad.Encriptar(nombreDesencriptado);

            var patente = patenteDAL.ObtenerPorNombre(nombreEncriptado);
            if (patente != null)
            {
                // Desencriptamos antes de devolver
                patente.nombre = seguridad.Desencriptar(patente.nombre);
            }
            return patente;
        }
    }
}

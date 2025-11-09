using BE;
using DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class FamiliaBLL
    {
        private FamiliaDAL familiaDAL = new FamiliaDAL();
        private SeguridadBLL seguridad = new SeguridadBLL();
        private BitacoraBLL bitacoraBLL = new BitacoraBLL();
        private UsuarioPatenteDAL usuarioPatenteDAL = new UsuarioPatenteDAL();

        public List<Familia> Listar()
        {
            var lista = familiaDAL.ObtenerTodo();
            foreach (var item in lista)
            {
                item.nombre = seguridad.Desencriptar(item.nombre);
            }
            return lista;
        }

        public void Agregar(Familia familia, int idUsuarioLogueado)
        {
            string nombre = familia.nombre.Trim();

            // 🔍 Verificar si ya existe una familia con ese nombre (activa o eliminada)
            var existente = ObtenerPorNombre(nombre);
            if (existente != null)
                throw new Exception($"Ya existe una familia con el nombre '{nombre}'.");

            // 🔐 Encriptar y calcular DVH
            familia.nombre = seguridad.Encriptar(nombre);
            familia.eliminar = false;

            string datos = $"{familia.idFamilia}|{familia.nombre}|{familia.eliminar}";
            familia.dvh = seguridad.CalcularDVH(datos);

            // 💾 Guardar
            familiaDAL.Agregar(familia);
            ActualizarDVV();

            // 🧾 Registrar en bitácora
            bitacoraBLL.Agregar($"Se dio de alta la familia '{nombre}'", 2, idUsuarioLogueado);
        }

        public void EliminarLogicoConValidacion(int idFamilia, int idUsuarioLogueado)
        {
            FamiliaDAL familiaDAL = new FamiliaDAL();
            PatenteBLL patenteBLL = new PatenteBLL();

            // 🔹 Obtenemos todas las patentes asociadas a la familia
            List<Patente> patentesDeFamilia = familiaDAL.ObtenerPatentes(idFamilia);

            foreach (var patente in patentesDeFamilia)
            {
                // Validamos si esta patente quedaría huérfana al eliminar la familia
                bool quedaHuerfana = usuarioPatenteDAL.PatenteQuedaHuerfanaFamilia(patente.idPatente, idFamilia, idUsuarioLogueado);

                if (quedaHuerfana)
                {
                    string nombrePatente = patenteBLL.ObtenerNombrePorId(patente.idPatente);
                    throw new Exception($"No se puede eliminar la familia porque la patente '{nombrePatente}' quedaría sin usuarios asignados.");
                }
            }

            // 🔹 Si llegamos hasta acá, todas las patentes están asignadas correctamente a otros usuarios o familias
            familiaDAL.Eliminar(idFamilia);

            // 🔹 Actualizar DVH de la familia eliminada lógicamente
            var familiaEliminada = familiaDAL.ObtenerPorId(idFamilia);
            string datos = $"{familiaEliminada.idFamilia}|{familiaEliminada.nombre}|{familiaEliminada.eliminar}";
            string nuevoDVH = seguridad.CalcularDVH(datos);
            familiaDAL.ActualizarDVH(idFamilia, nuevoDVH);

            // 🔹 Recalcular DVV general de la tabla Familia

            // Recalculamos DVV
            ActualizarDVV();

            // Registramos en bitácora
            string nombreFamilia = ObtenerNombrePorId(idFamilia);
            bitacoraBLL.Agregar($"Se eliminó lógicamente la familia '{nombreFamilia}'", 3, idUsuarioLogueado);
        }

        public Familia ObtenerPorNombre(string nombreDesencriptado)
        {
            string nombreEncriptado = seguridad.Encriptar(nombreDesencriptado);
            var familia = familiaDAL.ObtenerPorNombre(nombreEncriptado);

            if (familia != null)
                familia.nombre = seguridad.Desencriptar(familia.nombre);

            return familia;
        }

        public string ObtenerNombrePorId(int idFamilia)
        {
            var familia = familiaDAL.ObtenerPorId(idFamilia);
            return seguridad.Desencriptar(familia.nombre);
        }


        private void ActualizarDVV()
        {
            List<Familia> familias = Listar();
            List<string> dvhs = familias.Select(f => f.dvh).ToList();
            string dvv = seguridad.CalcularDVV(dvhs);
            familiaDAL.ActualizarDVV("Familia", dvv);
        }
    }
}

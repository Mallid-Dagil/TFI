using BE;
using DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class FamiliaPatenteBLL
    {
        private FamiliaPatenteDAL familiaPatenteDAL = new FamiliaPatenteDAL();
        private SeguridadBLL seguridad = new SeguridadBLL();
        private BitacoraBLL bitacoraBLL = new BitacoraBLL();
        private FamiliaBLL familiaBLL = new FamiliaBLL();
        private PatenteBLL patenteBLL = new PatenteBLL();
        private UsuarioPatenteDAL usuarioPatenteDal = new UsuarioPatenteDAL();

        public void Agregar(int idFamilia, int idPatente, int idUsuarioLogueado)
        {
            FamiliaPatente familiaPatente = new FamiliaPatente
            {
                familia = new Familia { idFamilia = idFamilia },
                patente = new Patente { idPatente = idPatente },
                eliminar = false
            };

            // 1️⃣ Insertamos y obtenemos el ID generado
            int idGenerado = familiaPatenteDAL.Agregar(familiaPatente);

            // 2️⃣ Calculamos DVH con el ID real y usando 1/0
            string datos = $"{idGenerado}|{idFamilia}|{idPatente}|{(familiaPatente.eliminar ? 1 : 0)}";
            string dvh = seguridad.CalcularDVH(datos);

            // 3️⃣ Actualizamos el DVH en la base
            familiaPatenteDAL.ActualizarDVH(idGenerado, dvh);

            // 4️⃣ Actualizamos DVV general
            ActualizarDVV();

            //Recuperamos nombres
            string nombreFamilia = familiaBLL.ObtenerNombrePorId(idFamilia);
            string nombrePatente = patenteBLL.ObtenerNombrePorId(idPatente);

            bitacoraBLL.Agregar($"Se asoció la patente '{nombrePatente}' a la familia '{nombreFamilia}'", 2, idUsuarioLogueado);
        }

        public List<int> ObtenerPatentesPorFamilia(int idFamilia)
        {
            return familiaPatenteDAL.ObtenerPatentesPorFamilia(idFamilia);
        }

        public bool EliminarPatenteDeFamilia(int idFamilia, int idPatente, int idUsuarioLogueado)
        {

            // 🔍 Primero validamos desde BLL con más contexto
            var usuariosConEsaPatente = usuarioPatenteDal.ContarTitularesOtrosUsuarios(idPatente, idUsuarioLogueado);

            // Obtenemos si la patente está asignada a otros usuarios por otra familia
            bool existeEnOtraFamilia = familiaPatenteDAL.ExistePatenteEnOtraFamilia(idPatente, idFamilia);

            if (usuariosConEsaPatente == 0 && !existeEnOtraFamilia)
                throw new Exception("No se puede eliminar la patente: quedaría sin usuarios asignados.");

            // 🔍 Luego, validamos nuevamente con el método DAO (validación de integridad)
            bool quedaHuerfana = usuarioPatenteDal.PatenteQuedaHuerfanaFamilia(idPatente, idFamilia, idUsuarioLogueado);
            if (quedaHuerfana)
                throw new Exception("La patente quedaría huérfana al quitarla de esta familia.");

            // 🔧 Si pasa todas las validaciones, se elimina
            familiaPatenteDAL.Eliminar(idFamilia, idPatente);


            // 🔢 Recalcular DVH del registro eliminado
            var registro = familiaPatenteDAL.ObtenerPorFamiliaYPatente(idFamilia, idPatente);
            if (registro != null)
            {
                string datos = $"{registro.idFamiliaPatente}|{registro.familia.idFamilia}|{registro.patente.idPatente}|{(true ? 1 : 0)}";
                string nuevoDVH = seguridad.CalcularDVH(datos);
                familiaPatenteDAL.ActualizarDVH(registro.idFamiliaPatente, nuevoDVH);
            }

            ActualizarDVV();

            // Bitácora
            string nombreFamilia = familiaBLL.ObtenerNombrePorId(idFamilia);
            string nombrePatente = patenteBLL.ObtenerNombrePorId(idPatente);
            bitacoraBLL.Agregar($"Se eliminó la patente '{nombrePatente}' de la familia '{nombreFamilia}'", 3, idUsuarioLogueado);

            return true;
        }


        private void ActualizarDVV()
        {
            List<FamiliaPatente> familiaPatentes = familiaPatenteDAL.ObtenerTodo();
            List<string> dvhs = familiaPatentes.Select(fp => fp.dvh).ToList();
            string dvv = seguridad.CalcularDVV(dvhs);
            familiaPatenteDAL.ActualizarDVV("FamiliaPatente", dvv);
        }
    }
}

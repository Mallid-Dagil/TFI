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
    public class UsuarioPatenteBLL
    {
        private UsuarioPatenteDAL usuarioPatenteDAL = new UsuarioPatenteDAL();
        private SeguridadBLL seguridad = new SeguridadBLL();
        private BitacoraBLL bitacoraBLL = new BitacoraBLL();
        private PatenteDAL patenteDAL = new PatenteDAL();

        public void AsignarPatentePorNombre(int idUsuario, string nombrePatentePlano, int idUsuarioLogueado)
        {
            string nombreEncriptado = seguridad.Encriptar(nombrePatentePlano);
            Patente patente = patenteDAL.ObtenerPorNombre(nombreEncriptado);
            if (patente == null)
                throw new Exception($"La patente con nombre '{nombrePatentePlano}' no existe.");

            if (usuarioPatenteDAL.ExistePatenteUsuario(idUsuario, patente.idPatente))
                return; // Ya la tiene asignada

            UsuarioPatente up = new UsuarioPatente
            {
                usuario = new Usuario { idUsuario = idUsuario },
                patente = new Patente { idPatente = patente.idPatente },
                eliminar = false
            };

            string datosTemp = $"{up.idUsuarioPatente}|{idUsuario}|{patente.idPatente}|{(up.eliminar ? 1 : 0)}";
            up.dvh = seguridad.CalcularDVH(datosTemp);

            // Insertar y obtener ID real
            int nuevoId = usuarioPatenteDAL.Agregar(up);
            up.idUsuarioPatente = nuevoId;

            // Recalcular DVH con ID correcto
            string datosDef = $"{up.idUsuarioPatente}|{idUsuario}|{patente.idPatente}|{(up.eliminar ? 1 : 0)}";
            string dvhDef = seguridad.CalcularDVH(datosDef);
            usuarioPatenteDAL.ActualizarDVH(idUsuario, patente.idPatente, dvhDef);
            up.dvh = dvhDef;

            // Actualizar DVV global
            ActualizarDVV();

            bitacoraBLL.Agregar(
                $"Se asignó la patente '{nombrePatentePlano}' al usuario '{idUsuario}'",
                2,
                idUsuarioLogueado
            );
        }

        //Si no funciona eliminar
        public bool EliminarPatenteDeUsuario(int idUsuario, int idPatente, int idUsuarioLogueado)
        {
            // Paso 1️⃣: Verificar si el usuario actual todavía mantiene la patente de forma indirecta (por familia)
            bool laTieneIndirectamente = usuarioPatenteDAL.UsuarioPoseePatenteIndirecta(idUsuario, idPatente);

            // Paso 2️⃣: Contar cuántos otros usuarios (distintos al actual) la tienen
            int titularesOtros = usuarioPatenteDAL.ContarTitularesOtrosUsuarios(idPatente, idUsuario);

            // Si ningún otro la tiene y el usuario actual tampoco la mantiene indirectamente => quedaría huérfana
            if (titularesOtros == 0 && !laTieneIndirectamente)
                throw new Exception("No se puede eliminar la patente porque quedaría sin titulares en el sistema.");

            // Si pasa la validación, eliminar la asignación directa
            usuarioPatenteDAL.EliminarLogico(idUsuario, idPatente);

            // 🔹 Recuperamos el registro para incluir idUsuarioPatente en el cálculo del DVH
            var usuarioPatente = usuarioPatenteDAL.ObtenerPorUsuarioYPatente(idUsuario, idPatente);
            if (usuarioPatente != null)
            {
                string datos = $"{usuarioPatente.idUsuarioPatente}|{usuarioPatente.usuario.idUsuario}|{usuarioPatente.patente.idPatente}|{(true ? 1 : 0)}";
                string nuevoDVH = seguridad.CalcularDVH(datos);
                usuarioPatenteDAL.ActualizarDVH(idUsuario, idPatente, nuevoDVH);
            }

            ActualizarDVV();


            bitacoraBLL.Agregar(
                $"Se eliminó la patente '{idPatente}' del usuario '{idUsuario}'",
                3,
                idUsuarioLogueado
            );

            return true;
        }

        private void ActualizarDVV()
        {
            List<UsuarioPatente> usuarioPatente = usuarioPatenteDAL.ObtenerTodo();
            List<string> dvhs = usuarioPatente.Select(fp => fp.dvh).ToList();
            string dvv = seguridad.CalcularDVV(dvhs);
            usuarioPatenteDAL.ActualizarDVV("UsuarioPatente", dvv);
        }
    }
}

using BE;
using DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class UsuarioFamiliaBLL
    {
        SeguridadBLL seguridad = new SeguridadBLL();
        UsuarioFamiliaDAL usuarioFamiliaDAL = new UsuarioFamiliaDAL();
        BitacoraBLL bitacoraBLL = new BitacoraBLL();
        UsuarioDAL usuarioDAL = new UsuarioDAL();
        FamiliaDAL familiaDAL = new FamiliaDAL();
         PatenteDAL patenteDAL = new PatenteDAL();
        UsuarioPatenteDAL usuarioPatenteDAL = new UsuarioPatenteDAL();
        public void AsignarFamilia(int idUsuario, int idFamilia, int idUsuarioLogueado)
        {
            UsuarioFamilia usuarioFamilia = new UsuarioFamilia
            {
                usuario = new Usuario { idUsuario = idUsuario },
                familia = new Familia { idFamilia = idFamilia },
                eliminar = false
            };

            // DVH temporal (idUsuarioFamilia todavía 0)
            string datosTemp = $"{usuarioFamilia.idUsuarioFamilia}|{idUsuario}|{idFamilia}|{(usuarioFamilia.eliminar ? 1 : 0)}";
            usuarioFamilia.dvh = seguridad.CalcularDVH(datosTemp);

            // Insertar y obtener ID real
            int nuevoId = usuarioFamiliaDAL.Agregar(usuarioFamilia);
            usuarioFamilia.idUsuarioFamilia = nuevoId;

            // Recalcular DVH con el ID correcto
            string datosDef = $"{usuarioFamilia.idUsuarioFamilia}|{idUsuario}|{idFamilia}|{(usuarioFamilia.eliminar ? 1 : 0)}";
            string dvhDef = seguridad.CalcularDVH(datosDef);
            usuarioFamiliaDAL.ActualizarDVH(idUsuario, idFamilia, dvhDef);
            usuarioFamilia.dvh = dvhDef;

            // Actualizar DVV global
            ActualizarDVV();

            string apellidoUsuario = usuarioDAL.BuscarPorId(idUsuario).apellido;
            string nombreFamilia = seguridad.Desencriptar(familiaDAL.ObtenerPorId(idFamilia).nombre);

            bitacoraBLL.Agregar($"Se asignó la familia '{nombreFamilia}' al usuario '{apellidoUsuario}'", 2, idUsuarioLogueado);


        }

        public List<UsuarioFamilia> ObtenerUsuariosConFamilia()
        {
            var usuariosConFamilia = usuarioFamiliaDAL.ObtenerUsuariosConFamilia();
            foreach (var uf in usuariosConFamilia)
                uf.familia.nombre = seguridad.Desencriptar(uf.familia.nombre);

            return usuariosConFamilia;
        }

        public void EliminarFamilia(int idUsuario, int idFamilia, int idUsuarioLogueado)
        {
            // 🔹 Obtenemos todas las patentes asociadas a la familia
            var patentesFamilia = patenteDAL.ObtenerPatentesDeFamilia(idFamilia);

            // 🔹 Validamos una por una si quedarían huérfanas
            foreach (var patente in patentesFamilia)
            {
                bool quedaHuerfana = usuarioPatenteDAL.PatenteQuedaHuerfanaFamilia(patente.idPatente, idFamilia, idUsuario);

                Console.WriteLine($"[DEBUG] Patente {patente.idPatente} quedaHuerfana={quedaHuerfana}");

                if (quedaHuerfana)
                {
                    string nombrePlano = patente.nombre;
                    try { nombrePlano = seguridad.Desencriptar(nombrePlano); } catch { }

                    throw new Exception(
                        $"No se puede eliminar la familia: la patente '{nombrePlano}' quedaría huérfana."
                    );
                }
            }

            // 🔹 Si ninguna patente queda huérfana, eliminamos
            new UsuarioFamiliaDAL().Eliminar(idUsuario, idFamilia);


            //Recalcular DVH
            var usuarioFamilia = usuarioFamiliaDAL.ObtenerPorUsuarioYFamilia(idUsuario, idFamilia);

            if (usuarioFamilia != null)
            {
                // Forzamos coherencia: el registro ahora debe estar marcado como eliminado
                usuarioFamilia.eliminar = true;

                // 🔹 4. Recalculamos DVH con formato estandarizado (1/0)
                string datos = $"{usuarioFamilia.idUsuarioFamilia}|{usuarioFamilia.usuario.idUsuario}|{usuarioFamilia.familia.idFamilia}|{(usuarioFamilia.eliminar ? 1 : 0)}";
                string nuevoDVH = seguridad.CalcularDVH(datos);

                usuarioFamiliaDAL.ActualizarDVH(idUsuario, idFamilia, nuevoDVH);
            }

            // 🔹 5. Recalcular DVV global (una sola vez y al final)
            ActualizarDVV();

            // 🔹 Registrar en bitácora
            string nombreFamilia = seguridad.Desencriptar(familiaDAL.ObtenerPorId(idFamilia).nombre);
            string apellidoUsuario = usuarioDAL.BuscarPorId(idUsuario).apellido;

            bitacoraBLL.Agregar(
                $"Se eliminó la familia '{nombreFamilia}' del usuario '{apellidoUsuario}'",
                3,
                idUsuarioLogueado
            );
        }

        private void ActualizarDVV()
        {
            List<UsuarioFamilia> usuarioFamilias = usuarioFamiliaDAL.ObtenerTodo();
            List<string> dvhs = usuarioFamilias.Select(fp => fp.dvh).ToList();
            string dvv = seguridad.CalcularDVV(dvhs);
            usuarioFamiliaDAL.ActualizarDVV("UsuarioFamilia", dvv);
        }
    }
}

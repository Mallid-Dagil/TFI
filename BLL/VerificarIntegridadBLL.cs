using DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class VerificarIntegridadBLL
    {
        private SeguridadBLL seguridad = new SeguridadBLL();
        private BitacoraBLL bitacoraBLL = new BitacoraBLL();
        public bool VerificarIntegridadTotal(int idUsuarioLogueado)
        {
            bool todoOk = true;
            StringBuilder errores = new StringBuilder();

            try
            {
                if (!VerificarTablaUsuario(idUsuarioLogueado))
                {
                    todoOk = false;
                    errores.AppendLine("Tabla Usuario");
                }
            }
            catch (Exception ex)
            {
                todoOk = false;
                errores.AppendLine($"Error en Tabla Usuario → {ex.Message}");
            }

            try
            {
                if (!VerificarUsuarioPatente(idUsuarioLogueado))
                {
                    todoOk = false;
                    errores.AppendLine("Tabla UsuarioPatente");
                }
            }
            catch (Exception ex)
            {
                todoOk = false;
                errores.AppendLine($"Error en Tabla UsuarioPatente → {ex.Message}");
            }

            try
            {
                if (!VerificarUsuarioFamilia(idUsuarioLogueado))
                {
                    todoOk = false;
                    errores.AppendLine("Tabla UsuarioFamilia");
                }
            }
            catch (Exception ex)
            {
                todoOk = false;
                errores.AppendLine($"Error en Tabla UsuarioFamilia → {ex.Message}");
            }

            try
            {
                if (!VerificarTablaFamiliaPatente(idUsuarioLogueado))
                {
                    todoOk = false;
                    errores.AppendLine("Tabla FamiliaPatente");
                }
            }
            catch (Exception ex)
            {
                todoOk = false;
                errores.AppendLine($"Error en Tabla FamiliaPatente → {ex.Message}");
            }

            if (!todoOk)
            {
                bitacoraBLL.Agregar(
                    $"⚠️ Se detectaron inconsistencias de integridad en las siguientes tablas: {errores}",
                    4, // tipo de evento: advertencia / integridad
                    idUsuarioLogueado
                );
            }

            return todoOk;
        }

        private bool VerificarTablaUsuario(int idUsuarioLogueado)
        {
            UsuarioDAL usuarioDAL = new UsuarioDAL();
            var listaUsuarios = usuarioDAL.ObtenerTotalidad();
            List<string> dvhsRecalculados = new List<string>();
            bool tablaOk = true;

            foreach (var usuario in listaUsuarios)
            {
                string datos = $"{usuario.idUsuario}|{usuario.nombre}|{usuario.apellido}|{usuario.dni}|{usuario.ce}|{usuario.usuario}|{usuario.contrasena}|{usuario.mail}|{usuario.estadoBloqueado}|{usuario.division.idDivision}|{usuario.idIdioma}|{usuario.eliminar}|{usuario.intentoFallido}";
                string recalculado = seguridad.CalcularDVH(datos).Trim();
                string almacenado = usuario.dvh?.Trim() ?? "";

                dvhsRecalculados.Add(recalculado);

                if (!string.Equals(almacenado, recalculado, StringComparison.Ordinal))
                {
                    tablaOk = false;

                    bitacoraBLL.Agregar(
                        $"Inconsistencia DVH → Tabla: Usuario | ID: {usuario.idUsuario} | ValorBD: {almacenado} | Recalculado: {recalculado}",
                        4,
                        idUsuarioLogueado
                    );

                    usuarioDAL.ActualizarDVH(usuario.idUsuario, recalculado);
                }
            }

            // 🔹 Verificamos DVV
            string dvvReCalculado = seguridad.CalcularDVV(dvhsRecalculados);
            string dvvGuardado = usuarioDAL.ObtenerDVV("Usuario")?.Trim() ?? "";

            if (!string.Equals(dvvReCalculado, dvvGuardado, StringComparison.Ordinal))
            {
                tablaOk = false;
                bitacoraBLL.Agregar(
                    $"Inconsistencia DVV → Tabla: Usuario | ValorBD: {dvvGuardado} | Recalculado: {dvvReCalculado}",
                    4,
                    idUsuarioLogueado
                );

                usuarioDAL.ActualizarDVV("Usuario", dvvReCalculado);
            }

            return tablaOk;
        }

        private bool VerificarUsuarioPatente(int idUsuarioLogueado)
        {
            UsuarioPatenteDAL usuarioPatenteDAL = new UsuarioPatenteDAL();
            var listaUsuarioPatente = usuarioPatenteDAL.ObtenerTodo();
            List<string> dvhsRecalculados = new List<string>();
            bool tablaOk = true;

            foreach (var usuarioPatente in listaUsuarioPatente)
            {
                // 🔹 Estandarizamos formato
                string datos = $"{usuarioPatente.idUsuarioPatente}|{usuarioPatente.usuario.idUsuario}|{usuarioPatente.patente.idPatente}|{(usuarioPatente.eliminar ? 1 : 0)}";

                string recalculado = seguridad.CalcularDVH(datos).Trim();
                string almacenado = usuarioPatente.dvh?.Trim() ?? "";

                dvhsRecalculados.Add(recalculado);

                // Si el DVH no coincide, lo corregimos
                if (!string.Equals(almacenado, recalculado, StringComparison.Ordinal))
                {
                    tablaOk = false;

                    bitacoraBLL.Agregar(
                        $"Inconsistencia DVH → Tabla: UsuarioPatente | ID: {usuarioPatente.idUsuarioPatente} | ValorBD: {almacenado} | Recalculado: {recalculado}",
                        4,
                        idUsuarioLogueado
                    );

                    // ✅ Actualizamos el DVH en BD
                    usuarioPatenteDAL.ActualizarDVH(usuarioPatente.usuario.idUsuario, usuarioPatente.patente.idPatente, recalculado);
                }
            }

            // 🔹 Recalculamos el DVV usando todos los DVH corregidos
            string dvvReCalculado = seguridad.CalcularDVV(dvhsRecalculados);
            string dvvGuardado = usuarioPatenteDAL.ObtenerDVV("UsuarioPatente")?.Trim() ?? "";

            if (!string.Equals(dvvReCalculado, dvvGuardado, StringComparison.Ordinal))
            {
                tablaOk = false;
                bitacoraBLL.Agregar(
                    $"Inconsistencia DVV → Tabla: UsuarioPatente | ValorBD: {dvvGuardado} | Recalculado: {dvvReCalculado}",
                    4,
                    idUsuarioLogueado
                );

                // ✅ Actualizamos el DVV real recién al final
                usuarioPatenteDAL.ActualizarDVV("UsuarioPatente", dvvReCalculado);
            }

            return tablaOk;
        }

        private bool VerificarUsuarioFamilia(int idUsuarioLogueado)
        {
            UsuarioFamiliaDAL usuarioFamiliaDAL = new UsuarioFamiliaDAL();
            var listaUsuarioFamilia = usuarioFamiliaDAL.ObtenerTodo();
            List<string> dvhsRecalculados = new List<string>();
            bool tablaOk = true;

            foreach (var usuarioFamilia in listaUsuarioFamilia)
            {
                string datos = $"{usuarioFamilia.idUsuarioFamilia}|{usuarioFamilia.usuario.idUsuario}|{usuarioFamilia.familia.idFamilia}|{(usuarioFamilia.eliminar ? 1 : 0)}";

                string recalculado = seguridad.CalcularDVH(datos).Trim();
                string almacenado = usuarioFamilia.dvh?.Trim() ?? "";

                dvhsRecalculados.Add(recalculado);

                if (!string.Equals(almacenado, recalculado, StringComparison.Ordinal))
                {
                    tablaOk = false;
                    bitacoraBLL.Agregar(
                        $"Inconsistencia DVH → Tabla: UsuarioFamilia | ID: {usuarioFamilia.idUsuarioFamilia} | ValorBD: {almacenado} | Recalculado: {recalculado}",
                        4,
                        idUsuarioLogueado
                    );
                    usuarioFamiliaDAL.ActualizarDVH(usuarioFamilia.usuario.idUsuario, usuarioFamilia.familia.idFamilia, recalculado);
                }
            }

            string dvvReCalculado = seguridad.CalcularDVV(dvhsRecalculados);
            string dvvGuardado = usuarioFamiliaDAL.ObtenerDVV("UsuarioFamilia")?.Trim() ?? "";

            if (!string.Equals(dvvReCalculado, dvvGuardado, StringComparison.Ordinal))
            {
                tablaOk = false;
                bitacoraBLL.Agregar(
                    $"Inconsistencia DVV → Tabla: UsuarioFamilia | ValorBD: {dvvGuardado} | Recalculado: {dvvReCalculado}",
                    4,
                    idUsuarioLogueado
                );
                usuarioFamiliaDAL.ActualizarDVV("UsuarioFamilia", dvvReCalculado);
            }

            return tablaOk;
        }

        public bool VerificarTablaFamiliaPatente(int idUsuarioLogueado)
        {
            FamiliaPatenteDAL familiaPatenteDAL = new FamiliaPatenteDAL();
            var listaFamiliaPatente = familiaPatenteDAL.ObtenerTodo();
            List<string> dvhsRecalculados = new List<string>();
            bool tablaOk = true;

            foreach (var familiaPatente in listaFamiliaPatente)
            {
                string datos = $"{familiaPatente.idFamiliaPatente}|{familiaPatente.familia.idFamilia}|{familiaPatente.patente.idPatente}|{(familiaPatente.eliminar ? 1 : 0)}";
                string recalculado = seguridad.CalcularDVH(datos);
                string almacenado = familiaPatente.dvh?.Trim() ?? "";

                // 🔹 Agregamos SIEMPRE el DVH que corresponde (recalculado)
                dvhsRecalculados.Add(recalculado);

                if (!string.Equals(almacenado, recalculado, StringComparison.Ordinal))
                {
                    tablaOk = false;
                    bitacoraBLL.Agregar(
                        $"Inconsistencia DVH detectada → Tabla: FamiliaPatente | ID: {familiaPatente.idFamiliaPatente} | ValorBD: {almacenado} | Recalculado: {recalculado}",
                        4,
                        idUsuarioLogueado
                    );

                    familiaPatenteDAL.ActualizarDVH(familiaPatente.idFamiliaPatente, recalculado);
                }
            }

            // 🔹 Verificamos DVV con TODOS los DVH
            string dvvReCalculado = seguridad.CalcularDVV(dvhsRecalculados);
            string dvvGuardado = familiaPatenteDAL.ObtenerDVV("FamiliaPatente")?.Trim() ?? "";

            if (!string.Equals(dvvReCalculado, dvvGuardado, StringComparison.Ordinal))
            {
                tablaOk = false;
                bitacoraBLL.Agregar(
                    $"Inconsistencia DVV detectada → Tabla: FamiliaPatente | ValorBD: {dvvGuardado} | Recalculado: {dvvReCalculado}",
                    4,
                    idUsuarioLogueado
                );
                familiaPatenteDAL.ActualizarDVV("FamiliaPatente", dvvReCalculado);
            }

            return tablaOk;
        }

    }
}

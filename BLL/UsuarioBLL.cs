using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms.VisualStyles;
using BE;
using DAL;


namespace BLL
{
    public class UsuarioBLL 
    {
        private UsuarioDAL dal = new UsuarioDAL();
        private SeguridadBLL seguridad = new SeguridadBLL();
        private PatenteDAL patenteDAL = new PatenteDAL();
        private UsuarioPatenteDAL usuarioPatenteDAL = new UsuarioPatenteDAL();
        private PatenteBLL patenteBLL = new PatenteBLL();
        public void Agregar(Usuario usuario, int idUsuarioLogueado)
        {
            usuario.usuario = seguridad.Encriptar(usuario.dni.ToString());
            usuario.contrasena = seguridad.EncriptacionIrreversible(usuario.dni.ToString());
            usuario.mail = seguridad.Encriptar(usuario.mail);
            usuario.estadoBloqueado = false;
            usuario.intentoFallido = 0;
            usuario.idIdioma = 1;
            usuario.eliminar = false;

            string datosTemp = $"{usuario.idUsuario}|{usuario.nombre}|{usuario.apellido}|{usuario.dni}|{usuario.ce}|{usuario.usuario}|{usuario.contrasena}|{usuario.mail}|{usuario.estadoBloqueado}|{usuario.division.idDivision}|{usuario.idIdioma}|{usuario.eliminar}|{usuario.intentoFallido}";
            usuario.dvh = seguridad.CalcularDVH(datosTemp);

            // 1) Insertar y obtener el nuevo ID
            int nuevoId = dal.Agregar(usuario);
            usuario.idUsuario = nuevoId;

            // 2) Recalcular DVH con el ID real y actualizarlo
            string datosDef = $"{usuario.idUsuario}|{usuario.nombre}|{usuario.apellido}|{usuario.dni}|{usuario.ce}|{usuario.usuario}|{usuario.contrasena}|{usuario.mail}|{usuario.estadoBloqueado}|{usuario.division.idDivision}|{usuario.idIdioma}|{usuario.eliminar}|{usuario.intentoFallido}";
            string dvhDef = seguridad.CalcularDVH(datosDef);
            dal.ActualizarDVH(usuario.idUsuario, dvhDef);
            usuario.dvh = dvhDef;

            // 3) Actualizar DVV
            ActualizarDVV();

            // Registrar en bitácora
            BitacoraBLL bitacoraBLL = new BitacoraBLL();
            bitacoraBLL.Agregar($"Se dio de alta al usuario {usuario.apellido} DNI: {usuario.dni}", 2, idUsuarioLogueado);
        }

        public Usuario BuscarPorCE(int ce)
        {
            return dal.BuscarPorCE(ce);
        }

        public List<Usuario> ObtenerTodo()
        {
            return dal.ObtenerTodo();
        }

        public Usuario BuscarPorDni(int dni)
        {
            return dal.BuscarPorDni(dni);
        }

        public Usuario BuscarPorMail(string mail)
        {
            string mailEncriptado = seguridad.Encriptar(mail);
            return dal.BuscarPorMail(mailEncriptado);
        }

        public Usuario BuscarPorId(int idUsuario)
        {
            return dal.BuscarPorId(idUsuario);
        }

        public void Eliminar(int idUsuario, int idUsuarioLogueado)
        {
            // 1️⃣ Buscar usuario
            Usuario usuario = dal.BuscarPorId(idUsuario);
            if (usuario == null)
                throw new Exception("No se encontró el usuario a eliminar.");

            // 2️⃣ Regla: no eliminar si es el único usuario activo
            var usuariosActivos = dal.ObtenerTodo().Where(u => !u.eliminar).ToList();
            if (usuariosActivos.Count <= 1)
                throw new Exception("No se puede eliminar al único usuario activo del sistema.");

            // 3️⃣ Reunir todas las patentes (directas + heredadas)
            var patentesUsuario = ObtenerTodasLasPatentesDelUsuario(idUsuario);
            if (patentesUsuario.Count > 0)
            {
                List<string> huerfanas = new List<string>();

                foreach (var p in patentesUsuario)
                {
                    // 👉 Lógica de negocio: pregunta a la capa DAO si esa patente quedaría huérfana
                    bool quedaHuerfana = usuarioPatenteDAL.PatenteQuedaHuerfanaUsuario(p.idPatente, idUsuario);

                    if (quedaHuerfana)
                    {
                        string nombrePlano;
                        try { nombrePlano = seguridad.Desencriptar(p.nombre); }
                        catch { nombrePlano = p.nombre; }

                        huerfanas.Add(nombrePlano);
                    }
                }

                // Si hay al menos una patente huérfana → no se elimina el usuario
                if (huerfanas.Any())
                {
                    string lista = string.Join(", ", huerfanas);
                    throw new Exception(
                        $"No se puede eliminar el usuario porque las siguientes patentes quedarían sin asignar: {lista}");
                }
            }

            // 4️⃣ Eliminación lógica + DVH/DVV + Bitácora
            usuario.eliminar = true;

            string datosDVH = $"{usuario.idUsuario}|{usuario.nombre}|{usuario.apellido}|{usuario.dni}|{usuario.ce}|{usuario.usuario}|{usuario.contrasena}|{usuario.mail}|{usuario.estadoBloqueado}|{usuario.division.idDivision}|{usuario.idIdioma}|{usuario.eliminar}|{usuario.intentoFallido}";
            usuario.dvh = seguridad.CalcularDVH(datosDVH);

            dal.Eliminar(usuario);
            ActualizarDVV();

            BitacoraBLL bitacora = new BitacoraBLL();
            bitacora.Agregar($"Se eliminó al usuario {usuario.apellido} DNI: {usuario.dni}", 2, idUsuarioLogueado);
        }


        public void Modificar(Usuario usuario, int idUsuarioLogueado)
        {
            // Encriptar mail antes de guardar
            usuario.mail = seguridad.Encriptar(usuario.mail);

            // Recalcular DVH
            string datos = $"{usuario.idUsuario}|{usuario.nombre}|{usuario.apellido}|{usuario.dni}|{usuario.ce}|{usuario.usuario}|{usuario.contrasena}|{usuario.mail}|{usuario.estadoBloqueado}|{usuario.division.idDivision}|{usuario.idIdioma}|{usuario.eliminar}|{usuario.intentoFallido}";
            usuario.dvh = seguridad.CalcularDVH(datos);

            dal.Modificar(usuario);

            ActualizarDVV();

            //Registra Bitacora
            BitacoraBLL bitacoraBLL = new BitacoraBLL();
            bitacoraBLL.Agregar($"Se modificó al usuario {usuario.nombre} {usuario.apellido} DNI: {usuario.dni}", 2, idUsuarioLogueado);
        }

        public string DesencriptarMail(string mailEncriptado)
        {
            return seguridad.Desencriptar(mailEncriptado);
        }


        private void ActualizarDVV()
        {
            List<Usuario> usuarios = ObtenerTodo();
            List<string> dvhs = usuarios.Select(u => u.dvh).ToList();
            string dvv = seguridad.CalcularDVV(dvhs);
            dal.ActualizarDVV("Usuario", dvv);
        }

        public Usuario IniciarSesion(string usuario, string contrasena)
        {
            string usuarioEnc = seguridad.Encriptar(usuario);
            string contrasenaEnc = seguridad.EncriptacionIrreversible(contrasena);

            Usuario user = dal.InicarSesion(usuarioEnc, contrasenaEnc);

            BitacoraBLL bitacoraBLL = new BitacoraBLL();

            if (user == null)
            {
                // No coincide -> incrementar intentos
                Usuario userExistente = dal.BuscarPorUsuario(usuarioEnc);

                if (userExistente != null && !userExistente.estadoBloqueado)
                {
                    userExistente.intentoFallido++;

                    if (userExistente.intentoFallido >= 3)
                        userExistente.estadoBloqueado = true;

                    dal.ActualizarIntentosFallidos(userExistente);

                    // 🔹 Registrar intento fallido en bitácora
                    bitacoraBLL.Agregar(
                        $"Intento fallido de inicio de sesión",
                        2,
                        userExistente.idUsuario
                    );
                }
                else
                {
                    // 🔹 Usuario no existe
                    bitacoraBLL.Agregar(
                        $"Intento fallido de inicio de sesión con usuario inexistente",
                        2,
                        0 // No hay usuario válido en BD
                    );
                }

                return null;
            }
            else
            {
                // Si está bloqueado, devolvemos el objeto
                if (user.estadoBloqueado)
                {
                    bitacoraBLL.Agregar(
                        $"El usuario {user.usuario} intentó iniciar sesión estando bloqueado",
                        2,
                        user.idUsuario
                    );

                    return user;
                }

                // Login correcto -> resetear intentos
                user.intentoFallido = 0;
                dal.ActualizarIntentosFallidos(user);

                // 🔹 Registrar inicio exitoso
                bitacoraBLL.Agregar(
                    $"Inicio de sesión exitoso del usuario",
                    1,
                    user.idUsuario
                );

                return user;
            }
        }

        public void DesbloquearUsuario(int idUsuario, int idUsuarioLogueado)
        {
            Usuario usuario = dal.BuscarPorId(idUsuario);

            if (usuario != null)
            {
                usuario.intentoFallido = 0;
                usuario.estadoBloqueado = false;
                dal.ActualizarIntentosFallidos(usuario);

                //Registrar en bitácora
                BitacoraBLL bitacoraBLL = new BitacoraBLL();
                bitacoraBLL.Agregar($"Se desbloqueó al usuario {usuario.apellido} DNI: {usuario.dni}", 2, idUsuarioLogueado);
            }
        }

        public bool CambiarContrasena(int idUsuario, string contrasenaActual, string nuevaContrasena, int idUsuarioLogueado)
        {
            SeguridadBLL seguridad = new SeguridadBLL();
            Usuario usuario = dal.BuscarPorId(idUsuario);

            if (usuario == null) return false;

            // Verificar contraseña actual
            string contrasenaActualEnc = seguridad.EncriptacionIrreversible(contrasenaActual);
            if (usuario.contrasena != contrasenaActualEnc)
                return false;

            // Guardar nueva contraseña encriptada
            string nuevaEnc = seguridad.EncriptacionIrreversible(nuevaContrasena);
            usuario.contrasena = nuevaEnc;

            // Recalcular DVH
            string datosDVH = $"{usuario.idUsuario}|{usuario.nombre}|{usuario.apellido}|{usuario.dni}|{usuario.ce}|{usuario.usuario}|{usuario.contrasena}|{usuario.mail}|{usuario.estadoBloqueado}|{usuario.division.idDivision}|{usuario.idIdioma}|{usuario.eliminar}|{usuario.intentoFallido}";
            usuario.dvh = seguridad.CalcularDVH(datosDVH);

            dal.ModificarContrasena(usuario);

            ActualizarDVV();

            // Registrar en bitácora
            BitacoraBLL bitacoraBLL = new BitacoraBLL();
            bitacoraBLL.Agregar($"El usuario cambió su contraseña", 1, idUsuarioLogueado);

            return true;
        }


        public List<Patente> ObtenerPatentesDirectas(int idUsuario)
        {
            var patentes = patenteDAL.ObtenerPatentesDirectas(idUsuario);

            // 🔹 Imitamos la lógica de las heredadas: desencriptar todas al final
            List<Patente> resultado = new List<Patente>();
            foreach (var p in patentes)
            {
                p.nombre = seguridad.Desencriptar(p.nombre);
                resultado.Add(p);
            }

            return resultado;
        }

        public List<Patente> ObtenerPatentesConFamilias(int idUsuario)
        {
            List<Patente> patentes = new List<Patente>();

            patentes.AddRange(patenteDAL.ObtenerPatentesDirectas(idUsuario));
            patentes.AddRange(patenteDAL.ObtenerPatentesPorFamilia(idUsuario));

            patentes = patentes
                .GroupBy(p => p.idPatente)
                .Select(g => g.First())
                .ToList();

            foreach (var p in patentes)
            {
                p.nombre = seguridad.Desencriptar(p.nombre);
            }

            return patentes;
        }

        public List<Patente> ObtenerPatentesPrioridadDirectas(int idUsuario)
        {
            var todas = new List<Patente>();

            // Directas
            var directas = patenteDAL.ObtenerPatentesDirectas(idUsuario);
            todas.AddRange(directas);

            // Heredadas
            var heredadas = patenteDAL.ObtenerPatentesPorFamilia(idUsuario);
            todas.AddRange(heredadas);

            // Eliminar duplicados
            todas = todas
                .GroupBy(p => p.idPatente)
                .Select(g => g.First())
                .ToList();

            // Desencriptar todas
            foreach (var p in todas)
                p.nombre = seguridad.Desencriptar(p.nombre);

            return todas;
        }

        //Eliminar si no funcion
        private List<Patente> ObtenerTodasLasPatentesDelUsuario(int idUsuario)
        {
            var directas = patenteDAL.ObtenerPatentesDirectas(idUsuario) ?? new List<Patente>();
            var heredadas = patenteDAL.ObtenerPatentesPorFamilia(idUsuario) ?? new List<Patente>();

            return directas
                .Concat(heredadas)
                .GroupBy(p => p.idPatente)
                .Select(g => g.First())
                .ToList();
        }
    }
}

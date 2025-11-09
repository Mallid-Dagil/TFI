using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TrabajoFinal
{
    internal static class Ayuda
    {
        public static void MostrarAyuda(string tema)
        {
            string mensaje = "";

            switch (tema)
            {
                case "Menu":
                    mensaje = "Es el menú principal del programa. Desde aquí puedes acceder a diferentes funcionalidades, como crear usuarios, generar patentes, realizar cambios de contraseña, acceder a la bitacora, realizar copia de seguridad y Cambiar el idioma ";
                    break;

                case "Usuario":
                    mensaje = "En este formulario se crean, eliminan, modifican y desbloquean Usuarios.";
                    break;

                case "Departamento":
                    mensaje = "En este formulario se crean, eliminan y modifican departamentos pertenecientes a una subdireccion.";
                    break;

                case "Division":
                    mensaje = "En este formulario se crean, eliminan y modifican divisiones pertenecientes a una subdireccion y departamento.";
                    break;

                case "Subdireccion":
                    mensaje = "En este formulario se crean, eliminan y modifican Subdirecciones.";
                    break;

                case "Bitacora":
                    mensaje = "En este formulario, se ven todos los movimientos que un usuario realizo en el sistema y se puede genrar un reporte del mismo.";
                    break;

                case "Backup":
                    mensaje = "Desde aquí se pueden generar y restaurar copias de seguridad.";
                    break;

                case "Patentes":
                    mensaje = "En este formulario se pueden crerar patentes nuevas para el sisema.";
                    break;

                case "Familia":
                    mensaje = "En este formulario se pueden crear nuevas Familias para el sistema y asignarles las patentes correspondientes.";
                    break;

                case "Asignar permisos a usuario":
                    mensaje = "En este formulario se pueden asignar permisos de manera directa o a traves de una familia.";
                    break;

                case "Idioma":
                    mensaje = "Este formulario permite modificar el idioma del sistema, pudiendo alternar entre español e ingles.";
                    break;

                case "Cambio de Contraseña":
                    mensaje = "Este formulario permite cambiar la contraseña de usuario.";
                    break;

                default:
                    mensaje = "Ayuda general del sistema. Presione F1 en otros módulos para más información.";
                    break;
            }

            MessageBox.Show(mensaje, "Ayuda - " + tema, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}

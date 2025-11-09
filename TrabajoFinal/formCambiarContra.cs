using BE;
using BLL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TrabajoFinal
{
    public partial class formCambiarContra : Form
    {
        private formMenu formMenu; // Referencia al Formulario anterior
        private Usuario usuarioLogueado;
        private UsuarioBLL usuarioBLL = new UsuarioBLL();
        public formCambiarContra(formMenu f1, Usuario user)
        {
            InitializeComponent();
            formMenu = f1;
            usuarioLogueado = user;
        }

        private bool ValidarContrasena(string contrasena)
        {
            if (contrasena.Length < 8)
                return false;

            bool tieneMayuscula = contrasena.Any(char.IsUpper);
            bool tieneMinuscula = contrasena.Any(char.IsLower);
            bool tieneNumero = contrasena.Any(char.IsDigit);

            return tieneMayuscula && tieneMinuscula && tieneNumero;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            string actual = txtContarsena.Text.Trim();
            string nueva = txtNuevaContra.Text.Trim();
            string confirmar = txtRepetirNuevaContra.Text.Trim();

            // Validaciones
            if (string.IsNullOrEmpty(actual) || string.IsNullOrEmpty(nueva) || string.IsNullOrEmpty(confirmar))
            {
                MessageBox.Show("⚠️ Debe completar todos los campos.");
                return;
            }

            if (nueva != confirmar)
            {
                MessageBox.Show("⚠️ Las contraseñas nuevas no coinciden.");
                return;
            }

            if (!ValidarContrasena(nueva))
            {
                MessageBox.Show("⚠️ La contraseña debe tener mínimo 6 caracteres, una mayúscula, una minúscula y un número.");
                return;
            }

            // Intentar cambiar la contraseña
            bool ok = usuarioBLL.CambiarContrasena(usuarioLogueado.idUsuario, actual, nueva, usuarioLogueado.idUsuario);

            if (ok)
            {
                MessageBox.Show("✅ Contraseña cambiada con éxito.");
            }
            else
            {
                MessageBox.Show("❌ La contraseña actual no es correcta.");
            }
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            formMenu.Show();
            this.Close();
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.F1)
            {
                Ayuda.MostrarAyuda("Cambio de Contraseña"); // Cambiá el texto según el formulario
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }
    }
}

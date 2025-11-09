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
    public partial class formIniciarSesion : Form
    {
        private UsuarioBLL usuarioBLL = new UsuarioBLL();
        public formIniciarSesion()
        {
            InitializeComponent();
        }

        private void btnAcceder_Click(object sender, EventArgs e)
        {
            string usuario = txtUsuario.Text.Trim();
            string contrasena = txtContrasena.Text.Trim();

            Usuario user = usuarioBLL.IniciarSesion(usuario, contrasena);

            if (user != null)
            {
                if (user.estadoBloqueado)
                {
                    MessageBox.Show("⚠️ El usuario está bloqueado por demasiados intentos fallidos.");
                    return;
                }

                // 🔹 Verificar integridad completa de la BD antes de abrir el menú
                VerificarIntegridadBLL verificador = new VerificarIntegridadBLL();
                bool integridadOk = verificador.VerificarIntegridadTotal(user.idUsuario);

                if (!integridadOk)
                {
                    MessageBox.Show("⚠️ Se detectaron inconsistencias en la base de datos. Fueron corregidas automáticamente. Revise la bitácora.",
                                    "Verificación de integridad",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Warning);
                }

                MessageBox.Show("✅ Bienvenido " + user.nombre);

                formMenu menu = new formMenu(user);
                menu.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("❌ Usuario o contraseña incorrectos.");
            }

        }

        private void formIniciarSesion_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }
    }
}

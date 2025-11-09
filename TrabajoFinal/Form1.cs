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
    public partial class formMenu : Form
    {
        private Usuario usuarioLogueado;
        private UsuarioBLL usuarioBLL = new UsuarioBLL();
        public formMenu(Usuario usuario)
        {
            InitializeComponent();
            usuarioLogueado = usuario;
        }

        public int GetIdUsuarioLogueado()
        {
            return usuarioLogueado.idUsuario;
        }

        private void btnAdminUsuario_Click(object sender, EventArgs e)
        {
            formAdminUsuario administrarUsuario = new formAdminUsuario(this, usuarioLogueado);
            administrarUsuario.Show();
            this.Hide();
        }

        private void btnAdministrarDireccion_Click(object sender, EventArgs e)
        {
            formAdministrarDireccion administrarDireccion = new formAdministrarDireccion(this, usuarioLogueado);
            administrarDireccion.Show();
            this.Hide();
        }

        private void btnAdministrarPatenteFamilia_Click(object sender, EventArgs e)
        {
            formAdministrarPatenteFamilia administrarpatenteFamilia = new formAdministrarPatenteFamilia(this, usuarioLogueado);
            administrarpatenteFamilia.Show();
            this.Hide();
        }

        private void formMenu_Load(object sender, EventArgs e)
        {
            this.Text = "Menú principal - " + usuarioLogueado.nombre;

            var permisos = usuarioBLL.ObtenerPatentesPrioridadDirectas(usuarioLogueado.idUsuario);

            //Habilitar o deshabilitar botones según los permisos del usuario
            btnAdminUsuario.Enabled = permisos.Any(p => p.nombre == "Usuario");
            btnAdministrarDireccion.Enabled = permisos.Any(p => p.nombre == "Direccion");
            btnBitacora.Enabled = permisos.Any(p => p.nombre == "Bitacora");
            btnBackup.Enabled = permisos.Any(p => p.nombre == "Backup");
            btnAdministrarPatenteFamilia.Enabled = permisos.Any(p => p.nombre == "Permisos");

            // Registrar en Bitácora
            BitacoraBLL bitacoraBLL = new BitacoraBLL();
            bitacoraBLL.Agregar(
                $"El usuario '{usuarioLogueado.nombre}' inició sesión con {permisos.Count} permisos.",
                1,
                usuarioLogueado.idUsuario);
        }

        private void btnBitacora_Click(object sender, EventArgs e)
        {
            formBitacora bitacora = new formBitacora(this);
            bitacora.Show();
            this.Hide();
        }

        private void btnCambiarContra_Click(object sender, EventArgs e)
        {
            formCambiarContra cambiarContra = new formCambiarContra(this, usuarioLogueado);
            cambiarContra.Show();
            this.Hide();
        }

        private void btnCerrarSesion_Click(object sender, EventArgs e)
        {
            // Registrar en Bitácora
            BitacoraBLL bitacoraBLL = new BitacoraBLL();
            bitacoraBLL.Agregar($"El usuario cerró sesión", 1, usuarioLogueado.idUsuario);

            // Mostrar el formulario de inicio de sesión
            formIniciarSesion login = new formIniciarSesion();
            login.Show();

            // Cerrar el menú actual
            this.Close();
        }

        private void btnBackup_Click(object sender, EventArgs e)
        {
            formCopiaSeguridad copoiaSeguridad = new formCopiaSeguridad(this, usuarioLogueado);
            copoiaSeguridad.Show();
            this.Hide();
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.F1)
            {
                Ayuda.MostrarAyuda("Menu"); // Cambiá el texto según el formulario
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }
    }
}

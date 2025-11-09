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
    public partial class formAdministrarPatenteFamilia : Form
    {
        private formMenu formMenu;
        private Usuario usuarioLogueado;
        private UsuarioBLL usuarioBLL = new UsuarioBLL();
        public formAdministrarPatenteFamilia(formMenu f1, Usuario user)
        {
            InitializeComponent();
            formMenu = f1;
            usuarioLogueado = user;
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            formMenu.Show();
            this.Close();
        }

        private void btnGestionarPatente_Click(object sender, EventArgs e)
        {
            formGestionarPatente GestionarPatente = new formGestionarPatente(this, usuarioLogueado);
            GestionarPatente.Show();
            this.Hide();
        }

        private void btnGestionarFamilia_Click(object sender, EventArgs e)
        {
            formGestionarFamilia GestionarFamilia = new formGestionarFamilia(this, usuarioLogueado);
            GestionarFamilia.Show();
            this.Hide();
        }

        private void btnAsignarPermisosUsuario_Click(object sender, EventArgs e)
        {
            formGestionarPatenteFamiliaUsuario gestionarPatenteFamiliaUsuario = new formGestionarPatenteFamiliaUsuario(this, usuarioLogueado);
            gestionarPatenteFamiliaUsuario.Show();
            this.Hide();
        }

        private void formAdministrarPatenteFamilia_Load(object sender, EventArgs e)
        {
            var permisos = usuarioBLL.ObtenerPatentesPrioridadDirectas(usuarioLogueado.idUsuario);

            //Habilitar o deshabilitar botones según los permisos del usuario
            btnGestionarPatente.Enabled = permisos.Any(p => p.nombre == "Gestionar Patente");
            btnGestionarFamilia.Enabled = permisos.Any(p => p.nombre == "Gestionar Familia");
            btnAsignarPermisosUsuario.Enabled = permisos.Any(p => p.nombre == "Asignar Permisos a Usuario");
        }
    }
}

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
    public partial class formAdministrarDireccion : Form
    {
        private formMenu formMenu;
        private Usuario usuarioLogueado;
        private UsuarioBLL usuarioBLL = new UsuarioBLL();
        public formAdministrarDireccion(formMenu f1, Usuario user)
        {
            InitializeComponent();
            formMenu = f1;
            usuarioLogueado = user;
        }

        private void formAdministrarDireccion_Load(object sender, EventArgs e)
        {
            var permisos = usuarioBLL.ObtenerPatentesPrioridadDirectas(usuarioLogueado.idUsuario);
            btnSubdireccion.Enabled = permisos.Any(p => p.nombre == "Subdireccion");
            btnDepartamento.Enabled = permisos.Any(p => p.nombre == "Departamento");
            btnDivision.Enabled = permisos.Any(p => p.nombre == "Division");

            // Registrar en Bitácora
            BitacoraBLL bitacoraBLL = new BitacoraBLL();
            bitacoraBLL.Agregar(
                $"El usuario '{usuarioLogueado.nombre}' ingreso al Administrar Direccion.",
                1,
                usuarioLogueado.idUsuario);
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            formMenu.Show();
            this.Close();
        }

        private void btnSubdireccion_Click(object sender, EventArgs e)
        {
            formAdministrarSubdireccion administrarSubdireccion =
                new formAdministrarSubdireccion(this, usuarioLogueado);
            administrarSubdireccion.Show();
            this.Hide();
        }

        private void btnDepartamento_Click(object sender, EventArgs e)
        {
            formAdministrarDepartamento administrarDepartamento =
                new formAdministrarDepartamento(this, usuarioLogueado);
            administrarDepartamento.Show();
            this.Hide();
        }

        private void btnDivision_Click(object sender, EventArgs e)
        {
            formAdministrarDivision administrarDivision =
                new formAdministrarDivision(this, usuarioLogueado);
           administrarDivision.Show();
            this.Hide();    
        }
    }
}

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
    public partial class formGestionarPatente : Form
    {
        private formAdministrarPatenteFamilia administrarPatenteFamilia;
        private Usuario usuarioLogueado;
        private PatenteBLL patenteBLL = new PatenteBLL();
        private int? patenteSeleccionadaId = null;
        private UsuarioBLL usuarioBLL = new UsuarioBLL();
        public formGestionarPatente(formAdministrarPatenteFamilia f1, Usuario user)
        {
            InitializeComponent();
            administrarPatenteFamilia = f1;
            usuarioLogueado = user;
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            administrarPatenteFamilia.Show();
            this.Close();
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("Debe ingresar un nombre para la patente.");
                return;
            }

            Patente nuevaPatente = new Patente();
            nuevaPatente.nombre = txtNombre.Text.Trim();

            try
            {
                patenteBLL.Agregar(nuevaPatente, usuarioLogueado.idUsuario);
                MessageBox.Show("Patente agregada correctamente.");
                CargarPatentes();
                txtNombre.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al agregar la patente: " + ex.Message);
            }
        }

        private void CargarPatentes()
        {
            dgvPatente.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            var listarPatentes = patenteBLL.Listar();

            dgvPatente.DataSource = null;
            dgvPatente.DataSource = listarPatentes;
            dgvPatente.Columns["dvh"].Visible = false;
            dgvPatente.Columns["eliminar"].Visible = false;
            dgvPatente.Columns["idPatente"].Visible = false;
        }

        private void formGestionarPatente_Load(object sender, EventArgs e)
        {
            var permisos = usuarioBLL.ObtenerPatentesPrioridadDirectas(usuarioLogueado.idUsuario);
            //Habilitar o deshabilitar botones según los permisos del usuario
            btnAgregar.Enabled = permisos.Any(p => p.nombre == "Alta Patente");
            btnModificar.Enabled = permisos.Any(p => p.nombre == "Modificar Patente");
            CargarPatentes();
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (patenteSeleccionadaId == null)
            {
                MessageBox.Show("Debe seleccionar una patente de la lista para modificar.");
                return;
            }

            string nuevoNombre = txtNombre.Text.Trim();

            if (string.IsNullOrWhiteSpace(nuevoNombre))
            {
                MessageBox.Show("Debe ingresar un nombre para la patente.");
                return;
            }

            try
            {
                Patente patenteModificada = new Patente();
                patenteModificada.idPatente = patenteSeleccionadaId.Value;
                patenteModificada.nombre = nuevoNombre;

                patenteBLL.Modificar(patenteModificada, usuarioLogueado.idUsuario);

                MessageBox.Show("Patente modificada correctamente.");
                CargarPatentes();
                txtNombre.Clear();
                patenteSeleccionadaId = null;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al modificar la patente: " + ex.Message);
            }
        }

        private void dgvPatente_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                patenteSeleccionadaId = (int)dgvPatente.Rows[e.RowIndex].Cells["idPatente"].Value;
                string nombrePatente = dgvPatente.Rows[e.RowIndex].Cells["nombre"].Value.ToString();
                txtNombre.Text = nombrePatente;
            }
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.F1)
            {
                Ayuda.MostrarAyuda("Patentes"); // Cambiá el texto según el formulario
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }
    }

}

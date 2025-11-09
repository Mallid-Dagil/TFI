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
    public partial class formAdministrarDepartamento : Form
    {
        formAdministrarDireccion administrarDireccion;
        private DepartamentoBLL DepartamentoBLL = new DepartamentoBLL();
        private SubdireccionBLL subdireccionBLL = new SubdireccionBLL();
        private Usuario usuarioLogueado;
        private UsuarioBLL usuarioBLL = new UsuarioBLL();

        private int? idDepartamentoSeleccionado = null;

        public formAdministrarDepartamento(formAdministrarDireccion f1, Usuario user)
        {
            InitializeComponent();
            administrarDireccion = f1;
            usuarioLogueado = user;
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            administrarDireccion.Show();
            this.Close();
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (cmbSubdireccion.SelectedIndex < 0)
            {
                MessageBox.Show("Seleccione una subdirección.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtDepartamento.Text))
            {
                MessageBox.Show("Ingrese un nombre para el departamento.");
                return;
            }

            string nombre = txtDepartamento.Text.Trim();
            int idSubdireccion = (int)cmbSubdireccion.SelectedValue;

            Departamento nuevo = new Departamento
            {
                nombre = nombre,
                subdireccion = new Subdireccion { idSubdireccion = idSubdireccion }
            };

            try
            {
                DepartamentoBLL.Agregar(nuevo, usuarioLogueado.idUsuario);
                MessageBox.Show("Departamento agregado correctamente.");
                txtDepartamento.Clear();
                CargarDepartamentos();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void formAdministrarDepartamento_Load(object sender, EventArgs e)
        {
            var permisos = usuarioBLL.ObtenerPatentesPrioridadDirectas(usuarioLogueado.idUsuario);
            btnAgregar.Enabled = permisos.Any(p => p.nombre == "Alta Departamento");
            btnModificar.Enabled = permisos.Any(p => p.nombre == "Modificar Departamento");
            btnEliminar.Enabled = permisos.Any(p => p.nombre == "Eliminar Departamento");
            CargarDepartamentos();

            try
            {
                cmbSubdireccion.DataSource = subdireccionBLL.ObtenerTodo(); // Lista de Subdirecciones
                cmbSubdireccion.DisplayMember = "nombre";      // Propiedad de Subdireccion
                cmbSubdireccion.ValueMember = "idSubdireccion";
                cmbSubdireccion.SelectedIndex = -1;            // Nada seleccionado al abrir
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar subdirecciones: " + ex.Message);
            }
        }

        private void CargarDepartamentos()
        {
            var lista = DepartamentoBLL.ObtenerTodosConSubdireccion();
            try
            {
                dgvDepartamento.DataSource = null;
                dgvDepartamento.DataSource = lista;
                dgvDepartamento.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvDepartamento.ReadOnly = true;
                dgvDepartamento.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

                //Oculatr
                dgvDepartamento.Columns["idDepartamento"].Visible = false;
                dgvDepartamento.Columns["eliminar"].Visible = false;


                //Cambiar nombre de columnas
                dgvDepartamento.Columns["nombre"].HeaderText = "Departamento";
                dgvDepartamento.Columns["subdireccion"].HeaderText = "Subdirección";

            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvDepartamento.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione un departamento para eliminar.");
                return;
            }

            var fila = dgvDepartamento.SelectedRows[0];
            int idDepartamento = (int)fila.Cells["idDepartamento"].Value;

            var confirmar = MessageBox.Show(
                "¿Está seguro que desea eliminar este departamento y sus divisiones?",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (confirmar == DialogResult.Yes)
            {
                try
                {
                    DepartamentoBLL.EliminarConDivisiones(idDepartamento, usuarioLogueado.idUsuario);
                    MessageBox.Show("Departamento y divisiones eliminados correctamente.");
                    CargarDepartamentos();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al eliminar: " + ex.Message);
                }
            }
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (idDepartamentoSeleccionado == null)
            {
                MessageBox.Show("Seleccione un departamento de la lista para modificar.");
                return;
            }

            if (cmbSubdireccion.SelectedIndex < 0)
            {
                MessageBox.Show("Seleccione una subdirección.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtDepartamento.Text))
            {
                MessageBox.Show("Ingrese un nombre para el departamento.");
                return;
            }

            try
            {
                Departamento depto = new Departamento
                {
                    idDepartamento = idDepartamentoSeleccionado.Value,
                    nombre = txtDepartamento.Text.Trim(),
                    subdireccion = new Subdireccion
                    {
                        idSubdireccion = (int)cmbSubdireccion.SelectedValue
                    }
                };

                DepartamentoBLL.Modificar(depto, usuarioLogueado.idUsuario);
                MessageBox.Show("Departamento modificado correctamente.");

                idDepartamentoSeleccionado = null;
                txtDepartamento.Clear();
                cmbSubdireccion.SelectedIndex = -1;
                CargarDepartamentos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al modificar: " + ex.Message);
            }
        }

        private void dgvDepartamento_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvDepartamento.SelectedRows.Count > 0)
            {
                var fila = dgvDepartamento.SelectedRows[0];
                idDepartamentoSeleccionado = (int)fila.Cells["idDepartamento"].Value;
                txtDepartamento.Text = fila.Cells["nombre"].Value.ToString();

                // Seleccionar la subdirección correspondiente
                cmbSubdireccion.SelectedValue = ((BE.Departamento)fila.DataBoundItem).subdireccion.idSubdireccion;
            }
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            string filtro = txtDepartamento.Text.Trim();

            try
            {
                List<Departamento> lista;

                if (string.IsNullOrEmpty(filtro))
                {
                    // Sin filtro, traigo todo
                    lista = DepartamentoBLL.ObtenerTodosConSubdireccion();
                }
                else
                {
                    // Búsqueda por nombre
                    lista = DepartamentoBLL.BuscarPorNombre(filtro);
                }

                dgvDepartamento.DataSource = null;
                dgvDepartamento.DataSource = lista;
                dgvDepartamento.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvDepartamento.ReadOnly = true;
                dgvDepartamento.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

                dgvDepartamento.Columns["idDepartamento"].Visible = false;
                dgvDepartamento.Columns["eliminar"].Visible = false;
                dgvDepartamento.Columns["nombre"].HeaderText = "Departamento";
                dgvDepartamento.Columns["subdireccion"].HeaderText = "Subdirección";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error en la búsqueda: " + ex.Message);
            }
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.F1)
            {
                Ayuda.MostrarAyuda("Departamento"); // Cambiá el texto según el formulario
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }
    }
}

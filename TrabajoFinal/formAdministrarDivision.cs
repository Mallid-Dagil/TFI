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
    public partial class formAdministrarDivision : Form
    {
        private formAdministrarDireccion administrarDireccion;
        private DivisionBLL divisionBLL = new DivisionBLL();
        private SubdireccionBLL subdireccionBLL = new SubdireccionBLL();
        private DepartamentoBLL departamentoBLL = new DepartamentoBLL();
        private Usuario usuarioLogueado;
        private UsuarioBLL usuarioBLL = new UsuarioBLL();

        private int? idDivisionSeleccionada = null;
        public formAdministrarDivision(formAdministrarDireccion f1, Usuario user)
        {
            InitializeComponent();
            administrarDireccion = f1;
            usuarioLogueado = user;
        }

        private void CargarDivisiones()
        {
            try
            {
                var lista = divisionBLL.ObtenerTodasConDepartamento();

                dgvDivision.DataSource = null;
                dgvDivision.DataSource = lista;
                dgvDivision.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvDivision.ReadOnly = true;
                dgvDivision.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

                // Ocultar columnas
                dgvDivision.Columns["idDivision"].Visible = false;
                dgvDivision.Columns["eliminar"].Visible = false;

                // Encabezados
                dgvDivision.Columns["nombre"].HeaderText = "División";
                dgvDivision.Columns["departamento"].HeaderText = "Departamento";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error cargando divisiones: " + ex.Message);
            }
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            administrarDireccion.Show();
            this.Close();
        }

        private void formAdministrarDivision_Load(object sender, EventArgs e)
        {
            var permisos = usuarioBLL.ObtenerPatentesPrioridadDirectas(usuarioLogueado.idUsuario);

            //Habilitar o deshabilitar botones según los permisos del usuario
            btnAgregar.Enabled = permisos.Any(p => p.nombre == "Alta Division");
            btnModificar.Enabled = permisos.Any(p => p.nombre == "Modificar Division");
            btnEliminar.Enabled = permisos.Any(p => p.nombre == "Eliminar Division");

            cmbSubdireccion.DataSource = subdireccionBLL.ObtenerTodo();
            cmbSubdireccion.DisplayMember = "nombre";
            cmbSubdireccion.ValueMember = "idSubdireccion";
            cmbSubdireccion.SelectedIndex = -1;

            cmbDepartamento.DataSource = null;

            CargarDivisiones();
        }

        private void cmbSubdireccion_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbSubdireccion.SelectedValue != null && cmbSubdireccion.SelectedValue is int idSubdireccion)
            {
                DepartamentoBLL departamentoBLL = new DepartamentoBLL();

                cmbDepartamento.DataSource = null;

                cmbDepartamento.DataSource = departamentoBLL.ObtenerPorSubdireccion(idSubdireccion);
                cmbDepartamento.DisplayMember = "nombre";
                cmbDepartamento.ValueMember = "idDepartamento";
            }
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (cmbSubdireccion.SelectedIndex < 0)
            {
                MessageBox.Show("Seleccione una subdirección.");
                return;
            }

            if (cmbDepartamento.SelectedIndex < 0)
            {
                MessageBox.Show("Seleccione un departamento.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtDivision.Text))
            {
                MessageBox.Show("Ingrese un nombre para la división.");
                return;
            }

            string nombreDivision = txtDivision.Text.Trim();
            int idDepartamento = (int)cmbDepartamento.SelectedValue;

            Division nueva = new Division
            {
                nombre = nombreDivision,
                departamento = new Departamento { idDepartamento = idDepartamento }
            };

            try
            {
                DivisionBLL divisionBLL = new DivisionBLL();
                divisionBLL.Agregar(nueva, usuarioLogueado.idUsuario);
                MessageBox.Show("División agregada correctamente.");
                txtDivision.Clear();

                CargarDivisiones();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvDivision.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione una división para eliminar.");
                return;
            }

            var fila = dgvDivision.SelectedRows[0];
            int idDivision = (int)fila.Cells["idDivision"].Value;

            var confirmar = MessageBox.Show(
                "¿Está seguro que desea eliminar esta división?",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (confirmar == DialogResult.Yes)
            {
                try
                {
                    DivisionBLL divisionBLL = new DivisionBLL();
                    divisionBLL.Eliminar(idDivision, usuarioLogueado.idUsuario);
                    MessageBox.Show("División eliminada correctamente.");
                    CargarDivisiones();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al eliminar: " + ex.Message);
                }
            }
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (idDivisionSeleccionada == null)
            {
                MessageBox.Show("Seleccione una división de la lista para modificar.");
                return;
            }

            if (cmbDepartamento.SelectedIndex < 0)
            {
                MessageBox.Show("Seleccione un departamento.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtDivision.Text))
            {
                MessageBox.Show("Ingrese un nombre para la división.");
                return;
            }

            try
            {
                Division div = new Division
                {
                    idDivision = idDivisionSeleccionada.Value,
                    nombre = txtDivision.Text.Trim(),
                    departamento = new Departamento
                    {
                        idDepartamento = (int)cmbDepartamento.SelectedValue
                    }
                };

                divisionBLL.Modificar(div, usuarioLogueado.idUsuario);
                MessageBox.Show("División modificada correctamente.");

                // Limpiar y recargar
                idDivisionSeleccionada = null;
                txtDivision.Clear();
                cmbDepartamento.SelectedIndex = -1;
                CargarDivisiones();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al modificar: " + ex.Message);
            }
        }

        private void dgvDivision_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvDivision.SelectedRows.Count > 0)
            {
                var fila = dgvDivision.SelectedRows[0];
                idDivisionSeleccionada = (int)fila.Cells["idDivision"].Value;
                txtDivision.Text = fila.Cells["nombre"].Value.ToString();

                // Selecciona automáticamente el Departamento y Subdirección correspondientes
                var division = (BE.Division)fila.DataBoundItem;
                cmbSubdireccion.SelectedValue = division.departamento.subdireccion.idSubdireccion;
                cmbDepartamento.SelectedValue = division.departamento.idDepartamento;
            }
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            string texto = txtDivision.Text.Trim(); // o txtBuscar.Text si usás otro textbox

            if (string.IsNullOrWhiteSpace(texto))
            {
                // Si está vacío, vuelve a mostrar todo
                CargarDivisiones();
                return;
            }

            try
            {
                var resultados = divisionBLL.BuscarPorNombre(texto);

                dgvDivision.DataSource = null;
                dgvDivision.DataSource = resultados;
                dgvDivision.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvDivision.ReadOnly = true;
                dgvDivision.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

                // Ajustar columnas como en CargarDivisiones
                dgvDivision.Columns["idDivision"].Visible = false;
                dgvDivision.Columns["eliminar"].Visible = false;
                dgvDivision.Columns["nombre"].HeaderText = "División";
                dgvDivision.Columns["departamento"].HeaderText = "Departamento";

                if (resultados.Count == 0)
                {
                    MessageBox.Show("No se encontraron divisiones con ese nombre.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al buscar: " + ex.Message);
            }
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.F1)
            {
                Ayuda.MostrarAyuda("Division"); // Cambiá el texto según el formulario
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }
    }
}

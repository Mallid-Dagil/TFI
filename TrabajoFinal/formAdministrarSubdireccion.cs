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
    public partial class formAdministrarSubdireccion : Form
    {
        private formAdministrarDireccion AdministrarDireccion;
        private SubdireccionBLL subdireccionBLL = new SubdireccionBLL();
        private Subdireccion subdireccionSeleccionada = null;
        private Usuario usuarioLogueado;
        private UsuarioBLL usuarioBLL = new UsuarioBLL();

        public formAdministrarSubdireccion(formAdministrarDireccion f1, Usuario user)
        {
            InitializeComponent();
            AdministrarDireccion = f1;
            usuarioLogueado = user;
        }

        private void formAdministrarSubdireccion_Load(object sender, EventArgs e)
        {
            var permisos = usuarioBLL.ObtenerPatentesPrioridadDirectas(usuarioLogueado.idUsuario);

            //Habilitar o deshabilitar botones según los permisos del usuario
            btnAgregar.Enabled = permisos.Any(p => p.nombre == "Alta Subdireccion");
            btnModificar.Enabled = permisos.Any(p => p.nombre == "Modificar Subdireccion");
            btnEliminar.Enabled = permisos.Any(p => p.nombre == "Eliminar Subdireccion");
            CargarSubdireccion();
        }

        private void dgvSubdireccion_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) // para evitar clicks en encabezado
            {
                DataGridViewRow fila = dgvSubdireccion.Rows[e.RowIndex];

                // Creamos un objeto Subdireccion con los datos de la fila
                subdireccionSeleccionada = new Subdireccion
                {
                    idSubdireccion = Convert.ToInt32(fila.Cells["idSubdireccion"].Value),
                    nombre = fila.Cells["nombre"].Value.ToString()
                };

                // Cargamos el nombre en el TextBox para editar
                txtNombre.Text = subdireccionSeleccionada.nombre;
            }
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            AdministrarDireccion.Show();
            this.Close();
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("Ingrese un nombre para la Subdirección.");
                return;
            }

            string nombre = txtNombre.Text.Trim();

            //Validar si ya existe
            if (subdireccionBLL.Existe(nombre))
            {
                MessageBox.Show("La Subdirección ya existe.");
                return;
            }

            Subdireccion nueva = new Subdireccion
            {
                nombre = nombre
            };

            try
            {
                subdireccionBLL.Agregar(nueva, usuarioLogueado.idUsuario);
                MessageBox.Show("Subdirección agregada correctamente.");
                txtNombre.Clear();
                CargarSubdireccion();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al agregar: " + ex.Message);
            }
        }

        private void CargarSubdireccion()
        {
            try
            {
                
                dgvSubdireccion.DataSource = null;
                dgvSubdireccion.DataSource = subdireccionBLL.ObtenerTodo();
                dgvSubdireccion.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvSubdireccion.ReadOnly = true;
                dgvSubdireccion.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

                //Oculatr
                dgvSubdireccion.Columns["idSubdireccion"].Visible = false;
                dgvSubdireccion.Columns["eliminar"].Visible = false;    


                //Cambiar nombre de columnas
                dgvSubdireccion.Columns["nombre"].HeaderText = "Subdirección";
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            string nombre = txtNombre.Text.Trim(); // Tomamos el texto del TextBox

            if (string.IsNullOrEmpty(nombre))
            {
                // Si no hay texto, cargamos todo
                CargarSubdireccion();
                return;
            }

            try
            {
                List<Subdireccion> resultados = subdireccionBLL.BuscarPorNombre(nombre);
                dgvSubdireccion.DataSource = null;
                dgvSubdireccion.DataSource = resultados;

                // Mantener formato
                dgvSubdireccion.Columns["idSubdireccion"].Visible = false;
                dgvSubdireccion.Columns["eliminar"].Visible = false;
                dgvSubdireccion.Columns["nombre"].HeaderText = "Subdirección";
                dgvSubdireccion.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvSubdireccion.ReadOnly = true;
                dgvSubdireccion.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al buscar: " + ex.Message);
            }
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (subdireccionSeleccionada == null)
            {
                MessageBox.Show("Seleccione una Subdirección del listado para modificar.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("Ingrese un nombre válido para la Subdirección.");
                return;
            }

            string nombre = txtNombre.Text.Trim();

            // ✅ Validación de duplicado, excluyendo el registro actual
            if (subdireccionBLL.Existe(nombre, subdireccionSeleccionada.idSubdireccion))
            {
                MessageBox.Show("Ya existe otra Subdirección con ese nombre.");
                return;
            }

            try
            {
                // Actualizamos el objeto con el nuevo nombre
                subdireccionSeleccionada.nombre = nombre;

                // Llamamos a BLL para modificar en la base de datos
                subdireccionBLL.Modificar(subdireccionSeleccionada, usuarioLogueado.idUsuario);

                MessageBox.Show("Subdirección modificada correctamente.");

                // Limpiamos selección y TextBox
                subdireccionSeleccionada = null;
                txtNombre.Clear();

                // Refrescamos DataGridView
                CargarSubdireccion();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al modificar: " + ex.Message);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (subdireccionSeleccionada == null)
            {
                MessageBox.Show("Seleccione una Subdirección del listado para eliminar.");
                return;
            }

            var confirm = MessageBox.Show(
                $"¿Está seguro de eliminar la Subdirección '{subdireccionSeleccionada.nombre}'? " +
                "Esto también eliminará sus Departamentos y Divisiones.",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (confirm == DialogResult.Yes)
            {
                try
                {
                    subdireccionBLL.EliminarEnCascada(subdireccionSeleccionada, usuarioLogueado.idUsuario);
                    MessageBox.Show("Subdirección y registros relacionados eliminados correctamente.");

                    subdireccionSeleccionada = null;
                    txtNombre.Clear();
                    CargarSubdireccion();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al eliminar: " + ex.Message);
                }
            }
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.F1)
            {
                Ayuda.MostrarAyuda("Subdireccion"); // Cambiá el texto según el formulario
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }
    }
}

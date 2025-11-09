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
    public partial class formGestionarFamilia : Form
    {
        private formAdministrarPatenteFamilia administrarFamiliaPatente;
        private Usuario usuarioLogueado;
        private FamiliaBLL familiaBLL = new FamiliaBLL();
        private PatenteBLL patenteBLL = new PatenteBLL();
        private FamiliaPatenteBLL familiaPatenteBLL = new FamiliaPatenteBLL();
        private int? familiaSeleccionadaId = null;
        private UsuarioBLL usuarioBLL = new UsuarioBLL();

        public formGestionarFamilia(formAdministrarPatenteFamilia f1, Usuario user)
        {
            InitializeComponent();
            administrarFamiliaPatente = f1;
            usuarioLogueado = user;
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            administrarFamiliaPatente.Show();
            this.Close();
        }

        private void formGestionarFamilia_Load(object sender, EventArgs e)
        {
            var permisos = usuarioBLL.ObtenerPatentesPrioridadDirectas(usuarioLogueado.idUsuario);
            //Habilitar o deshabilitar botones según los permisos del usuario
            btnAgregar.Enabled = permisos.Any(p => p.nombre == "Alta Familia");
            btnEliminarFamilia.Enabled = permisos.Any(p => p.nombre == "Eliminar Familia");
            btnAsignarPatente.Enabled = permisos.Any(p => p.nombre == "Asignar Patente");
            btnEliminarPatente.Enabled = permisos.Any(p => p.nombre == "Eliminar Patente");

            CargarFamilia();
            CargarPatentes();
        }

        private void CargarFamilia()
        {
            var lista = familiaBLL.Listar();
            dgvGestionarFamilia.DataSource = null;
            dgvGestionarFamilia.DataSource = lista;

            dgvGestionarFamilia.Columns["idFamilia"].Visible = false;
            dgvGestionarFamilia.Columns["dvh"].Visible = false;
            dgvGestionarFamilia.Columns["eliminar"].Visible = false;

            dgvGestionarFamilia.Columns["nombre"].HeaderText = "Nombre";
        }

        private void CargarPatentes()
        {
            var listaPatentes = patenteBLL.Listar();

            chkListPatentesFamilia.Items.Clear();

            foreach (var patente in listaPatentes)
            {
                chkListPatentesFamilia.Items.Add(patente, false); // guarda objeto completo
            }

            chkListPatentesFamilia.DisplayMember = "nombre"; // muestra el nombre
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("Debe ingresar un nombre para la familia.");
                return;
            }

            Familia nuevaFamilia = new Familia();
            nuevaFamilia.nombre = txtNombre.Text.Trim();

            try
            {
                familiaBLL.Agregar(nuevaFamilia, usuarioLogueado.idUsuario);
                MessageBox.Show("Familia agregada correctamente.");
                CargarFamilia();
                txtNombre.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al agregar la familia: " + ex.Message);
            }
        }

        private void btnAsignarPatente_Click(object sender, EventArgs e)
        {
            if (familiaSeleccionadaId == null)
            {
                MessageBox.Show("Debe seleccionar una familia.");
                return;
            }

            int idFamilia = familiaSeleccionadaId.Value;

            foreach (var item in chkListPatentesFamilia.CheckedItems)
            {
                Patente patente = (Patente)item; // objeto completo
                try
                {
                    familiaPatenteBLL.Agregar(idFamilia, patente.idPatente, usuarioLogueado.idUsuario);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al asignar la patente '{patente.nombre}': " + ex.Message);
                }
            }

            CargarFamilia();
            MessageBox.Show("Patente/s asignada/s correctamente.");
        }

        private void dgvGestionarFamilia_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                familiaSeleccionadaId = (int)dgvGestionarFamilia.Rows[e.RowIndex].Cells["idFamilia"].Value;
                string nombreFamilia = dgvGestionarFamilia.Rows[e.RowIndex].Cells["nombre"].Value.ToString();
                txtNombre.Text = nombreFamilia;

                // desmarco todas
                for (int i = 0; i < chkListPatentesFamilia.Items.Count; i++)
                {
                    chkListPatentesFamilia.SetItemChecked(i, false);
                }

                // cargo las patentes asignadas
                var patentesAsignadas = familiaPatenteBLL.ObtenerPatentesPorFamilia(familiaSeleccionadaId.Value);

                foreach (var patenteAsig in patentesAsignadas)
                {
                    for (int i = 0; i < chkListPatentesFamilia.Items.Count; i++)
                    {
                        var patenteLista = (Patente)chkListPatentesFamilia.Items[i];
                        if (patenteLista.idPatente == patenteAsig)
                        {
                            chkListPatentesFamilia.SetItemChecked(i, true);
                            break;
                        }
                    }
                }
            }
        }

        private void chkseleccionarTodo_CheckedChanged(object sender, EventArgs e)
        {
            bool seleccionar = chkseleccionarTodo.Checked;

            for (int i = 0; i < chkListPatentesFamilia.Items.Count; i++)
            {
                chkListPatentesFamilia.SetItemChecked(i, seleccionar); // ✅ marca o desmarca todo
            }
        }

        private void chkListPatentesFamilia_MouseDown(object sender, MouseEventArgs e)
        {
            int index = chkListPatentesFamilia.IndexFromPoint(e.Location);
            if (index != ListBox.NoMatches)
            {
                bool estadoActual = chkListPatentesFamilia.GetItemChecked(index);
                chkListPatentesFamilia.SetItemChecked(index, !estadoActual); // ✅ alterna con un clic
            }
        }

        private void btnEliminarPatente_Click(object sender, EventArgs e)
        {
            if (familiaSeleccionadaId == null)
            {
                MessageBox.Show("Debe seleccionar una familia.");
                return;
            }

            int idFamilia = familiaSeleccionadaId.Value;

            if (chkListPatentesFamilia.CheckedItems.Count == 0)
            {
                MessageBox.Show("Debe seleccionar al menos una patente para eliminar.");
                return;
            }

            var itemsSeleccionados = chkListPatentesFamilia.CheckedItems.Cast<Patente>().ToList();
            FamiliaPatenteBLL familiaPatenteBLL = new FamiliaPatenteBLL();

            foreach (var patente in itemsSeleccionados)
            {
                try
                {
                    familiaPatenteBLL.EliminarPatenteDeFamilia(idFamilia, patente.idPatente, usuarioLogueado.idUsuario);

                    int index = chkListPatentesFamilia.Items.IndexOf(patente);
                    if (index >= 0)
                        chkListPatentesFamilia.SetItemChecked(index, false);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"No se pudo eliminar la patente '{patente.nombre}': {ex.Message}");
                }
            }

            MessageBox.Show("Proceso de eliminación finalizado.");
        }

        private void btnEliminarFamilia_Click(object sender, EventArgs e)
        {
            if (familiaSeleccionadaId == null)
            {
                MessageBox.Show("Debe seleccionar una familia para eliminar.");
                return;
            }

            int idFamilia = familiaSeleccionadaId.Value;

            try
            {
                FamiliaBLL familiaBLL = new FamiliaBLL();
                familiaBLL.EliminarLogicoConValidacion(idFamilia, usuarioLogueado.idUsuario);
                MessageBox.Show("Familia eliminada correctamente.");
                CargarFamilia();
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo eliminar la familia: " + ex.Message);
            }
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.F1)
            {
                Ayuda.MostrarAyuda("Familia"); // Cambiá el texto según el formulario
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }
    }
}

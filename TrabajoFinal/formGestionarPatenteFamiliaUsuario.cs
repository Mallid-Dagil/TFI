using BE;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BLL;

namespace TrabajoFinal
{
    public partial class formGestionarPatenteFamiliaUsuario : Form
    {
        private formAdministrarPatenteFamilia administrarFamiliaPatente;
        private Usuario usuarioLogueado;
        private UsuarioBLL usuarioBLL = new UsuarioBLL();
        private FamiliaBLL familiaBLL = new FamiliaBLL();
        private UsuarioFamiliaBLL usuarioFamiliaBLL = new UsuarioFamiliaBLL();

        public formGestionarPatenteFamiliaUsuario(formAdministrarPatenteFamilia f1, Usuario user)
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

        private void formGestionarPatenteFamiliaUsuario_Load(object sender, EventArgs e)
        {
            var permisos = usuarioBLL.ObtenerPatentesPrioridadDirectas(usuarioLogueado.idUsuario);
            //Habilitar o deshabilitar botones según los permisos del usuario
            btnAsignarFamilia.Enabled = permisos.Any(p => p.nombre == "Asignar Familia");
            btnEliminarFamilia.Enabled = permisos.Any(p => p.nombre == "Eliminar Familia");
            btnAsignarPatente.Enabled = permisos.Any(p => p.nombre == "Asignar Patente");
            btnEliminarPatente.Enabled = permisos.Any(p => p.nombre == "Eliminar Patente");
            dgvPatenteFamiliaUsuario.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            CargarFamilia();
            CargarUsuario();
            CargarUsuariosConFamilia();
            CargarPatentes(); // 🚀 ahora cargamos las patentes en el CheckedListBox
        }

        private void CargarFamilia()
        {
            var listaFamilias = familiaBLL.Listar();
            cmbFamilia.DataSource = listaFamilias;
            cmbFamilia.DisplayMember = "nombre";
            cmbFamilia.ValueMember = "idFamilia";
        }

        private void CargarUsuario()
        {
            var listaUsuarios = usuarioBLL.ObtenerTodo();
            cmbUsuario.DataSource = listaUsuarios;
            cmbUsuario.DisplayMember = "nombre";
            cmbUsuario.ValueMember = "idUsuario";
        }

        private void CargarUsuariosConFamilia()
        {
            var lista = usuarioFamiliaBLL.ObtenerUsuariosConFamilia();

            var datos = lista.Select(uf => new
            {
                IdUsuario = uf.usuario.idUsuario,
                IdFamilia = uf.familia.idFamilia,
                Nombre = uf.usuario.nombre,
                Apellido = uf.usuario.apellido,
                DNI = uf.usuario.dni,
                Familia = uf.familia.nombre
            }).ToList();

            dgvPatenteFamiliaUsuario.DataSource = null;
            dgvPatenteFamiliaUsuario.DataSource = datos;

            if (dgvPatenteFamiliaUsuario.Columns["IdUsuario"] != null)
                dgvPatenteFamiliaUsuario.Columns["IdUsuario"].Visible = false;

            if (dgvPatenteFamiliaUsuario.Columns["IdFamilia"] != null)
                dgvPatenteFamiliaUsuario.Columns["IdFamilia"].Visible = false;

            dgvPatenteFamiliaUsuario.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        // 🔹 Cargo todas las patentes en el CheckedListBox
        private void CargarPatentes()
        {
            PatenteBLL patenteBLL = new PatenteBLL();
            var listaPatentes = patenteBLL.Listar();  // 🚀 devuelve List<Patente>

            chkLisPatentes.Items.Clear();

            foreach (var patente in listaPatentes)
            {
                chkLisPatentes.Items.Add(patente, false);  // guardo el objeto completo
            }

            chkLisPatentes.DisplayMember = "nombre"; // 🚀 muestra el nombre, guarda el objeto
        }


        private void btnAsignarFamilia_Click(object sender, EventArgs e)
        {
            if (cmbUsuario.SelectedItem == null || cmbFamilia.SelectedItem == null)
            {
                MessageBox.Show("Debe seleccionar un usuario y una familia.");
                return;
            }

            int idUsuario = (int)cmbUsuario.SelectedValue;
            int idFamilia = (int)cmbFamilia.SelectedValue;

            try
            {
                usuarioFamiliaBLL.AsignarFamilia(idUsuario, idFamilia, usuarioLogueado.idUsuario);
                MessageBox.Show("Familia asignada correctamente.");
                CargarUsuariosConFamilia();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al asignar familia: " + ex.Message);
            }
        }

        private void cmbUsuario_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbUsuario.SelectedItem == null) return;

            Usuario usuarioSeleccionado = (Usuario)cmbUsuario.SelectedItem;
            int idUsuario = usuarioSeleccionado.idUsuario;

            var patentesUsuario = usuarioBLL.ObtenerPatentesDirectas(idUsuario);

            // Desmarco todas
            for (int i = 0; i < chkLisPatentes.Items.Count; i++)
            {
                chkLisPatentes.SetItemChecked(i, false);
            }

            // Marco las que ya tiene el usuario
            foreach (var patenteUsuario in patentesUsuario)
            {
                for (int i = 0; i < chkLisPatentes.Items.Count; i++)
                {
                    var patenteLista = (Patente)chkLisPatentes.Items[i]; // ✅ ahora es objeto Patente

                    if (patenteLista.idPatente == patenteUsuario.idPatente)
                    {
                        chkLisPatentes.SetItemChecked(i, true);
                        break;
                    }
                }
            }
        }


        private void btnAsignarPatente_Click(object sender, EventArgs e)
        {
            if (cmbUsuario.SelectedItem == null)
            {
                MessageBox.Show("Debe seleccionar un usuario.");
                return;
            }

            Usuario usuarioSeleccionado = (Usuario)cmbUsuario.SelectedItem;
            int idUsuario = usuarioSeleccionado.idUsuario;

            UsuarioPatenteBLL usuarioPatenteBLL = new UsuarioPatenteBLL();

            foreach (var item in chkLisPatentes.CheckedItems)
            {
                Patente patente = (Patente)item; // ✅ objeto completo

                try
                {
                    usuarioPatenteBLL.AsignarPatentePorNombre(idUsuario, patente.nombre, usuarioLogueado.idUsuario);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al asignar la patente '{patente.nombre}': " + ex.Message);
                }
            }

            MessageBox.Show($"Se asignaron correctamente las patentes al usuario {usuarioSeleccionado.nombre}.");
        }


        private void btnEliminarPatente_Click(object sender, EventArgs e)
        {
            if (cmbUsuario.SelectedItem == null)
            {
                MessageBox.Show("Debe seleccionar un usuario.");
                return;
            }

            Usuario usuarioSeleccionado = (Usuario)cmbUsuario.SelectedItem;
            int idUsuario = usuarioSeleccionado.idUsuario;

            // Si no hay nada marcado, no hay nada que eliminar
            if (chkLisPatentes.CheckedItems.Count == 0)
            {
                MessageBox.Show("Seleccione al menos una patente para eliminar.");
                return;
            }

            var usuarioPatenteBLL = new UsuarioPatenteBLL();

            try
            {
                foreach (var item in chkLisPatentes.CheckedItems)
                {
                    Patente patente = (Patente)item; // objeto completo
                    usuarioPatenteBLL.EliminarPatenteDeUsuario(idUsuario, patente.idPatente, usuarioLogueado.idUsuario);
                }

                MessageBox.Show("Proceso de eliminación finalizado correctamente.");

                // Refrescar estado visual
                cmbUsuario_SelectedIndexChanged(null, null);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }


        private void btnEliminarFamilia_Click(object sender, EventArgs e)
        {
            if (dgvPatenteFamiliaUsuario.SelectedRows.Count == 0)
            {
                MessageBox.Show("Debe seleccionar una fila del listado.");
                return;
            }

            var row = dgvPatenteFamiliaUsuario.SelectedRows[0];
            int idUsuario = Convert.ToInt32(row.Cells["IdUsuario"].Value);
            int idFamilia = Convert.ToInt32(row.Cells["IdFamilia"].Value);

            try
            {
                usuarioFamiliaBLL.EliminarFamilia(idUsuario, idFamilia, usuarioLogueado.idUsuario);
                MessageBox.Show("Familia eliminada correctamente.");
                CargarUsuariosConFamilia();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void chkseleccionarTodo_CheckedChanged(object sender, EventArgs e)
        {
            bool seleccionar = chkseleccionarTodo.Checked;

            for (int i = 0; i < chkLisPatentes.Items.Count; i++)
            {
                chkLisPatentes.SetItemChecked(i, seleccionar); // ✅ marca o desmarca todo
            }
        }

        private void chkLisPatentes_MouseDown(object sender, MouseEventArgs e)
        {
            int index = chkLisPatentes.IndexFromPoint(e.Location);
            if (index != ListBox.NoMatches)
            {
                bool estadoActual = chkLisPatentes.GetItemChecked(index);
                chkLisPatentes.SetItemChecked(index, !estadoActual); // ✅ alterna con un clic
            }
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.F1)
            {
                Ayuda.MostrarAyuda("Asignar permisos a usuario"); // Cambiá el texto según el formulario
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }
    }
}

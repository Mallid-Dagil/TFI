using BE;
using BLL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TrabajoFinal
{
    public partial class formAdminUsuario : Form
    {
        private formMenu formMenu; // Referencia al Formulario anterior
        private UsuarioBLL usuarioBLL = new UsuarioBLL();
        private SubdireccionBLL subdireccionBLL = new SubdireccionBLL();
        private DepartamentoBLL departamentoBLL = new DepartamentoBLL();
        private Usuario usuarioLogueado;
        private DivisionBLL divisionBLL = new DivisionBLL();

        public formAdminUsuario(formMenu f1, Usuario user)
        {
            InitializeComponent();
            formMenu = f1;
            usuarioLogueado = user;
        }


        private void CargraUsuario()
        {
            var listaUsuario = usuarioBLL.ObtenerTodo();

            dgvUsuario.DataSource = null;
            dgvUsuario.DataSource = listaUsuario;
            
            //Oculatr columnas que no queremos mostrar
            dgvUsuario.Columns["idUsuario"].Visible = false;
            dgvUsuario.Columns["usuario"].Visible = false;
            dgvUsuario.Columns["contrasena"].Visible = false;
            dgvUsuario.Columns["dvh"].Visible = false;
            dgvUsuario.Columns["idIdioma"].Visible = false;
            dgvUsuario.Columns["mail"].Visible = false;
            dgvUsuario.Columns["eliminar"].Visible = false;

            //Renombrar encabezado para que quede mas prolijo
            dgvUsuario.Columns["nombre"].HeaderText = "Nombre";
            dgvUsuario.Columns["apellido"].HeaderText = "Apellido";
            dgvUsuario.Columns["dni"].HeaderText = "DNI";
            dgvUsuario.Columns["ce"].HeaderText = "C.E.";
            dgvUsuario.Columns["estadoBloqueado"].HeaderText = "Bloqueado";
            dgvUsuario.Columns["division"].HeaderText = "División";
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            formMenu.Show(); //volvemos a mostrar el ForMenu
            this.Close(); // Cerramos el formulario AdminUsuario
        }

        private void formAdminUsuario_Load(object sender, EventArgs e)
        {
            var permisos = usuarioBLL.ObtenerPatentesPrioridadDirectas(usuarioLogueado.idUsuario);
            //Habilitar o deshabilitar botones según los permisos del usuario
            btnAgregar.Enabled = permisos.Any(p => p.nombre == "Alta Usuario");
            btnModificar.Enabled = permisos.Any(p => p.nombre == "Modificar Usuario");
            btnEliminar.Enabled = permisos.Any(p => p.nombre == "Eliminar Usuario");
            btnDesbloquear.Enabled = permisos.Any(p => p.nombre == "Desbloquear Usuario");

            CargraUsuario();

            SubdireccionBLL subdireccionBLL = new SubdireccionBLL();
            cmbSubdireccion.DataSource = subdireccionBLL.ObtenerTodo();
            cmbSubdireccion.DisplayMember = "nombre";
            cmbSubdireccion.ValueMember = "idSubdireccion";

            cmbDepartamento.DataSource = null;
            cmbDivision.DataSource = null;


        }

        private void cmbSubdireccion_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbSubdireccion.SelectedValue != null && cmbSubdireccion.SelectedValue is int idSubdireccion)
            {
                DepartamentoBLL departamentoBLL = new DepartamentoBLL();

                cmbDepartamento.DataSource = null;
                cmbDivision.DataSource = null;

                cmbDepartamento.DataSource = departamentoBLL.ObtenerPorSubdireccion(idSubdireccion);
                cmbDepartamento.DisplayMember = "nombre";
                cmbDepartamento.ValueMember = "idDepartamento";
            }
        }

        private void cmbDepartamento_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbDepartamento.SelectedValue != null && cmbDepartamento.SelectedValue is int idDepartamento)
            {
                DivisionBLL divisionBLL = new DivisionBLL();

                cmbDivision.DataSource = null;

                cmbDivision.DataSource = divisionBLL.ObtenerPorDepartamento(idDepartamento);
                cmbDivision.DisplayMember = "nombre";
                cmbDivision.ValueMember = "idDivision";
            }
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            // Validaciones básicas
            if (string.IsNullOrWhiteSpace(txtNombre.Text) ||
                string.IsNullOrWhiteSpace(txtApellido.Text) ||
                string.IsNullOrWhiteSpace(txtDni.Text) ||
                string.IsNullOrWhiteSpace(txtCe.Text) ||
                string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MessageBox.Show("Todos los campos son obligatorios.");
                return;
            }

            if (!int.TryParse(txtDni.Text, out int dni))
            {
                MessageBox.Show("El DNI debe ser numérico.");
                return;
            }

            if (!int.TryParse(txtCe.Text, out int ce))
            {
                MessageBox.Show("El C.E. debe ser numérico.");
                return;
            }

            string mail = txtEmail.Text.Trim();

            // Validar formato básico
            if (!mail.Contains("@"))
            {
                MessageBox.Show("Ingrese un correo electrónico válido.");
                return;
            }

            // Validar dominio institucional
            if (!mail.EndsWith("@gna.gov.ar", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("El correo debe ser institucional.");
                return;
            }

            // Validaciones de duplicados
            if (usuarioBLL.BuscarPorDni(dni) != null)
            {
                MessageBox.Show("Ya existe un usuario con ese DNI.");
                return;
            }
            if (usuarioBLL.BuscarPorCE(ce) != null)
            {
                MessageBox.Show("Ya existe un usuario con ese C.E.");
                return;
            }
            if (usuarioBLL.BuscarPorMail(mail) != null)
            {
                MessageBox.Show("Ya existe un usuario con ese correo electrónico.");
                return;
            }

            // Crear y guardar usuario
            Usuario usuario = new Usuario();
            usuario.nombre = txtNombre.Text;
            usuario.apellido = txtApellido.Text;
            usuario.dni = dni;
            usuario.ce = ce;
            usuario.mail = mail;
            usuario.division = new Division();
            usuario.division.idDivision = (int)cmbDivision.SelectedValue;

            int idusuarioLogueado = formMenu.GetIdUsuarioLogueado();

            usuarioBLL.Agregar(usuario, idusuarioLogueado);

            MessageBox.Show("Usuario agregado correctamente.");
            CargraUsuario();
        }

        private void btnBuscarCe_Click(object sender, EventArgs e)
        {
            if (int.TryParse(txtCe.Text, out int ce))
            {
                Usuario usuario = usuarioBLL.BuscarPorCE(ce);

                if (usuario != null)
                {
                    dgvUsuario.DataSource = null;
                    dgvUsuario.DataSource = new List<Usuario> { usuario };

                    //Oculatr columnas que no queremos mostrar
                    dgvUsuario.Columns["idUsuario"].Visible = false;
                    dgvUsuario.Columns["usuario"].Visible = false;
                    dgvUsuario.Columns["contrasena"].Visible = false;
                    dgvUsuario.Columns["dvh"].Visible = false;
                    dgvUsuario.Columns["idIdioma"].Visible = false;
                    dgvUsuario.Columns["mail"].Visible = false;

                    //Renombrar encabezado para que quede mas prolijo
                    dgvUsuario.Columns["nombre"].HeaderText = "Nombre";
                    dgvUsuario.Columns["apellido"].HeaderText = "Apellido";
                    dgvUsuario.Columns["dni"].HeaderText = "DNI";
                    dgvUsuario.Columns["ce"].HeaderText = "C.E.";
                    dgvUsuario.Columns["estadoBloqueado"].HeaderText = "Bloqueado";
                    dgvUsuario.Columns["division"].HeaderText = "División"; 
                }
                else
                {
                    MessageBox.Show("No se encontró ningún usuario con ese código estadístico.");
                }
            }
            else
            {
                MessageBox.Show("Ingrese un código estadístico válido (solo números).");
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvUsuario.CurrentRow == null)
            {
                MessageBox.Show("Seleccione un usuario de la lista.", "Atención");
                return;
            }

            // Versión compatible con C# 7.3
            if (!(dgvUsuario.CurrentRow.DataBoundItem is Usuario usuarioSel))
            {
                MessageBox.Show("No se pudo obtener el usuario seleccionado.", "Error");
                return;
            }

            var rta = MessageBox.Show(
                "¿Está seguro que desea eliminar este usuario?",
                "Confirmar Eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (rta != DialogResult.Yes) return;

            try
            {
                int idUsuarioLogueado = formMenu.GetIdUsuarioLogueado();
                usuarioBLL.Eliminar(usuarioSel.idUsuario, idUsuarioLogueado);
                CargraUsuario();
                MessageBox.Show("Usuario eliminado correctamente.", "Éxito");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "No se puede eliminar");
            }
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (this.Tag == null)
            {
                MessageBox.Show("Seleccione un usuario de la lista para modificar.");
                return;
            }

            if (!int.TryParse(txtDni.Text, out int dni) || !int.TryParse(txtCe.Text, out int ce))
            {
                MessageBox.Show("DNI y C.E. deben ser numéricos.");
                return;
            }

            string mail = txtEmail.Text.Trim();

            if (!mail.Contains("@") || !mail.EndsWith("@gna.gov.ar", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("El correo debe ser institucional.");
                return;
            }

            int idUsuario = (int)this.Tag;

            // Validaciones de duplicados...
            Usuario existenteDni = usuarioBLL.BuscarPorDni(dni);
            if (existenteDni != null && existenteDni.idUsuario != idUsuario)
            {
                MessageBox.Show("Ya existe un usuario con ese DNI.");
                return;
            }

            Usuario existenteCe = usuarioBLL.BuscarPorCE(ce);
            if (existenteCe != null && existenteCe.idUsuario != idUsuario)
            {
                MessageBox.Show("Ya existe un usuario con ese C.E.");
                return;
            }

            Usuario existenteMail = usuarioBLL.BuscarPorMail(mail);
            if (existenteMail != null && existenteMail.idUsuario != idUsuario)
            {
                MessageBox.Show("Ya existe un usuario con ese correo electrónico.");
                return;
            }

            // Crear usuario actualizado
            Usuario usuario = new Usuario();
            usuario.idUsuario = idUsuario;
            usuario.nombre = txtNombre.Text;
            usuario.apellido = txtApellido.Text;
            usuario.dni = dni;
            usuario.ce = ce;
            usuario.mail = mail;
            usuario.division = new Division();
            usuario.division.idDivision = (int)cmbDivision.SelectedValue;

            // ✅ Obtenemos el actor logueado y pasamos todo a la BLL
            int idUsuarioLogueado = formMenu.GetIdUsuarioLogueado();
            usuarioBLL.Modificar(usuario, idUsuarioLogueado);

            MessageBox.Show("Usuario modificado y registrado en Bitácora ✅");
            CargraUsuario();

            // Limpiar selección
            this.Tag = null;
        }

        private void dgvUsuario_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                int idUsuario = (int)dgvUsuario.Rows[e.RowIndex].Cells["idUsuario"].Value;
                Usuario usuario = usuarioBLL.BuscarPorId(idUsuario);

                if (usuario != null)
                {
                    // Campos básicos
                    txtNombre.Text = usuario.nombre;
                    txtApellido.Text = usuario.apellido;
                    txtDni.Text = usuario.dni.ToString();
                    txtCe.Text = usuario.ce.ToString();
                    txtEmail.Text = usuarioBLL.DesencriptarMail(usuario.mail);

                    // 🔹 Cargar relaciones en cascada
                    Division division = divisionBLL.ObtenerPorId(usuario.division.idDivision);

                    // 1) Subdirección
                    cmbSubdireccion.SelectedValue = division.departamento.subdireccion.idSubdireccion;

                    // 2) Forzar carga de departamentos
                    cmbDepartamento.DataSource = departamentoBLL.ObtenerPorSubdireccion(division.departamento.subdireccion.idSubdireccion);
                    cmbDepartamento.DisplayMember = "nombre";
                    cmbDepartamento.ValueMember = "idDepartamento";
                    cmbDepartamento.SelectedValue = division.departamento.idDepartamento;

                    // 3) Forzar carga de divisiones
                    cmbDivision.DataSource = divisionBLL.ObtenerPorDepartamento(division.departamento.idDepartamento);
                    cmbDivision.DisplayMember = "nombre";
                    cmbDivision.ValueMember = "idDivision";
                    cmbDivision.SelectedValue = division.idDivision;

                    // Guardar id temporal
                    this.Tag = idUsuario;
                }
            }
        }

        private void btnDesbloquear_Click(object sender, EventArgs e)
        {
            if (dgvUsuario.CurrentRow != null)
            {
                int idUsuario = (int)dgvUsuario.CurrentRow.Cells["idUsuario"].Value;

                DialogResult result = MessageBox.Show(
                    "¿Está seguro que desea desbloquear este usuario?",
                    "Confirmar Desbloqueo",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (result == DialogResult.Yes)
                {
                    try
                    {
                        // 👇 obtenemos el usuario logueado
                        int idUsuarioLogueado = formMenu.GetIdUsuarioLogueado();

                        usuarioBLL.DesbloquearUsuario(idUsuario, idUsuarioLogueado);

                        CargraUsuario();

                        MessageBox.Show("Usuario desbloqueado y registrado en Bitácora ✅", "Éxito");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error al desbloquear el usuario: " + ex.Message, "Error");
                    }
                }
            }
            else
            {
                MessageBox.Show("Seleccione un usuario de la lista.", "Atención");
            }
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.F1)
            {
                Ayuda.MostrarAyuda("Usuario"); // Cambiá el texto según el formulario
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }
    }
}

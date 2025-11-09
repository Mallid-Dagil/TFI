using BE;
using BLL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TextBox;

namespace TrabajoFinal
{
    public partial class formCopiaSeguridad : Form
    {
        private formMenu formMenu; // Referencia al Formulario anterior
        private Usuario usuarioLogueado;
        private CopiaSeguridadBLL copiaSeguridadBLL = new CopiaSeguridadBLL();
        private BitacoraBLL bitacoraBLL = new BitacoraBLL();
        private UsuarioBLL usuarioBLL = new UsuarioBLL();
        public formCopiaSeguridad(formMenu f1, Usuario user)
        {
            InitializeComponent();
            formMenu = f1;
            usuarioLogueado = user;
        }

        private string rutaSeleccionada = ""; // Para restaurar

        private void btnVolver_Click(object sender, EventArgs e)
        {
            formMenu.Show();
            this.Close();
        }

        private void btnCopiaSeguridad_Click(object sender, EventArgs e)
        {
            try
            {
                string carpetaBackup = @"C:\SQLBackups\";

                // Asegurarse de que existe
                if (!Directory.Exists(carpetaBackup))
                    Directory.CreateDirectory(carpetaBackup);

                string rutaParte1 = Path.Combine(carpetaBackup, "Recinto_Part1.bak");
                string rutaParte2 = Path.Combine(carpetaBackup, "Recinto_Part2.bak");

                copiaSeguridadBLL.GenerarCopiaSeguridad(rutaParte1, rutaParte2, usuarioLogueado.idUsuario);

                MessageBox.Show("Copia de seguridad generada correctamente en C:\\SQLBackups.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al generar la copia: " + ex.Message);
            }
        }

        private void btnSeleccionar_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Title = "Seleccionar copia de seguridad (Parte 1)";
                ofd.Filter = "Archivo de backup (*.bak)|*.bak";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    rutaSeleccionada = ofd.FileName;
                    txtArchivo.Text = rutaSeleccionada;
                }
            }
        }

        private void btnRestaurar_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(rutaSeleccionada))
                {
                    MessageBox.Show("Debe seleccionar un archivo de backup.");
                    return;
                }

                string rutaParte1 = rutaSeleccionada;
                string rutaParte2 = Path.Combine(Path.GetDirectoryName(rutaParte1), "Recinto_Part2.bak");

                if (!File.Exists(rutaParte2))
                {
                    MessageBox.Show("No se encontró la segunda parte del backup en la misma carpeta.");
                    return;
                }

                copiaSeguridadBLL.RestaurarCopiaSeguridad(rutaParte1, rutaParte2, usuarioLogueado.idUsuario);

                MessageBox.Show("Restauración completada.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al restaurar: " + ex.Message);
            }
        }

        private void listBoxCopiaSeguridad_SelectedIndexChanged(object sender, EventArgs e)
        {
            listBoxCopiaSeguridad.Items.Clear();

            if (Directory.Exists(rutaSeleccionada))
            {
                string[] archivos = Directory.GetFiles(rutaSeleccionada, "*_Part1.bak");

                foreach (var archivo in archivos)
                {
                    listBoxCopiaSeguridad.Items.Add(Path.GetFileNameWithoutExtension(archivo));
                }
            }
        }

        private void formCopiaSeguridad_Load(object sender, EventArgs e)
        {
            var permisos = usuarioBLL.ObtenerPatentesPrioridadDirectas(usuarioLogueado.idUsuario);
            //Habilitar o deshabilitar botones según los permisos del usuario
            btnCopiaSeguridad.Enabled = permisos.Any(p => p.nombre == "Copia de Seguridad");
            btnRestaurar.Enabled = permisos.Any(p => p.nombre == "Restaurar");
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.F1)
            {
                Ayuda.MostrarAyuda("Backup"); // Cambiá el texto según el formulario
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }
    }
}

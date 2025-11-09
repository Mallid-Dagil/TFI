using BE;
using BLL;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace TrabajoFinal
{
    public partial class formBitacora : Form
    {
        private formMenu formMenu; // Referencia al Formulario anterior
        private BitacoraBLL bitacoraBLL = new BitacoraBLL();
        public formBitacora(formMenu f1)
        {
            InitializeComponent();
            formMenu = f1; // Asignamos la referencia al formulario anterior

        }

        private void CargarBitacora()
        {
            var lista = bitacoraBLL.ObtenerTodo();

            dgvBitacora.DataSource = null;
            dgvBitacora.DataSource = new BindingList<Bitacora>(lista); // ✅ BindingList para habilitar ordenamiento

            // Configuración general del DataGridView
            dgvBitacora.ReadOnly = true;
            dgvBitacora.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBitacora.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBitacora.AllowUserToOrderColumns = true;
            dgvBitacora.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            // Ocultar columnas que no querés mostrar
            dgvBitacora.Columns["idBitacora"].Visible = false;
            dgvBitacora.Columns["dvh"].Visible = false;
            dgvBitacora.Columns["usuario"].Visible = false; // Ocultamos el objeto Usuario

            // Cambiar header de la columna calculada
            dgvBitacora.Columns["UsuarioNombreCompleto"].HeaderText = "Usuario";

            // Configuración de los DateTimePicker
            dptDesde.Format = DateTimePickerFormat.Custom;
            dptDesde.CustomFormat = "dd/MM/yyyy HH:mm:ss";
            dptDesde.ShowCheckBox = true;

            dptHasta.Format = DateTimePickerFormat.Custom;
            dptHasta.CustomFormat = "dd/MM/yyyy HH:mm:ss";
            dptHasta.ShowCheckBox = true;
        }

        private void formBitacora_Load(object sender, EventArgs e)
        {
            CargarBitacora();

            var listaCriticidad = new List<KeyValuePair<int, string>>
            {
                new KeyValuePair<int, string>(1, "Baja"),
                new KeyValuePair<int, string>(2, "Media"),
                 new KeyValuePair<int, string>(3, "Alta")
            };

            cmbCriticidad.DataSource = listaCriticidad;
            cmbCriticidad.DisplayMember = "Value"; // lo que se muestra
            cmbCriticidad.ValueMember = "Key";     // el valor real
            cmbCriticidad.SelectedIndex = -1;      // arranca vacío


        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            formMenu.Show(); //volvemos a mostrar el ForMenu
            this.Close(); // Cerramos el formulario AdminUsuario
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            DateTime? desde = dptDesde.Checked ? dptDesde.Value : (DateTime?)null;
            DateTime? hasta = dptHasta.Checked ? dptHasta.Value : (DateTime?)null;

            string usuario = txtUsuario.Text.Trim();
            if (usuario == "") usuario = null;

            int? criticidad = null;
            if (cmbCriticidad.SelectedIndex >= 0)
                criticidad = (int)cmbCriticidad.SelectedValue;

            var lista = bitacoraBLL.Buscar(desde, hasta, usuario, criticidad);

            dgvBitacora.DataSource = null;
            dgvBitacora.DataSource = new BindingList<Bitacora>(lista);

            // Ocultar columnas que no querés mostrar
            dgvBitacora.Columns["idBitacora"].Visible = false;
            dgvBitacora.Columns["dvh"].Visible = false;
            dgvBitacora.Columns["usuario"].Visible = false;

            dgvBitacora.Columns["UsuarioNombreCompleto"].HeaderText = "Usuario";

            txtUsuario.Clear();
            cmbCriticidad.SelectedIndex = -1;
        }

        private void btnReporte_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Archivos PDF|*.pdf";
                sfd.Title = "Guardar reporte de Bitácora";
                sfd.FileName = "Reporte_Bitacora.pdf";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        GenerarReportePDF(sfd.FileName);

                        int idUsuarioLogueado = formMenu.GetIdUsuarioLogueado();
                        bitacoraBLL.Agregar("Se generó un reporte de Bitácora", 1, idUsuarioLogueado);
                        MessageBox.Show("Reporte generado correctamente.", "Éxito");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error al generar el reporte: " + ex.Message, "Error");
                    }
                }
            }
        }

        private void GenerarReportePDF(string ruta)
        {
            using (System.IO.FileStream fs = new System.IO.FileStream(ruta, System.IO.FileMode.Create, System.IO.FileAccess.Write, System.IO.FileShare.None))
            {
                Document doc = new Document(PageSize.A4, 10, 10, 10, 10);
                PdfWriter writer = PdfWriter.GetInstance(doc, fs);

                doc.Open();

                // Título (uso explícito de iTextSharp.text.Font)
                iTextSharp.text.Font tituloFont = new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 16, iTextSharp.text.Font.BOLD);
                doc.Add(new Paragraph("Reporte de Bitácora", tituloFont));
                doc.Add(new Paragraph("Generado el: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm")));
                doc.Add(new Paragraph(" "));

                // Tabla con columnas
                PdfPTable tabla = new PdfPTable(4);
                tabla.WidthPercentage = 100;

                // Encabezados
                tabla.AddCell("Fecha y Hora");
                tabla.AddCell("Usuario");
                tabla.AddCell("Detalle");
                tabla.AddCell("Criticidad");

                // Filas (solo lo que se ve en el DataGridView)
                foreach (DataGridViewRow fila in dgvBitacora.Rows)
                {
                    if (!fila.IsNewRow)
                    {
                        tabla.AddCell(fila.Cells["fechaHora"].Value?.ToString() ?? "");
                        tabla.AddCell(fila.Cells["UsuarioNombreCompleto"].Value?.ToString() ?? "");
                        tabla.AddCell(fila.Cells["detalle"].Value?.ToString() ?? "");
                        tabla.AddCell(fila.Cells["criticidad"].Value?.ToString() ?? "");
                    }
                }

                doc.Add(tabla);
                doc.Close();
                writer.Close();
            }
        }

        private void dgvBitacora_ColumnHeaderMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.ColumnIndex < 0 || dgvBitacora.DataSource == null)
                return;

            var columna = dgvBitacora.Columns[e.ColumnIndex];

            // Validar que tenga un DataPropertyName
            if (string.IsNullOrEmpty(columna.DataPropertyName))
            {
                MessageBox.Show("No se puede ordenar esta columna.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Obtener nombre de la columna para volver a ubicarla luego
            string nombreColumna = columna.DataPropertyName;

            // Obtener la lista actual
            var listaBinding = dgvBitacora.DataSource as BindingList<Bitacora>;
            if (listaBinding == null) return;

            var listaActual = listaBinding.ToList();

            // Determinar propiedad y dirección
            var prop = typeof(BE.Bitacora).GetProperty(nombreColumna);
            if (prop == null) return;

            ListSortDirection nuevaDireccion =
                (columna.HeaderCell.SortGlyphDirection == SortOrder.Ascending)
                ? ListSortDirection.Descending
                : ListSortDirection.Ascending;

            try
            {
                // Ordenar con LINQ
                if (nuevaDireccion == ListSortDirection.Ascending)
                    listaActual = listaActual.OrderBy(x => prop.GetValue(x, null)).ToList();
                else
                    listaActual = listaActual.OrderByDescending(x => prop.GetValue(x, null)).ToList();

                // 🔹 Refrescar la grilla después de que el evento termine
                this.BeginInvoke(new Action(() =>
                {
                    dgvBitacora.DataSource = new BindingList<Bitacora>(listaActual);

                    // Buscar nuevamente la columna en el nuevo DataSource
                    var nuevaColumna = dgvBitacora.Columns.Cast<DataGridViewColumn>()
                        .FirstOrDefault(c => c.DataPropertyName == nombreColumna);

                    // Quitar flechas previas
                    foreach (DataGridViewColumn col in dgvBitacora.Columns)
                        col.HeaderCell.SortGlyphDirection = SortOrder.None;

                    // Aplicar flecha a la nueva columna
                    if (nuevaColumna != null)
                    {
                        nuevaColumna.HeaderCell.SortGlyphDirection =
                            (nuevaDireccion == ListSortDirection.Ascending)
                            ? SortOrder.Ascending
                            : SortOrder.Descending;
                    }
                }));
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al ordenar: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.F1)
            {
                Ayuda.MostrarAyuda("Bitacora"); // Cambiá el texto según el formulario
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }
    }
}

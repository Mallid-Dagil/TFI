namespace TrabajoFinal
{
    partial class formAdministrarDivision
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.datosUsuario = new System.Windows.Forms.GroupBox();
            this.txtDivision = new System.Windows.Forms.TextBox();
            this.cmbDepartamento = new System.Windows.Forms.ComboBox();
            this.cmbSubdireccion = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.btnBuscar = new System.Windows.Forms.Button();
            this.btnModificar = new System.Windows.Forms.Button();
            this.btnEliminar = new System.Windows.Forms.Button();
            this.btnAgregar = new System.Windows.Forms.Button();
            this.dgvDivision = new System.Windows.Forms.DataGridView();
            this.btnVolver = new System.Windows.Forms.Button();
            this.datosUsuario.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDivision)).BeginInit();
            this.SuspendLayout();
            // 
            // datosUsuario
            // 
            this.datosUsuario.Controls.Add(this.txtDivision);
            this.datosUsuario.Controls.Add(this.cmbDepartamento);
            this.datosUsuario.Controls.Add(this.cmbSubdireccion);
            this.datosUsuario.Controls.Add(this.label3);
            this.datosUsuario.Controls.Add(this.label2);
            this.datosUsuario.Controls.Add(this.label1);
            this.datosUsuario.Location = new System.Drawing.Point(12, 12);
            this.datosUsuario.Name = "datosUsuario";
            this.datosUsuario.Size = new System.Drawing.Size(304, 188);
            this.datosUsuario.TabIndex = 27;
            this.datosUsuario.TabStop = false;
            this.datosUsuario.Text = "Ingrese Datos de la División";
            // 
            // txtDivision
            // 
            this.txtDivision.Location = new System.Drawing.Point(85, 149);
            this.txtDivision.Name = "txtDivision";
            this.txtDivision.Size = new System.Drawing.Size(213, 20);
            this.txtDivision.TabIndex = 22;
            // 
            // cmbDepartamento
            // 
            this.cmbDepartamento.FormattingEnabled = true;
            this.cmbDepartamento.Items.AddRange(new object[] {
            "SUBDICRIEFOR",
            "SUBDIQUI",
            "SUBFORDIG"});
            this.cmbDepartamento.Location = new System.Drawing.Point(85, 102);
            this.cmbDepartamento.Name = "cmbDepartamento";
            this.cmbDepartamento.Size = new System.Drawing.Size(213, 21);
            this.cmbDepartamento.TabIndex = 7;
            // 
            // cmbSubdireccion
            // 
            this.cmbSubdireccion.FormattingEnabled = true;
            this.cmbSubdireccion.Items.AddRange(new object[] {
            "SUBDICRIEFOR",
            "SUBDIQUI",
            "SUBFORDIG"});
            this.cmbSubdireccion.Location = new System.Drawing.Point(85, 51);
            this.cmbSubdireccion.Name = "cmbSubdireccion";
            this.cmbSubdireccion.Size = new System.Drawing.Size(213, 21);
            this.cmbSubdireccion.TabIndex = 7;
            this.cmbSubdireccion.SelectedIndexChanged += new System.EventHandler(this.cmbSubdireccion_SelectedIndexChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(35, 156);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(44, 13);
            this.label3.TabIndex = 4;
            this.label3.Text = "Division";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(5, 110);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(74, 13);
            this.label2.TabIndex = 4;
            this.label2.Text = "Departamento";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(10, 54);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(69, 13);
            this.label1.TabIndex = 4;
            this.label1.Text = "Subdirección";
            // 
            // btnBuscar
            // 
            this.btnBuscar.Location = new System.Drawing.Point(136, 206);
            this.btnBuscar.Name = "btnBuscar";
            this.btnBuscar.Size = new System.Drawing.Size(75, 23);
            this.btnBuscar.TabIndex = 23;
            this.btnBuscar.Text = "Buscar";
            this.btnBuscar.UseVisualStyleBackColor = true;
            this.btnBuscar.Click += new System.EventHandler(this.btnBuscar_Click);
            // 
            // btnModificar
            // 
            this.btnModificar.Location = new System.Drawing.Point(625, 235);
            this.btnModificar.Name = "btnModificar";
            this.btnModificar.Size = new System.Drawing.Size(75, 23);
            this.btnModificar.TabIndex = 24;
            this.btnModificar.Text = "Modificar";
            this.btnModificar.UseVisualStyleBackColor = true;
            this.btnModificar.Click += new System.EventHandler(this.btnModificar_Click);
            // 
            // btnEliminar
            // 
            this.btnEliminar.Location = new System.Drawing.Point(466, 235);
            this.btnEliminar.Name = "btnEliminar";
            this.btnEliminar.Size = new System.Drawing.Size(75, 23);
            this.btnEliminar.TabIndex = 25;
            this.btnEliminar.Text = "Eliminar";
            this.btnEliminar.UseVisualStyleBackColor = true;
            this.btnEliminar.Click += new System.EventHandler(this.btnEliminar_Click);
            // 
            // btnAgregar
            // 
            this.btnAgregar.Location = new System.Drawing.Point(321, 235);
            this.btnAgregar.Name = "btnAgregar";
            this.btnAgregar.Size = new System.Drawing.Size(75, 23);
            this.btnAgregar.TabIndex = 26;
            this.btnAgregar.Text = "Agregar";
            this.btnAgregar.UseVisualStyleBackColor = true;
            this.btnAgregar.Click += new System.EventHandler(this.btnAgregar_Click);
            // 
            // dgvDivision
            // 
            this.dgvDivision.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDivision.Location = new System.Drawing.Point(321, 12);
            this.dgvDivision.Name = "dgvDivision";
            this.dgvDivision.Size = new System.Drawing.Size(552, 217);
            this.dgvDivision.TabIndex = 22;
            this.dgvDivision.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvDivision_CellClick);
            // 
            // btnVolver
            // 
            this.btnVolver.Location = new System.Drawing.Point(798, 235);
            this.btnVolver.Name = "btnVolver";
            this.btnVolver.Size = new System.Drawing.Size(75, 23);
            this.btnVolver.TabIndex = 24;
            this.btnVolver.Text = "Volver";
            this.btnVolver.UseVisualStyleBackColor = true;
            this.btnVolver.Click += new System.EventHandler(this.btnVolver_Click);
            // 
            // formAdministrarDivision
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(882, 270);
            this.Controls.Add(this.datosUsuario);
            this.Controls.Add(this.btnBuscar);
            this.Controls.Add(this.btnVolver);
            this.Controls.Add(this.btnModificar);
            this.Controls.Add(this.btnEliminar);
            this.Controls.Add(this.btnAgregar);
            this.Controls.Add(this.dgvDivision);
            this.Name = "formAdministrarDivision";
            this.Text = "formAdministrarDivision";
            this.Load += new System.EventHandler(this.formAdministrarDivision_Load);
            this.datosUsuario.ResumeLayout(false);
            this.datosUsuario.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDivision)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox datosUsuario;
        private System.Windows.Forms.TextBox txtDivision;
        private System.Windows.Forms.ComboBox cmbDepartamento;
        private System.Windows.Forms.ComboBox cmbSubdireccion;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnBuscar;
        private System.Windows.Forms.Button btnModificar;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.Button btnAgregar;
        private System.Windows.Forms.DataGridView dgvDivision;
        private System.Windows.Forms.Button btnVolver;
    }
}
namespace TrabajoFinal
{
    partial class formAdministrarDireccion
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
            this.btnDivision = new System.Windows.Forms.Button();
            this.btnDepartamento = new System.Windows.Forms.Button();
            this.btnSubdireccion = new System.Windows.Forms.Button();
            this.dgvAdministrarDireccion = new System.Windows.Forms.DataGridView();
            this.btnVolver = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAdministrarDireccion)).BeginInit();
            this.SuspendLayout();
            // 
            // btnDivision
            // 
            this.btnDivision.Location = new System.Drawing.Point(331, 379);
            this.btnDivision.Name = "btnDivision";
            this.btnDivision.Size = new System.Drawing.Size(86, 23);
            this.btnDivision.TabIndex = 10;
            this.btnDivision.Text = "División";
            this.btnDivision.UseVisualStyleBackColor = true;
            this.btnDivision.Click += new System.EventHandler(this.btnDivision_Click);
            // 
            // btnDepartamento
            // 
            this.btnDepartamento.Location = new System.Drawing.Point(156, 379);
            this.btnDepartamento.Name = "btnDepartamento";
            this.btnDepartamento.Size = new System.Drawing.Size(86, 23);
            this.btnDepartamento.TabIndex = 11;
            this.btnDepartamento.Text = "Departamento";
            this.btnDepartamento.UseVisualStyleBackColor = true;
            this.btnDepartamento.Click += new System.EventHandler(this.btnDepartamento_Click);
            // 
            // btnSubdireccion
            // 
            this.btnSubdireccion.Location = new System.Drawing.Point(12, 379);
            this.btnSubdireccion.Name = "btnSubdireccion";
            this.btnSubdireccion.Size = new System.Drawing.Size(86, 23);
            this.btnSubdireccion.TabIndex = 12;
            this.btnSubdireccion.Text = "Subdirección";
            this.btnSubdireccion.UseVisualStyleBackColor = true;
            this.btnSubdireccion.Click += new System.EventHandler(this.btnSubdireccion_Click);
            // 
            // dgvAdministrarDireccion
            // 
            this.dgvAdministrarDireccion.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAdministrarDireccion.Location = new System.Drawing.Point(12, 12);
            this.dgvAdministrarDireccion.Name = "dgvAdministrarDireccion";
            this.dgvAdministrarDireccion.Size = new System.Drawing.Size(574, 356);
            this.dgvAdministrarDireccion.TabIndex = 9;
            // 
            // btnVolver
            // 
            this.btnVolver.Location = new System.Drawing.Point(500, 379);
            this.btnVolver.Name = "btnVolver";
            this.btnVolver.Size = new System.Drawing.Size(86, 23);
            this.btnVolver.TabIndex = 10;
            this.btnVolver.Text = "Volver";
            this.btnVolver.UseVisualStyleBackColor = true;
            this.btnVolver.Click += new System.EventHandler(this.btnVolver_Click);
            // 
            // formAdministrarDireccion
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(599, 414);
            this.Controls.Add(this.btnVolver);
            this.Controls.Add(this.btnDivision);
            this.Controls.Add(this.btnDepartamento);
            this.Controls.Add(this.btnSubdireccion);
            this.Controls.Add(this.dgvAdministrarDireccion);
            this.Name = "formAdministrarDireccion";
            this.Text = "formAdministrarDireccion";
            this.Load += new System.EventHandler(this.formAdministrarDireccion_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvAdministrarDireccion)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnDivision;
        private System.Windows.Forms.Button btnDepartamento;
        private System.Windows.Forms.Button btnSubdireccion;
        private System.Windows.Forms.DataGridView dgvAdministrarDireccion;
        private System.Windows.Forms.Button btnVolver;
    }
}
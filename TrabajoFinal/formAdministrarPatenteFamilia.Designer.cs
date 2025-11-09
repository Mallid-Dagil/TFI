namespace TrabajoFinal
{
    partial class formAdministrarPatenteFamilia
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
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.btnAsignarPermisosUsuario = new System.Windows.Forms.Button();
            this.btnGestionarPatente = new System.Windows.Forms.Button();
            this.btnGestionarFamilia = new System.Windows.Forms.Button();
            this.btnVolver = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(10, 11);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.Size = new System.Drawing.Size(430, 254);
            this.dataGridView1.TabIndex = 38;
            // 
            // btnAsignarPermisosUsuario
            // 
            this.btnAsignarPermisosUsuario.Location = new System.Drawing.Point(230, 271);
            this.btnAsignarPermisosUsuario.Name = "btnAsignarPermisosUsuario";
            this.btnAsignarPermisosUsuario.Size = new System.Drawing.Size(97, 36);
            this.btnAsignarPermisosUsuario.TabIndex = 35;
            this.btnAsignarPermisosUsuario.Text = "Asignar Permisos a Usuario";
            this.btnAsignarPermisosUsuario.UseVisualStyleBackColor = true;
            this.btnAsignarPermisosUsuario.Click += new System.EventHandler(this.btnAsignarPermisosUsuario_Click);
            // 
            // btnGestionarPatente
            // 
            this.btnGestionarPatente.Location = new System.Drawing.Point(10, 271);
            this.btnGestionarPatente.Name = "btnGestionarPatente";
            this.btnGestionarPatente.Size = new System.Drawing.Size(97, 36);
            this.btnGestionarPatente.TabIndex = 36;
            this.btnGestionarPatente.Text = "Gestionar Patente";
            this.btnGestionarPatente.UseVisualStyleBackColor = true;
            this.btnGestionarPatente.Click += new System.EventHandler(this.btnGestionarPatente_Click);
            // 
            // btnGestionarFamilia
            // 
            this.btnGestionarFamilia.Location = new System.Drawing.Point(118, 271);
            this.btnGestionarFamilia.Name = "btnGestionarFamilia";
            this.btnGestionarFamilia.Size = new System.Drawing.Size(97, 36);
            this.btnGestionarFamilia.TabIndex = 37;
            this.btnGestionarFamilia.Text = "Getionar Familia";
            this.btnGestionarFamilia.UseVisualStyleBackColor = true;
            this.btnGestionarFamilia.Click += new System.EventHandler(this.btnGestionarFamilia_Click);
            // 
            // btnVolver
            // 
            this.btnVolver.Location = new System.Drawing.Point(343, 271);
            this.btnVolver.Name = "btnVolver";
            this.btnVolver.Size = new System.Drawing.Size(97, 36);
            this.btnVolver.TabIndex = 35;
            this.btnVolver.Text = "Volver";
            this.btnVolver.UseVisualStyleBackColor = true;
            this.btnVolver.Click += new System.EventHandler(this.btnVolver_Click);
            // 
            // formAdministrarPatenteFamilia
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(448, 314);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.btnVolver);
            this.Controls.Add(this.btnAsignarPermisosUsuario);
            this.Controls.Add(this.btnGestionarPatente);
            this.Controls.Add(this.btnGestionarFamilia);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "formAdministrarPatenteFamilia";
            this.Text = "formAdministrarPatenteFamilia";
            this.Load += new System.EventHandler(this.formAdministrarPatenteFamilia_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button btnAsignarPermisosUsuario;
        private System.Windows.Forms.Button btnGestionarPatente;
        private System.Windows.Forms.Button btnGestionarFamilia;
        private System.Windows.Forms.Button btnVolver;
    }
}
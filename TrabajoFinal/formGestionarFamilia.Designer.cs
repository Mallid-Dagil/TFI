namespace TrabajoFinal
{
    partial class formGestionarFamilia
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
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.txtNombre = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.dgvGestionarFamilia = new System.Windows.Forms.DataGridView();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.chkseleccionarTodo = new System.Windows.Forms.CheckBox();
            this.chkListPatentesFamilia = new System.Windows.Forms.CheckedListBox();
            this.btnAgregar = new System.Windows.Forms.Button();
            this.btnVolver = new System.Windows.Forms.Button();
            this.btnAsignarPatente = new System.Windows.Forms.Button();
            this.btnEliminarPatente = new System.Windows.Forms.Button();
            this.btnEliminarFamilia = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvGestionarFamilia)).BeginInit();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.txtNombre);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Location = new System.Drawing.Point(12, 22);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(204, 86);
            this.groupBox1.TabIndex = 39;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Familia";
            // 
            // txtNombre
            // 
            this.txtNombre.Location = new System.Drawing.Point(9, 41);
            this.txtNombre.Name = "txtNombre";
            this.txtNombre.Size = new System.Drawing.Size(188, 20);
            this.txtNombre.TabIndex = 23;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(6, 25);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(44, 13);
            this.label1.TabIndex = 4;
            this.label1.Text = "Nombre";
            // 
            // dgvGestionarFamilia
            // 
            this.dgvGestionarFamilia.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvGestionarFamilia.Location = new System.Drawing.Point(222, 22);
            this.dgvGestionarFamilia.Name = "dgvGestionarFamilia";
            this.dgvGestionarFamilia.RowHeadersWidth = 51;
            this.dgvGestionarFamilia.Size = new System.Drawing.Size(572, 234);
            this.dgvGestionarFamilia.TabIndex = 40;
            this.dgvGestionarFamilia.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvGestionarFamilia_CellClick);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.chkseleccionarTodo);
            this.groupBox2.Controls.Add(this.chkListPatentesFamilia);
            this.groupBox2.Location = new System.Drawing.Point(12, 114);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(204, 176);
            this.groupBox2.TabIndex = 40;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Patentes";
            // 
            // chkseleccionarTodo
            // 
            this.chkseleccionarTodo.AutoSize = true;
            this.chkseleccionarTodo.Location = new System.Drawing.Point(9, 19);
            this.chkseleccionarTodo.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.chkseleccionarTodo.Name = "chkseleccionarTodo";
            this.chkseleccionarTodo.Size = new System.Drawing.Size(110, 17);
            this.chkseleccionarTodo.TabIndex = 47;
            this.chkseleccionarTodo.Text = "Seleccionar Todo";
            this.chkseleccionarTodo.UseVisualStyleBackColor = true;
            this.chkseleccionarTodo.CheckedChanged += new System.EventHandler(this.chkseleccionarTodo_CheckedChanged);
            // 
            // chkListPatentesFamilia
            // 
            this.chkListPatentesFamilia.FormattingEnabled = true;
            this.chkListPatentesFamilia.Location = new System.Drawing.Point(8, 37);
            this.chkListPatentesFamilia.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.chkListPatentesFamilia.Name = "chkListPatentesFamilia";
            this.chkListPatentesFamilia.Size = new System.Drawing.Size(188, 124);
            this.chkListPatentesFamilia.TabIndex = 46;
            this.chkListPatentesFamilia.MouseDown += new System.Windows.Forms.MouseEventHandler(this.chkListPatentesFamilia_MouseDown);
            // 
            // btnAgregar
            // 
            this.btnAgregar.Location = new System.Drawing.Point(222, 267);
            this.btnAgregar.Name = "btnAgregar";
            this.btnAgregar.Size = new System.Drawing.Size(91, 23);
            this.btnAgregar.TabIndex = 41;
            this.btnAgregar.Text = "Agregar";
            this.btnAgregar.UseVisualStyleBackColor = true;
            this.btnAgregar.Click += new System.EventHandler(this.btnAgregar_Click);
            // 
            // btnVolver
            // 
            this.btnVolver.Location = new System.Drawing.Point(703, 268);
            this.btnVolver.Name = "btnVolver";
            this.btnVolver.Size = new System.Drawing.Size(91, 23);
            this.btnVolver.TabIndex = 41;
            this.btnVolver.Text = "Volver";
            this.btnVolver.UseVisualStyleBackColor = true;
            this.btnVolver.Click += new System.EventHandler(this.btnVolver_Click);
            // 
            // btnAsignarPatente
            // 
            this.btnAsignarPatente.Location = new System.Drawing.Point(335, 268);
            this.btnAsignarPatente.Name = "btnAsignarPatente";
            this.btnAsignarPatente.Size = new System.Drawing.Size(91, 23);
            this.btnAsignarPatente.TabIndex = 41;
            this.btnAsignarPatente.Text = "Asignar Patente";
            this.btnAsignarPatente.UseVisualStyleBackColor = true;
            this.btnAsignarPatente.Click += new System.EventHandler(this.btnAsignarPatente_Click);
            // 
            // btnEliminarPatente
            // 
            this.btnEliminarPatente.Location = new System.Drawing.Point(455, 268);
            this.btnEliminarPatente.Name = "btnEliminarPatente";
            this.btnEliminarPatente.Size = new System.Drawing.Size(91, 23);
            this.btnEliminarPatente.TabIndex = 41;
            this.btnEliminarPatente.Text = "Eliminar Patente";
            this.btnEliminarPatente.UseVisualStyleBackColor = true;
            this.btnEliminarPatente.Click += new System.EventHandler(this.btnEliminarPatente_Click);
            // 
            // btnEliminarFamilia
            // 
            this.btnEliminarFamilia.Location = new System.Drawing.Point(577, 268);
            this.btnEliminarFamilia.Name = "btnEliminarFamilia";
            this.btnEliminarFamilia.Size = new System.Drawing.Size(91, 23);
            this.btnEliminarFamilia.TabIndex = 41;
            this.btnEliminarFamilia.Text = "Eliminar Familia";
            this.btnEliminarFamilia.UseVisualStyleBackColor = true;
            this.btnEliminarFamilia.Click += new System.EventHandler(this.btnEliminarFamilia_Click);
            // 
            // formGestionarFamilia
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(806, 301);
            this.Controls.Add(this.btnVolver);
            this.Controls.Add(this.btnEliminarFamilia);
            this.Controls.Add(this.btnEliminarPatente);
            this.Controls.Add(this.btnAsignarPatente);
            this.Controls.Add(this.btnAgregar);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.dgvGestionarFamilia);
            this.Controls.Add(this.groupBox1);
            this.Name = "formGestionarFamilia";
            this.Text = "Familia";
            this.Load += new System.EventHandler(this.formGestionarFamilia_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvGestionarFamilia)).EndInit();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView dgvGestionarFamilia;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Button btnAgregar;
        private System.Windows.Forms.Button btnVolver;
        private System.Windows.Forms.Button btnAsignarPatente;
        private System.Windows.Forms.Button btnEliminarPatente;
        private System.Windows.Forms.Button btnEliminarFamilia;
        private System.Windows.Forms.CheckedListBox chkListPatentesFamilia;
        private System.Windows.Forms.CheckBox chkseleccionarTodo;
    }
}
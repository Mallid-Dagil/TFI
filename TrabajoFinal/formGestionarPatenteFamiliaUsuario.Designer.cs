namespace TrabajoFinal
{
    partial class formGestionarPatenteFamiliaUsuario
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
            this.dgvPatenteFamiliaUsuario = new System.Windows.Forms.DataGridView();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.cmbUsuario = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.cmbFamilia = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.btnEliminarPatente = new System.Windows.Forms.Button();
            this.btnAsignarPatente = new System.Windows.Forms.Button();
            this.btnAsignarFamilia = new System.Windows.Forms.Button();
            this.btnEliminarFamilia = new System.Windows.Forms.Button();
            this.btnVolver = new System.Windows.Forms.Button();
            this.chkLisPatentes = new System.Windows.Forms.CheckedListBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.chkseleccionarTodo = new System.Windows.Forms.CheckBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPatenteFamiliaUsuario)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvPatenteFamiliaUsuario
            // 
            this.dgvPatenteFamiliaUsuario.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPatenteFamiliaUsuario.Location = new System.Drawing.Point(324, 15);
            this.dgvPatenteFamiliaUsuario.Margin = new System.Windows.Forms.Padding(4);
            this.dgvPatenteFamiliaUsuario.Name = "dgvPatenteFamiliaUsuario";
            this.dgvPatenteFamiliaUsuario.RowHeadersWidth = 51;
            this.dgvPatenteFamiliaUsuario.Size = new System.Drawing.Size(741, 402);
            this.dgvPatenteFamiliaUsuario.TabIndex = 38;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.cmbUsuario);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.cmbFamilia);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Location = new System.Drawing.Point(16, 15);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(4);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(4);
            this.groupBox1.Size = new System.Drawing.Size(300, 165);
            this.groupBox1.TabIndex = 39;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Patente";
            // 
            // cmbUsuario
            // 
            this.cmbUsuario.FormattingEnabled = true;
            this.cmbUsuario.Location = new System.Drawing.Point(12, 112);
            this.cmbUsuario.Margin = new System.Windows.Forms.Padding(4);
            this.cmbUsuario.Name = "cmbUsuario";
            this.cmbUsuario.Size = new System.Drawing.Size(279, 24);
            this.cmbUsuario.TabIndex = 5;
            this.cmbUsuario.SelectedIndexChanged += new System.EventHandler(this.cmbUsuario_SelectedIndexChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(8, 92);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(54, 16);
            this.label2.TabIndex = 4;
            this.label2.Text = "Usuario";
            // 
            // cmbFamilia
            // 
            this.cmbFamilia.FormattingEnabled = true;
            this.cmbFamilia.Location = new System.Drawing.Point(12, 50);
            this.cmbFamilia.Margin = new System.Windows.Forms.Padding(4);
            this.cmbFamilia.Name = "cmbFamilia";
            this.cmbFamilia.Size = new System.Drawing.Size(279, 24);
            this.cmbFamilia.TabIndex = 5;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(8, 31);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(51, 16);
            this.label1.TabIndex = 4;
            this.label1.Text = "Familia";
            // 
            // btnEliminarPatente
            // 
            this.btnEliminarPatente.Location = new System.Drawing.Point(484, 425);
            this.btnEliminarPatente.Margin = new System.Windows.Forms.Padding(4);
            this.btnEliminarPatente.Name = "btnEliminarPatente";
            this.btnEliminarPatente.Size = new System.Drawing.Size(121, 28);
            this.btnEliminarPatente.TabIndex = 42;
            this.btnEliminarPatente.Text = "Eliminar Patente";
            this.btnEliminarPatente.UseVisualStyleBackColor = true;
            this.btnEliminarPatente.Click += new System.EventHandler(this.btnEliminarPatente_Click);
            // 
            // btnAsignarPatente
            // 
            this.btnAsignarPatente.Location = new System.Drawing.Point(324, 425);
            this.btnAsignarPatente.Margin = new System.Windows.Forms.Padding(4);
            this.btnAsignarPatente.Name = "btnAsignarPatente";
            this.btnAsignarPatente.Size = new System.Drawing.Size(121, 28);
            this.btnAsignarPatente.TabIndex = 43;
            this.btnAsignarPatente.Text = "Asignar Patente";
            this.btnAsignarPatente.UseVisualStyleBackColor = true;
            this.btnAsignarPatente.Click += new System.EventHandler(this.btnAsignarPatente_Click);
            // 
            // btnAsignarFamilia
            // 
            this.btnAsignarFamilia.Location = new System.Drawing.Point(632, 425);
            this.btnAsignarFamilia.Margin = new System.Windows.Forms.Padding(4);
            this.btnAsignarFamilia.Name = "btnAsignarFamilia";
            this.btnAsignarFamilia.Size = new System.Drawing.Size(121, 28);
            this.btnAsignarFamilia.TabIndex = 43;
            this.btnAsignarFamilia.Text = "Asignar Familia";
            this.btnAsignarFamilia.UseVisualStyleBackColor = true;
            this.btnAsignarFamilia.Click += new System.EventHandler(this.btnAsignarFamilia_Click);
            // 
            // btnEliminarFamilia
            // 
            this.btnEliminarFamilia.Location = new System.Drawing.Point(792, 425);
            this.btnEliminarFamilia.Margin = new System.Windows.Forms.Padding(4);
            this.btnEliminarFamilia.Name = "btnEliminarFamilia";
            this.btnEliminarFamilia.Size = new System.Drawing.Size(121, 28);
            this.btnEliminarFamilia.TabIndex = 42;
            this.btnEliminarFamilia.Text = "Eliminar Familia";
            this.btnEliminarFamilia.UseVisualStyleBackColor = true;
            this.btnEliminarFamilia.Click += new System.EventHandler(this.btnEliminarFamilia_Click);
            // 
            // btnVolver
            // 
            this.btnVolver.Location = new System.Drawing.Point(944, 425);
            this.btnVolver.Margin = new System.Windows.Forms.Padding(4);
            this.btnVolver.Name = "btnVolver";
            this.btnVolver.Size = new System.Drawing.Size(121, 28);
            this.btnVolver.TabIndex = 42;
            this.btnVolver.Text = "Volver";
            this.btnVolver.UseVisualStyleBackColor = true;
            this.btnVolver.Click += new System.EventHandler(this.btnVolver_Click);
            // 
            // chkLisPatentes
            // 
            this.chkLisPatentes.FormattingEnabled = true;
            this.chkLisPatentes.Location = new System.Drawing.Point(11, 50);
            this.chkLisPatentes.Name = "chkLisPatentes";
            this.chkLisPatentes.Size = new System.Drawing.Size(279, 208);
            this.chkLisPatentes.TabIndex = 45;
            this.chkLisPatentes.MouseDown += new System.Windows.Forms.MouseEventHandler(this.chkLisPatentes_MouseDown);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.chkseleccionarTodo);
            this.groupBox2.Controls.Add(this.chkLisPatentes);
            this.groupBox2.Location = new System.Drawing.Point(16, 187);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(301, 267);
            this.groupBox2.TabIndex = 46;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Patentes";
            // 
            // chkseleccionarTodo
            // 
            this.chkseleccionarTodo.AutoSize = true;
            this.chkseleccionarTodo.Location = new System.Drawing.Point(12, 23);
            this.chkseleccionarTodo.Name = "chkseleccionarTodo";
            this.chkseleccionarTodo.Size = new System.Drawing.Size(137, 20);
            this.chkseleccionarTodo.TabIndex = 46;
            this.chkseleccionarTodo.Text = "Seleccionar Todo";
            this.chkseleccionarTodo.UseVisualStyleBackColor = true;
            this.chkseleccionarTodo.CheckedChanged += new System.EventHandler(this.chkseleccionarTodo_CheckedChanged);
            // 
            // formGestionarPatenteFamiliaUsuario
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1081, 466);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.btnVolver);
            this.Controls.Add(this.btnEliminarFamilia);
            this.Controls.Add(this.btnAsignarFamilia);
            this.Controls.Add(this.btnEliminarPatente);
            this.Controls.Add(this.btnAsignarPatente);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.dgvPatenteFamiliaUsuario);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "formGestionarPatenteFamiliaUsuario";
            this.Text = "formGestionarPatenteFamiliaUsuario";
            this.Load += new System.EventHandler(this.formGestionarPatenteFamiliaUsuario_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPatenteFamiliaUsuario)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvPatenteFamiliaUsuario;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.ComboBox cmbUsuario;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cmbFamilia;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnEliminarPatente;
        private System.Windows.Forms.Button btnAsignarPatente;
        private System.Windows.Forms.Button btnAsignarFamilia;
        private System.Windows.Forms.Button btnEliminarFamilia;
        private System.Windows.Forms.Button btnVolver;
        private System.Windows.Forms.CheckedListBox chkLisPatentes;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.CheckBox chkseleccionarTodo;
    }
}
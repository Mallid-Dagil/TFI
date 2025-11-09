namespace TrabajoFinal
{
    partial class formCopiaSeguridad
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(formCopiaSeguridad));
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.txtArchivo = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.listBoxCopiaSeguridad = new System.Windows.Forms.ListBox();
            this.label1 = new System.Windows.Forms.Label();
            this.btnSeleccionar = new System.Windows.Forms.Button();
            this.btnRestaurar = new System.Windows.Forms.Button();
            this.btnCopiaSeguridad = new System.Windows.Forms.Button();
            this.btnVolver = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(17, 18);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(2);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(250, 140);
            this.pictureBox1.TabIndex = 28;
            this.pictureBox1.TabStop = false;
            // 
            // txtArchivo
            // 
            this.txtArchivo.Location = new System.Drawing.Point(292, 45);
            this.txtArchivo.Margin = new System.Windows.Forms.Padding(2);
            this.txtArchivo.Name = "txtArchivo";
            this.txtArchivo.ReadOnly = true;
            this.txtArchivo.Size = new System.Drawing.Size(389, 20);
            this.txtArchivo.TabIndex = 27;
            this.txtArchivo.Tag = "lblCarpeta";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(289, 30);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(43, 13);
            this.label2.TabIndex = 26;
            this.label2.Tag = "lblCarpeta";
            this.label2.Text = "Archivo";
            // 
            // listBoxCopiaSeguridad
            // 
            this.listBoxCopiaSeguridad.FormattingEnabled = true;
            this.listBoxCopiaSeguridad.Items.AddRange(new object[] {
            "Copia 1",
            "Copia 2",
            "Copia 3"});
            this.listBoxCopiaSeguridad.Location = new System.Drawing.Point(17, 193);
            this.listBoxCopiaSeguridad.Margin = new System.Windows.Forms.Padding(2);
            this.listBoxCopiaSeguridad.Name = "listBoxCopiaSeguridad";
            this.listBoxCopiaSeguridad.Size = new System.Drawing.Size(767, 212);
            this.listBoxCopiaSeguridad.TabIndex = 25;
            this.listBoxCopiaSeguridad.SelectedIndexChanged += new System.EventHandler(this.listBoxCopiaSeguridad_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(17, 178);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(45, 13);
            this.label1.TabIndex = 24;
            this.label1.Tag = "lblCopias";
            this.label1.Text = "Copias";
            // 
            // btnSeleccionar
            // 
            this.btnSeleccionar.BackColor = System.Drawing.Color.PowderBlue;
            this.btnSeleccionar.Location = new System.Drawing.Point(685, 39);
            this.btnSeleccionar.Margin = new System.Windows.Forms.Padding(2);
            this.btnSeleccionar.Name = "btnSeleccionar";
            this.btnSeleccionar.Size = new System.Drawing.Size(98, 30);
            this.btnSeleccionar.TabIndex = 23;
            this.btnSeleccionar.Tag = "btnSeleccionarCarpeta";
            this.btnSeleccionar.Text = "Seleccionar";
            this.btnSeleccionar.UseVisualStyleBackColor = false;
            this.btnSeleccionar.Click += new System.EventHandler(this.btnSeleccionar_Click);
            // 
            // btnRestaurar
            // 
            this.btnRestaurar.BackColor = System.Drawing.Color.PowderBlue;
            this.btnRestaurar.Location = new System.Drawing.Point(411, 78);
            this.btnRestaurar.Name = "btnRestaurar";
            this.btnRestaurar.Size = new System.Drawing.Size(98, 42);
            this.btnRestaurar.TabIndex = 22;
            this.btnRestaurar.Tag = "btnRestore";
            this.btnRestaurar.Text = "&Restaurar";
            this.btnRestaurar.UseVisualStyleBackColor = false;
            this.btnRestaurar.Click += new System.EventHandler(this.btnRestaurar_Click);
            // 
            // btnCopiaSeguridad
            // 
            this.btnCopiaSeguridad.BackColor = System.Drawing.Color.PowderBlue;
            this.btnCopiaSeguridad.Location = new System.Drawing.Point(292, 78);
            this.btnCopiaSeguridad.Name = "btnCopiaSeguridad";
            this.btnCopiaSeguridad.Size = new System.Drawing.Size(98, 42);
            this.btnCopiaSeguridad.TabIndex = 21;
            this.btnCopiaSeguridad.Tag = "btnBackup";
            this.btnCopiaSeguridad.Text = "&Copia de Seguridad";
            this.btnCopiaSeguridad.UseVisualStyleBackColor = false;
            this.btnCopiaSeguridad.Click += new System.EventHandler(this.btnCopiaSeguridad_Click);
            // 
            // btnVolver
            // 
            this.btnVolver.BackColor = System.Drawing.Color.PowderBlue;
            this.btnVolver.Location = new System.Drawing.Point(525, 78);
            this.btnVolver.Name = "btnVolver";
            this.btnVolver.Size = new System.Drawing.Size(98, 42);
            this.btnVolver.TabIndex = 22;
            this.btnVolver.Tag = "btnRestore";
            this.btnVolver.Text = "Volver";
            this.btnVolver.UseVisualStyleBackColor = false;
            this.btnVolver.Click += new System.EventHandler(this.btnVolver_Click);
            // 
            // formCopiaSeguridad
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.txtArchivo);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.listBoxCopiaSeguridad);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnSeleccionar);
            this.Controls.Add(this.btnVolver);
            this.Controls.Add(this.btnRestaurar);
            this.Controls.Add(this.btnCopiaSeguridad);
            this.Name = "formCopiaSeguridad";
            this.Text = "formCopiaSeguridad";
            this.Load += new System.EventHandler(this.formCopiaSeguridad_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.TextBox txtArchivo;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ListBox listBoxCopiaSeguridad;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnSeleccionar;
        private System.Windows.Forms.Button btnRestaurar;
        private System.Windows.Forms.Button btnCopiaSeguridad;
        private System.Windows.Forms.Button btnVolver;
    }
}
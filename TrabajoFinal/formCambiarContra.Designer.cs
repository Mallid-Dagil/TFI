namespace TrabajoFinal
{
    partial class formCambiarContra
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
            this.label4 = new System.Windows.Forms.Label();
            this.datosUsuario = new System.Windows.Forms.GroupBox();
            this.txtContarsena = new System.Windows.Forms.TextBox();
            this.txtNuevaContra = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.btnVolver = new System.Windows.Forms.Button();
            this.btnGuardar = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.txtRepetirNuevaContra = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.datosUsuario.SuspendLayout();
            this.SuspendLayout();
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 27.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(50, 9);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(358, 42);
            this.label4.TabIndex = 15;
            this.label4.Text = "Cambiar Contrseña";
            // 
            // datosUsuario
            // 
            this.datosUsuario.Controls.Add(this.txtContarsena);
            this.datosUsuario.Controls.Add(this.txtNuevaContra);
            this.datosUsuario.Controls.Add(this.label3);
            this.datosUsuario.Controls.Add(this.btnVolver);
            this.datosUsuario.Controls.Add(this.btnGuardar);
            this.datosUsuario.Controls.Add(this.label1);
            this.datosUsuario.Controls.Add(this.txtRepetirNuevaContra);
            this.datosUsuario.Controls.Add(this.label2);
            this.datosUsuario.Location = new System.Drawing.Point(11, 83);
            this.datosUsuario.Name = "datosUsuario";
            this.datosUsuario.Size = new System.Drawing.Size(434, 296);
            this.datosUsuario.TabIndex = 14;
            this.datosUsuario.TabStop = false;
            this.datosUsuario.Text = "Ingrese nueva contraseña";
            // 
            // txtContarsena
            // 
            this.txtContarsena.Location = new System.Drawing.Point(173, 44);
            this.txtContarsena.Name = "txtContarsena";
            this.txtContarsena.Size = new System.Drawing.Size(210, 20);
            this.txtContarsena.TabIndex = 6;
            // 
            // txtNuevaContra
            // 
            this.txtNuevaContra.Location = new System.Drawing.Point(173, 104);
            this.txtNuevaContra.Name = "txtNuevaContra";
            this.txtNuevaContra.Size = new System.Drawing.Size(210, 20);
            this.txtNuevaContra.TabIndex = 6;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(106, 51);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(61, 13);
            this.label3.TabIndex = 4;
            this.label3.Text = "Contraseña";
            // 
            // btnVolver
            // 
            this.btnVolver.Location = new System.Drawing.Point(232, 247);
            this.btnVolver.Name = "btnVolver";
            this.btnVolver.Size = new System.Drawing.Size(75, 23);
            this.btnVolver.TabIndex = 7;
            this.btnVolver.Text = "Volver";
            this.btnVolver.UseVisualStyleBackColor = true;
            this.btnVolver.Click += new System.EventHandler(this.btnVolver_Click);
            // 
            // btnGuardar
            // 
            this.btnGuardar.Location = new System.Drawing.Point(232, 208);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(75, 23);
            this.btnGuardar.TabIndex = 7;
            this.btnGuardar.Text = "Guardar";
            this.btnGuardar.UseVisualStyleBackColor = true;
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(71, 111);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(95, 13);
            this.label1.TabIndex = 4;
            this.label1.Text = "Nueva contraseña";
            // 
            // txtRepetirNuevaContra
            // 
            this.txtRepetirNuevaContra.Location = new System.Drawing.Point(173, 156);
            this.txtRepetirNuevaContra.Name = "txtRepetirNuevaContra";
            this.txtRepetirNuevaContra.Size = new System.Drawing.Size(210, 20);
            this.txtRepetirNuevaContra.TabIndex = 5;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(27, 163);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(140, 13);
            this.label2.TabIndex = 3;
            this.label2.Text = "Confirmar nueva contraseña";
            // 
            // formCambiarContra
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(485, 407);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.datosUsuario);
            this.Name = "formCambiarContra";
            this.Text = "formCambiarContra";
            this.datosUsuario.ResumeLayout(false);
            this.datosUsuario.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.GroupBox datosUsuario;
        private System.Windows.Forms.TextBox txtContarsena;
        private System.Windows.Forms.TextBox txtNuevaContra;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btnVolver;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtRepetirNuevaContra;
        private System.Windows.Forms.Label label2;
    }
}
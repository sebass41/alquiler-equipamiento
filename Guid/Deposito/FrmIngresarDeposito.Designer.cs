namespace Guid.Deposito
{
    partial class FrmIngresarDeposito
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
            BtnCancelar = new Button();
            BtnGuardar = new Button();
            textBox3 = new TextBox();
            textBox4 = new TextBox();
            txtDescripcion = new Label();
            txtDireccion = new Label();
            SuspendLayout();
            // 
            // BtnCancelar
            // 
            BtnCancelar.Location = new Point(126, 124);
            BtnCancelar.Name = "BtnCancelar";
            BtnCancelar.Size = new Size(91, 28);
            BtnCancelar.TabIndex = 30;
            BtnCancelar.Text = "Cancelar";
            BtnCancelar.UseVisualStyleBackColor = true;
            BtnCancelar.Click += BtnCancelar_Click;
            // 
            // BtnGuardar
            // 
            BtnGuardar.Location = new Point(232, 124);
            BtnGuardar.Name = "BtnGuardar";
            BtnGuardar.Size = new Size(91, 28);
            BtnGuardar.TabIndex = 29;
            BtnGuardar.Text = "Guardar";
            BtnGuardar.UseVisualStyleBackColor = true;
            BtnGuardar.Click += BtnGuardar_Click;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(126, 83);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(197, 23);
            textBox3.TabIndex = 24;
            // 
            // textBox4
            // 
            textBox4.Location = new Point(126, 35);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(197, 23);
            textBox4.TabIndex = 23;
            // 
            // txtDescripcion
            // 
            txtDescripcion.AutoSize = true;
            txtDescripcion.Location = new Point(36, 91);
            txtDescripcion.Name = "txtDescripcion";
            txtDescripcion.Size = new Size(69, 15);
            txtDescripcion.TabIndex = 19;
            txtDescripcion.Text = "Descripcion";
            // 
            // txtDireccion
            // 
            txtDireccion.AutoSize = true;
            txtDireccion.Location = new Point(36, 43);
            txtDireccion.Name = "txtDireccion";
            txtDireccion.Size = new Size(57, 15);
            txtDireccion.TabIndex = 18;
            txtDireccion.Text = "Direccion";
            // 
            // FrmIngresarDeposito
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(383, 224);
            Controls.Add(BtnCancelar);
            Controls.Add(BtnGuardar);
            Controls.Add(textBox3);
            Controls.Add(textBox4);
            Controls.Add(txtDescripcion);
            Controls.Add(txtDireccion);
            Name = "FrmIngresarDeposito";
            Text = "Ingresar Deposito";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button BtnCancelar;
        private Button BtnGuardar;
        private TextBox textBox3;
        private TextBox textBox4;
        private Label txtDescripcion;
        private Label txtDireccion;
    }
}
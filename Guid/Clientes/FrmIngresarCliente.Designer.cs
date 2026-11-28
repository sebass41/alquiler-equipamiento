namespace Guid.Clientes
{
    partial class FrmIngresarCliente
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
            label2 = new Label();
            txtNombre = new Label();
            txtApellido = new Label();
            Telefono = new Label();
            txtEmail = new Label();
            txtTarjeta = new Label();
            textBox3 = new TextBox();
            textBox4 = new TextBox();
            textBox5 = new TextBox();
            textBox6 = new TextBox();
            textBox7 = new TextBox();
            comboBox1 = new ComboBox();
            BtnGuardar = new Button();
            BtnCancelar = new Button();
            SuspendLayout();
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(73, 36);
            label2.Name = "label2";
            label2.Size = new Size(71, 15);
            label2.TabIndex = 1;
            label2.Text = "Tipo Cliente";
            label2.Click += BtnGuardar_Click;
            // 
            // txtNombre
            // 
            txtNombre.AutoSize = true;
            txtNombre.Location = new Point(82, 77);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(51, 15);
            txtNombre.TabIndex = 2;
            txtNombre.Text = "Nombre";
            // 
            // txtApellido
            // 
            txtApellido.AutoSize = true;
            txtApellido.Location = new Point(82, 125);
            txtApellido.Name = "txtApellido";
            txtApellido.Size = new Size(51, 15);
            txtApellido.TabIndex = 3;
            txtApellido.Text = "Apellido";
            // 
            // Telefono
            // 
            Telefono.AutoSize = true;
            Telefono.Location = new Point(82, 168);
            Telefono.Name = "Telefono";
            Telefono.Size = new Size(53, 15);
            Telefono.TabIndex = 5;
            Telefono.Text = "Telefono";
            // 
            // txtEmail
            // 
            txtEmail.AutoSize = true;
            txtEmail.Location = new Point(82, 213);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(36, 15);
            txtEmail.TabIndex = 6;
            txtEmail.Text = "Email";
            // 
            // txtTarjeta
            // 
            txtTarjeta.AutoSize = true;
            txtTarjeta.Location = new Point(82, 264);
            txtTarjeta.Name = "txtTarjeta";
            txtTarjeta.Size = new Size(42, 15);
            txtTarjeta.TabIndex = 7;
            txtTarjeta.Text = "Tarjeta";
            // 
            // textBox3
            // 
            textBox3.Location = new Point(172, 117);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(197, 23);
            textBox3.TabIndex = 10;
            // 
            // textBox4
            // 
            textBox4.Location = new Point(172, 69);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(197, 23);
            textBox4.TabIndex = 9;
            // 
            // textBox5
            // 
            textBox5.Location = new Point(172, 205);
            textBox5.Name = "textBox5";
            textBox5.Size = new Size(197, 23);
            textBox5.TabIndex = 12;
            // 
            // textBox6
            // 
            textBox6.Location = new Point(172, 160);
            textBox6.Name = "textBox6";
            textBox6.Size = new Size(197, 23);
            textBox6.TabIndex = 11;
            // 
            // textBox7
            // 
            textBox7.Location = new Point(172, 256);
            textBox7.Name = "textBox7";
            textBox7.Size = new Size(197, 23);
            textBox7.TabIndex = 13;
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(172, 28);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(197, 23);
            comboBox1.TabIndex = 14;
            // 
            // BtnGuardar
            // 
            BtnGuardar.Location = new Point(278, 312);
            BtnGuardar.Name = "BtnGuardar";
            BtnGuardar.Size = new Size(91, 28);
            BtnGuardar.TabIndex = 15;
            BtnGuardar.Text = "Guardar";
            BtnGuardar.UseVisualStyleBackColor = true;
            // 
            // BtnCancelar
            // 
            BtnCancelar.Location = new Point(172, 312);
            BtnCancelar.Name = "BtnCancelar";
            BtnCancelar.Size = new Size(91, 28);
            BtnCancelar.TabIndex = 16;
            BtnCancelar.Text = "Cancelar";
            BtnCancelar.UseVisualStyleBackColor = true;
            // 
            // FrmIngresarCliente
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(447, 367);
            Controls.Add(BtnCancelar);
            Controls.Add(BtnGuardar);
            Controls.Add(comboBox1);
            Controls.Add(textBox7);
            Controls.Add(textBox5);
            Controls.Add(textBox6);
            Controls.Add(textBox3);
            Controls.Add(textBox4);
            Controls.Add(txtTarjeta);
            Controls.Add(txtEmail);
            Controls.Add(Telefono);
            Controls.Add(txtApellido);
            Controls.Add(txtNombre);
            Controls.Add(label2);
            Name = "FrmIngresarCliente";
            Text = "Ingresar Cliente";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label label2;
        private Label txtNombre;
        private Label txtApellido;
        private Label Telefono;
        private Label txtEmail;
        private Label txtTarjeta;
        private TextBox textBox3;
        private TextBox textBox4;
        private TextBox textBox5;
        private TextBox textBox6;
        private TextBox textBox7;
        private ComboBox comboBox1;
        private Button BtnGuardar;
        private Button BtnCancelar;
    }
}
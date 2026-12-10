namespace Guid.Clientes
{
    partial class FrmRegistrarSolicitud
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
            lblNombre = new Label();
            lblApellido = new Label();
            lblTelefono = new Label();
            lblEmail = new Label();
            lblTarjeta = new Label();
            txtApellido = new TextBox();
            txtNombre = new TextBox();
            txtEmail = new TextBox();
            txtTelefono = new TextBox();
            txtTarjeta = new TextBox();
            CboTipoCliente = new ComboBox();
            BtnGuardar = new Button();
            BtnCancelar = new Button();
            SuspendLayout();
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label2.Location = new Point(65, 37);
            label2.Name = "label2";
            label2.Size = new Size(126, 28);
            label2.TabIndex = 1;
            label2.Text = "Tipo Cliente";
            label2.Click += BtnGuardar_Click;
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.BackColor = Color.Transparent;
            lblNombre.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblNombre.Location = new Point(94, 88);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(89, 28);
            lblNombre.TabIndex = 2;
            lblNombre.Text = "Nombre";
            // 
            // lblApellido
            // 
            lblApellido.AutoSize = true;
            lblApellido.BackColor = Color.Transparent;
            lblApellido.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblApellido.Location = new Point(92, 155);
            lblApellido.Name = "lblApellido";
            lblApellido.Size = new Size(91, 28);
            lblApellido.TabIndex = 3;
            lblApellido.Text = "Apellido";
            // 
            // lblTelefono
            // 
            lblTelefono.AutoSize = true;
            lblTelefono.BackColor = Color.Transparent;
            lblTelefono.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTelefono.Location = new Point(89, 213);
            lblTelefono.Name = "lblTelefono";
            lblTelefono.Size = new Size(94, 28);
            lblTelefono.TabIndex = 5;
            lblTelefono.Text = "Telefono";
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.BackColor = Color.Transparent;
            lblEmail.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblEmail.Location = new Point(94, 272);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(64, 28);
            lblEmail.TabIndex = 6;
            lblEmail.Text = "Email";
            // 
            // lblTarjeta
            // 
            lblTarjeta.AutoSize = true;
            lblTarjeta.BackColor = Color.Transparent;
            lblTarjeta.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTarjeta.Location = new Point(106, 341);
            lblTarjeta.Name = "lblTarjeta";
            lblTarjeta.Size = new Size(77, 28);
            lblTarjeta.TabIndex = 7;
            lblTarjeta.Text = "Tarjeta";
            // 
            // txtApellido
            // 
            txtApellido.Location = new Point(197, 156);
            txtApellido.Margin = new Padding(3, 4, 3, 4);
            txtApellido.Name = "txtApellido";
            txtApellido.Size = new Size(225, 27);
            txtApellido.TabIndex = 10;
            txtApellido.Text = "Alvez";
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(197, 92);
            txtNombre.Margin = new Padding(3, 4, 3, 4);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(225, 27);
            txtNombre.TabIndex = 9;
            txtNombre.Text = "Julian";
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(197, 273);
            txtEmail.Margin = new Padding(3, 4, 3, 4);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(225, 27);
            txtEmail.TabIndex = 12;
            txtEmail.Text = "ju@mail.con";
            // 
            // txtTelefono
            // 
            txtTelefono.Location = new Point(197, 213);
            txtTelefono.Margin = new Padding(3, 4, 3, 4);
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(225, 27);
            txtTelefono.TabIndex = 11;
            txtTelefono.Text = "098777458";
            // 
            // txtTarjeta
            // 
            txtTarjeta.Location = new Point(197, 341);
            txtTarjeta.Margin = new Padding(3, 4, 3, 4);
            txtTarjeta.Name = "txtTarjeta";
            txtTarjeta.Size = new Size(225, 27);
            txtTarjeta.TabIndex = 13;
            // 
            // CboTipoCliente
            // 
            CboTipoCliente.FormattingEnabled = true;
            CboTipoCliente.Location = new Point(197, 37);
            CboTipoCliente.Margin = new Padding(3, 4, 3, 4);
            CboTipoCliente.Name = "CboTipoCliente";
            CboTipoCliente.Size = new Size(225, 28);
            CboTipoCliente.TabIndex = 14;
            CboTipoCliente.SelectedIndexChanged += CboTipoCliente_SelectedIndexChanged;
            // 
            // BtnGuardar
            // 
            BtnGuardar.Location = new Point(318, 416);
            BtnGuardar.Margin = new Padding(3, 4, 3, 4);
            BtnGuardar.Name = "BtnGuardar";
            BtnGuardar.Size = new Size(104, 37);
            BtnGuardar.TabIndex = 15;
            BtnGuardar.Text = "Guardar";
            BtnGuardar.UseVisualStyleBackColor = true;
            BtnGuardar.Click += BtnGuardar_Click;
            // 
            // BtnCancelar
            // 
            BtnCancelar.Location = new Point(197, 416);
            BtnCancelar.Margin = new Padding(3, 4, 3, 4);
            BtnCancelar.Name = "BtnCancelar";
            BtnCancelar.Size = new Size(104, 37);
            BtnCancelar.TabIndex = 16;
            BtnCancelar.Text = "Cancelar";
            BtnCancelar.UseVisualStyleBackColor = true;
            BtnCancelar.Click += BtnCancelar_Click_1;
            // 
            // FrmIngresarCliente
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.fondo_registros;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(511, 489);
            Controls.Add(BtnCancelar);
            Controls.Add(BtnGuardar);
            Controls.Add(CboTipoCliente);
            Controls.Add(txtTarjeta);
            Controls.Add(txtEmail);
            Controls.Add(txtTelefono);
            Controls.Add(txtApellido);
            Controls.Add(txtNombre);
            Controls.Add(lblTarjeta);
            Controls.Add(lblEmail);
            Controls.Add(lblTelefono);
            Controls.Add(lblApellido);
            Controls.Add(lblNombre);
            Controls.Add(label2);
            Margin = new Padding(3, 4, 3, 4);
            Name = "FrmIngresarCliente";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Ingresar Cliente";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label label2;
        private Label lblNombre;
        private Label lblApellido;
        private Label lblTelefono;
        private Label lblEmail;
        private Label lblTarjeta;
        private TextBox txtApellido;
        private TextBox txtNombre;
        private TextBox txtEmail;
        private TextBox txtTelefono;
        private TextBox txtTarjeta;
        private ComboBox CboTipoCliente;
        private Button BtnGuardar;
        private Button BtnCancelar;
    }
}
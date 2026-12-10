namespace Guid.Solicitudes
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
            lblCliente = new Label();
            lblEvento = new Label();
            lblObservaciones = new Label();
            txtObservaciones = new TextBox();
            CboCliente = new ComboBox();
            BtnSiguiente = new Button();
            BtnCancelar = new Button();
            lblIdEvento = new Label();
            SuspendLayout();
            // 
            // lblCliente
            // 
            lblCliente.AutoSize = true;
            lblCliente.BackColor = Color.Transparent;
            lblCliente.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblCliente.Location = new Point(118, 82);
            lblCliente.Name = "lblCliente";
            lblCliente.Size = new Size(78, 28);
            lblCliente.TabIndex = 1;
            lblCliente.Text = "Cliente";
            lblCliente.Click += BtnSiguiente_Click;
            // 
            // lblEvento
            // 
            lblEvento.AutoSize = true;
            lblEvento.BackColor = Color.Transparent;
            lblEvento.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblEvento.Location = new Point(46, 19);
            lblEvento.Name = "lblEvento";
            lblEvento.Size = new Size(82, 28);
            lblEvento.TabIndex = 2;
            lblEvento.Text = "Evento:";
            // 
            // lblObservaciones
            // 
            lblObservaciones.AutoSize = true;
            lblObservaciones.BackColor = Color.Transparent;
            lblObservaciones.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblObservaciones.Location = new Point(46, 138);
            lblObservaciones.Name = "lblObservaciones";
            lblObservaciones.Size = new Size(150, 28);
            lblObservaciones.TabIndex = 7;
            lblObservaciones.Text = "Observaciones";
            // 
            // txtObservaciones
            // 
            txtObservaciones.Location = new Point(246, 138);
            txtObservaciones.Margin = new Padding(3, 4, 3, 4);
            txtObservaciones.Multiline = true;
            txtObservaciones.Name = "txtObservaciones";
            txtObservaciones.Size = new Size(225, 74);
            txtObservaciones.TabIndex = 13;
            // 
            // CboCliente
            // 
            CboCliente.FormattingEnabled = true;
            CboCliente.Location = new Point(246, 82);
            CboCliente.Margin = new Padding(3, 4, 3, 4);
            CboCliente.Name = "CboCliente";
            CboCliente.Size = new Size(225, 28);
            CboCliente.TabIndex = 14;
            // 
            // BtnSiguiente
            // 
            BtnSiguiente.Location = new Point(309, 296);
            BtnSiguiente.Margin = new Padding(3, 4, 3, 4);
            BtnSiguiente.Name = "BtnSiguiente";
            BtnSiguiente.Size = new Size(104, 37);
            BtnSiguiente.TabIndex = 15;
            BtnSiguiente.Text = "Guardar";
            BtnSiguiente.UseVisualStyleBackColor = true;
            BtnSiguiente.Click += BtnSiguiente_Click;
            // 
            // BtnCancelar
            // 
            BtnCancelar.Location = new Point(188, 296);
            BtnCancelar.Margin = new Padding(3, 4, 3, 4);
            BtnCancelar.Name = "BtnCancelar";
            BtnCancelar.Size = new Size(104, 37);
            BtnCancelar.TabIndex = 16;
            BtnCancelar.Text = "Cancelar";
            BtnCancelar.UseVisualStyleBackColor = true;
            BtnCancelar.Click += BtnCancelar_Click;
            // 
            // lblIdEvento
            // 
            lblIdEvento.AutoSize = true;
            lblIdEvento.BackColor = Color.Transparent;
            lblIdEvento.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblIdEvento.Location = new Point(134, 19);
            lblIdEvento.Name = "lblIdEvento";
            lblIdEvento.Size = new Size(24, 28);
            lblIdEvento.TabIndex = 17;
            lblIdEvento.Text = "0";
            // 
            // FrmRegistrarSolicitud
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.fondo_registros;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(511, 364);
            Controls.Add(lblIdEvento);
            Controls.Add(BtnCancelar);
            Controls.Add(BtnSiguiente);
            Controls.Add(CboCliente);
            Controls.Add(txtObservaciones);
            Controls.Add(lblObservaciones);
            Controls.Add(lblEvento);
            Controls.Add(lblCliente);
            Margin = new Padding(3, 4, 3, 4);
            Name = "FrmRegistrarSolicitud";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Nueva Solicitud";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label lblCliente;
        private Label lblEvento;
        private Label lblObservaciones;
        private TextBox txtApellido;
        private TextBox txtEmail;
        private TextBox txtTelefono;
        private TextBox txtObservaciones;
        private ComboBox CboCliente;
        private Button BtnSiguiente;
        private Button BtnCancelar;
        private Label lblIdEvento;
    }
}
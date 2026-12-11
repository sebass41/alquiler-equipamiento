namespace Guid.Evento
{
    partial class FrmRegistrarEvento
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
            components = new System.ComponentModel.Container();
            lblTipoEvento = new Label();
            lblCiudad = new Label();
            lblCalle = new Label();
            lblNumero = new Label();
            lblFecha = new Label();
            lblHoraInicio = new Label();
            txtCalle = new TextBox();
            txtNumero = new TextBox();
            CboTipoEvento = new ComboBox();
            BtnSiguiente = new Button();
            BtnCancelar = new Button();
            txtCiudad = new TextBox();
            DtpFecha = new DateTimePicker();
            lblHoraFin = new Label();
            DtpHoraInicio = new DateTimePicker();
            DtpHoraFin = new DateTimePicker();
            errorProvider1 = new ErrorProvider(components);
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            // 
            // lblTipoEvento
            // 
            lblTipoEvento.AutoSize = true;
            lblTipoEvento.BackColor = Color.Transparent;
            lblTipoEvento.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTipoEvento.Location = new Point(29, 33);
            lblTipoEvento.Name = "lblTipoEvento";
            lblTipoEvento.Size = new Size(154, 28);
            lblTipoEvento.TabIndex = 1;
            lblTipoEvento.Text = "Tipo de Evento";
            lblTipoEvento.Click += BtnSiguiente_Click;
            // 
            // lblCiudad
            // 
            lblCiudad.AutoSize = true;
            lblCiudad.BackColor = Color.Transparent;
            lblCiudad.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblCiudad.Location = new Point(94, 98);
            lblCiudad.Name = "lblCiudad";
            lblCiudad.Size = new Size(77, 28);
            lblCiudad.TabIndex = 2;
            lblCiudad.Text = "Ciudad";
            // 
            // lblCalle
            // 
            lblCalle.AutoSize = true;
            lblCalle.BackColor = Color.Transparent;
            lblCalle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblCalle.Location = new Point(48, 156);
            lblCalle.Name = "lblCalle";
            lblCalle.Size = new Size(58, 28);
            lblCalle.TabIndex = 3;
            lblCalle.Text = "Calle";
            // 
            // lblNumero
            // 
            lblNumero.AutoSize = true;
            lblNumero.BackColor = Color.Transparent;
            lblNumero.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblNumero.Location = new Point(261, 159);
            lblNumero.Name = "lblNumero";
            lblNumero.Size = new Size(89, 28);
            lblNumero.TabIndex = 5;
            lblNumero.Text = "Numero";
            // 
            // lblFecha
            // 
            lblFecha.AutoSize = true;
            lblFecha.BackColor = Color.Transparent;
            lblFecha.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblFecha.Location = new Point(81, 251);
            lblFecha.Name = "lblFecha";
            lblFecha.Size = new Size(66, 28);
            lblFecha.TabIndex = 6;
            lblFecha.Text = "Fecha";
            // 
            // lblHoraInicio
            // 
            lblHoraInicio.AutoSize = true;
            lblHoraInicio.BackColor = Color.Transparent;
            lblHoraInicio.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblHoraInicio.Location = new Point(26, 325);
            lblHoraInicio.Name = "lblHoraInicio";
            lblHoraInicio.Size = new Size(145, 28);
            lblHoraInicio.TabIndex = 7;
            lblHoraInicio.Text = "Hora de Inicio";
            // 
            // txtCalle
            // 
            txtCalle.Location = new Point(112, 160);
            txtCalle.Margin = new Padding(3, 4, 3, 4);
            txtCalle.Name = "txtCalle";
            txtCalle.Size = new Size(143, 27);
            txtCalle.TabIndex = 10;
            // 
            // txtNumero
            // 
            txtNumero.Location = new Point(356, 163);
            txtNumero.Margin = new Padding(3, 4, 3, 4);
            txtNumero.Name = "txtNumero";
            txtNumero.Size = new Size(140, 27);
            txtNumero.TabIndex = 11;
            // 
            // CboTipoEvento
            // 
            CboTipoEvento.FormattingEnabled = true;
            CboTipoEvento.Location = new Point(197, 37);
            CboTipoEvento.Margin = new Padding(3, 4, 3, 4);
            CboTipoEvento.Name = "CboTipoEvento";
            CboTipoEvento.Size = new Size(225, 28);
            CboTipoEvento.TabIndex = 14;
            CboTipoEvento.SelectedIndexChanged += CboTipoCliente_SelectedIndexChanged;
            // 
            // BtnSiguiente
            // 
            BtnSiguiente.Location = new Point(318, 416);
            BtnSiguiente.Margin = new Padding(3, 4, 3, 4);
            BtnSiguiente.Name = "BtnSiguiente";
            BtnSiguiente.Size = new Size(104, 37);
            BtnSiguiente.TabIndex = 15;
            BtnSiguiente.Text = "Siguiente";
            BtnSiguiente.UseVisualStyleBackColor = true;
            BtnSiguiente.Click += BtnSiguiente_Click;
            // 
            // BtnCancelar
            // 
            BtnCancelar.Location = new Point(169, 416);
            BtnCancelar.Margin = new Padding(3, 4, 3, 4);
            BtnCancelar.Name = "BtnCancelar";
            BtnCancelar.Size = new Size(104, 37);
            BtnCancelar.TabIndex = 16;
            BtnCancelar.Text = "Cancelar";
            BtnCancelar.UseVisualStyleBackColor = true;
            BtnCancelar.Click += BtnCancelar_Click;
            // 
            // txtCiudad
            // 
            txtCiudad.Location = new Point(197, 98);
            txtCiudad.Name = "txtCiudad";
            txtCiudad.Size = new Size(225, 27);
            txtCiudad.TabIndex = 17;
            // 
            // DtpFecha
            // 
            DtpFecha.Format = DateTimePickerFormat.Short;
            DtpFecha.Location = new Point(169, 253);
            DtpFecha.Name = "DtpFecha";
            DtpFecha.Size = new Size(250, 27);
            DtpFecha.TabIndex = 18;
            // 
            // lblHoraFin
            // 
            lblHoraFin.AutoSize = true;
            lblHoraFin.Location = new Point(266, 333);
            lblHoraFin.Name = "lblHoraFin";
            lblHoraFin.Size = new Size(86, 20);
            lblHoraFin.TabIndex = 20;
            lblHoraFin.Text = "Hora de Fin";
            // 
            // DtpHoraInicio
            // 
            DtpHoraInicio.Format = DateTimePickerFormat.Time;
            DtpHoraInicio.Location = new Point(177, 328);
            DtpHoraInicio.Name = "DtpHoraInicio";
            DtpHoraInicio.ShowUpDown = true;
            DtpHoraInicio.Size = new Size(73, 27);
            DtpHoraInicio.TabIndex = 21;
            // 
            // DtpHoraFin
            // 
            DtpHoraFin.Format = DateTimePickerFormat.Time;
            DtpHoraFin.Location = new Point(367, 333);
            DtpHoraFin.Name = "DtpHoraFin";
            DtpHoraFin.ShowUpDown = true;
            DtpHoraFin.Size = new Size(89, 27);
            DtpHoraFin.TabIndex = 22;
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // FrmRegistrarEvento
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.fondo_registros;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(511, 489);
            Controls.Add(DtpHoraFin);
            Controls.Add(DtpHoraInicio);
            Controls.Add(lblHoraFin);
            Controls.Add(DtpFecha);
            Controls.Add(txtCiudad);
            Controls.Add(BtnCancelar);
            Controls.Add(BtnSiguiente);
            Controls.Add(CboTipoEvento);
            Controls.Add(txtNumero);
            Controls.Add(txtCalle);
            Controls.Add(lblHoraInicio);
            Controls.Add(lblFecha);
            Controls.Add(lblNumero);
            Controls.Add(lblCalle);
            Controls.Add(lblCiudad);
            Controls.Add(lblTipoEvento);
            Margin = new Padding(3, 4, 3, 4);
            Name = "FrmRegistrarEvento";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Agregar Evento";
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label lblTipoEvento;
        private Label lblCiudad;
        private Label lblCalle;
        private Label lblNumero;
        private Label lblFecha;
        private Label lblHoraInicio;
        private TextBox txtCalle;
        private TextBox txtNumero;
        private ComboBox CboTipoEvento;
        private Button BtnSiguiente;
        private Button BtnCancelar;
        private TextBox txtCiudad;
        private DateTimePicker DtpFecha;
        private Label lblHoraFin;
        private DateTimePicker DtpHoraInicio;
        private DateTimePicker DtpHoraFin;
        private ErrorProvider errorProvider1;
    }
}
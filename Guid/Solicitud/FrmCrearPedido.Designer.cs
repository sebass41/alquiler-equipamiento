namespace Guid.Solicitud
{
    partial class FrmCrearPedido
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
            lblIdSolicitud = new Label();
            lblCliente = new Label();
            lblEvento = new Label();
            lblVIdSolicitud = new Label();
            lblVCliente = new Label();
            lblVEvento = new Label();
            DgvEquipSolicitados = new DataGridView();
            colTipoEquipamientoSol = new DataGridViewTextBoxColumn();
            colCantidadSolicitada = new DataGridViewTextBoxColumn();
            lblFecha = new Label();
            lblVFecha = new Label();
            lblEquipamientosSolicitados = new Label();
            lblSelectEquipamiento = new Label();
            DgvEquipamientosI = new DataGridView();
            colSeleccionado = new DataGridViewCheckBoxColumn();
            colIdEquipamientoI = new DataGridViewTextBoxColumn();
            colTipoEquipamiento = new DataGridViewTextBoxColumn();
            lblMetodoEntrega = new Label();
            CboMetodoEntrega = new ComboBox();
            lblFechaInicio = new Label();
            DtpFechaInicio = new DateTimePicker();
            DtpFechaFin = new DateTimePicker();
            lblFechaFin = new Label();
            DgvEquipamientosC = new DataGridView();
            colIdEquipamientoC = new DataGridViewTextBoxColumn();
            TipoEquipamientoC = new DataGridViewTextBoxColumn();
            colStock = new DataGridViewTextBoxColumn();
            colAsignar = new DataGridViewTextBoxColumn();
            lblEquipamientoC = new Label();
            lblEquipamientosI = new Label();
            BtnConfirmar = new Button();
            ((System.ComponentModel.ISupportInitialize)DgvEquipSolicitados).BeginInit();
            ((System.ComponentModel.ISupportInitialize)DgvEquipamientosI).BeginInit();
            ((System.ComponentModel.ISupportInitialize)DgvEquipamientosC).BeginInit();
            SuspendLayout();
            // 
            // lblIdSolicitud
            // 
            lblIdSolicitud.AutoSize = true;
            lblIdSolicitud.BackColor = Color.Transparent;
            lblIdSolicitud.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblIdSolicitud.ForeColor = SystemColors.ButtonHighlight;
            lblIdSolicitud.Location = new Point(50, 29);
            lblIdSolicitud.Name = "lblIdSolicitud";
            lblIdSolicitud.Size = new Size(124, 28);
            lblIdSolicitud.TabIndex = 0;
            lblIdSolicitud.Text = "Id Solicitud:";
            // 
            // lblCliente
            // 
            lblCliente.AutoSize = true;
            lblCliente.BackColor = Color.Transparent;
            lblCliente.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblCliente.ForeColor = SystemColors.ButtonHighlight;
            lblCliente.Location = new Point(291, 29);
            lblCliente.Name = "lblCliente";
            lblCliente.Size = new Size(83, 28);
            lblCliente.TabIndex = 1;
            lblCliente.Text = "Cliente;";
            // 
            // lblEvento
            // 
            lblEvento.AutoSize = true;
            lblEvento.BackColor = Color.Transparent;
            lblEvento.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblEvento.ForeColor = SystemColors.ButtonHighlight;
            lblEvento.Location = new Point(580, 29);
            lblEvento.Name = "lblEvento";
            lblEvento.Size = new Size(82, 28);
            lblEvento.TabIndex = 2;
            lblEvento.Text = "Evento:";
            // 
            // lblVIdSolicitud
            // 
            lblVIdSolicitud.AutoSize = true;
            lblVIdSolicitud.BackColor = Color.White;
            lblVIdSolicitud.Font = new Font("Stencil", 12F, FontStyle.Bold);
            lblVIdSolicitud.ForeColor = SystemColors.ActiveCaptionText;
            lblVIdSolicitud.Location = new Point(190, 34);
            lblVIdSolicitud.Name = "lblVIdSolicitud";
            lblVIdSolicitud.Size = new Size(22, 24);
            lblVIdSolicitud.TabIndex = 3;
            lblVIdSolicitud.Text = "0";
            // 
            // lblVCliente
            // 
            lblVCliente.AutoSize = true;
            lblVCliente.BackColor = Color.White;
            lblVCliente.Font = new Font("Stencil", 12F, FontStyle.Bold);
            lblVCliente.ForeColor = SystemColors.ActiveCaptionText;
            lblVCliente.Location = new Point(380, 33);
            lblVCliente.Name = "lblVCliente";
            lblVCliente.Size = new Size(97, 24);
            lblVCliente.TabIndex = 4;
            lblVCliente.Text = "Nombre";
            // 
            // lblVEvento
            // 
            lblVEvento.AutoSize = true;
            lblVEvento.BackColor = Color.White;
            lblVEvento.Font = new Font("Stencil", 12F, FontStyle.Bold);
            lblVEvento.ForeColor = SystemColors.ActiveCaptionText;
            lblVEvento.Location = new Point(668, 34);
            lblVEvento.Name = "lblVEvento";
            lblVEvento.Size = new Size(104, 24);
            lblVEvento.TabIndex = 5;
            lblVEvento.Text = "NEvento";
            // 
            // DgvEquipSolicitados
            // 
            DgvEquipSolicitados.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            DgvEquipSolicitados.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            DgvEquipSolicitados.Columns.AddRange(new DataGridViewColumn[] { colTipoEquipamientoSol, colCantidadSolicitada });
            DgvEquipSolicitados.Location = new Point(31, 293);
            DgvEquipSolicitados.Name = "DgvEquipSolicitados";
            DgvEquipSolicitados.RowHeadersWidth = 51;
            DgvEquipSolicitados.Size = new Size(289, 307);
            DgvEquipSolicitados.TabIndex = 6;
            // 
            // colTipoEquipamientoSol
            // 
            colTipoEquipamientoSol.HeaderText = "Tipo Equipamiento";
            colTipoEquipamientoSol.MinimumWidth = 6;
            colTipoEquipamientoSol.Name = "colTipoEquipamientoSol";
            // 
            // colCantidadSolicitada
            // 
            colCantidadSolicitada.HeaderText = "Cant. Solicitado";
            colCantidadSolicitada.MinimumWidth = 6;
            colCantidadSolicitada.Name = "colCantidadSolicitada";
            // 
            // lblFecha
            // 
            lblFecha.AutoSize = true;
            lblFecha.BackColor = Color.Transparent;
            lblFecha.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblFecha.ForeColor = SystemColors.ButtonHighlight;
            lblFecha.Location = new Point(792, 28);
            lblFecha.Name = "lblFecha";
            lblFecha.Size = new Size(71, 28);
            lblFecha.TabIndex = 7;
            lblFecha.Text = "Fecha;";
            // 
            // lblVFecha
            // 
            lblVFecha.AutoSize = true;
            lblVFecha.BackColor = Color.White;
            lblVFecha.Font = new Font("Stencil", 12F, FontStyle.Bold);
            lblVFecha.ForeColor = SystemColors.ActiveCaptionText;
            lblVFecha.Location = new Point(869, 33);
            lblVFecha.Name = "lblVFecha";
            lblVFecha.Size = new Size(94, 24);
            lblVFecha.TabIndex = 8;
            lblVFecha.Text = "12-12-12";
            // 
            // lblEquipamientosSolicitados
            // 
            lblEquipamientosSolicitados.AutoSize = true;
            lblEquipamientosSolicitados.BackColor = Color.Gray;
            lblEquipamientosSolicitados.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblEquipamientosSolicitados.ForeColor = SystemColors.ControlLightLight;
            lblEquipamientosSolicitados.Location = new Point(22, 245);
            lblEquipamientosSolicitados.Name = "lblEquipamientosSolicitados";
            lblEquipamientosSolicitados.Size = new Size(315, 32);
            lblEquipamientosSolicitados.TabIndex = 9;
            lblEquipamientosSolicitados.Text = "Equipamientos Solicitados";
            // 
            // lblSelectEquipamiento
            // 
            lblSelectEquipamiento.AutoSize = true;
            lblSelectEquipamiento.BackColor = Color.Gray;
            lblSelectEquipamiento.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblSelectEquipamiento.ForeColor = SystemColors.ControlLightLight;
            lblSelectEquipamiento.Location = new Point(624, 187);
            lblSelectEquipamiento.Name = "lblSelectEquipamiento";
            lblSelectEquipamiento.Size = new Size(339, 32);
            lblSelectEquipamiento.TabIndex = 10;
            lblSelectEquipamiento.Text = "Seleccionar Equipamiento(s)";
            // 
            // DgvEquipamientosI
            // 
            DgvEquipamientosI.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            DgvEquipamientosI.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            DgvEquipamientosI.Columns.AddRange(new DataGridViewColumn[] { colSeleccionado, colIdEquipamientoI, colTipoEquipamiento });
            DgvEquipamientosI.Location = new Point(838, 293);
            DgvEquipamientosI.Name = "DgvEquipamientosI";
            DgvEquipamientosI.RowHeadersWidth = 51;
            DgvEquipamientosI.Size = new Size(338, 320);
            DgvEquipamientosI.TabIndex = 11;
            // 
            // colSeleccionado
            // 
            colSeleccionado.HeaderText = "Sel.";
            colSeleccionado.MinimumWidth = 6;
            colSeleccionado.Name = "colSeleccionado";
            // 
            // colIdEquipamientoI
            // 
            colIdEquipamientoI.HeaderText = "Id Equipamiento";
            colIdEquipamientoI.MinimumWidth = 6;
            colIdEquipamientoI.Name = "colIdEquipamientoI";
            colIdEquipamientoI.Resizable = DataGridViewTriState.True;
            colIdEquipamientoI.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colTipoEquipamiento
            // 
            colTipoEquipamiento.HeaderText = "Tipo Equipamiento";
            colTipoEquipamiento.MinimumWidth = 6;
            colTipoEquipamiento.Name = "colTipoEquipamiento";
            colTipoEquipamiento.Resizable = DataGridViewTriState.True;
            colTipoEquipamiento.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // lblMetodoEntrega
            // 
            lblMetodoEntrega.AutoSize = true;
            lblMetodoEntrega.BackColor = Color.DarkGray;
            lblMetodoEntrega.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblMetodoEntrega.ForeColor = SystemColors.ButtonHighlight;
            lblMetodoEntrega.Location = new Point(31, 109);
            lblMetodoEntrega.Name = "lblMetodoEntrega";
            lblMetodoEntrega.Size = new Size(189, 25);
            lblMetodoEntrega.TabIndex = 12;
            lblMetodoEntrega.Text = "Método de Entrega:";
            // 
            // CboMetodoEntrega
            // 
            CboMetodoEntrega.FormattingEnabled = true;
            CboMetodoEntrega.Location = new Point(226, 109);
            CboMetodoEntrega.Name = "CboMetodoEntrega";
            CboMetodoEntrega.Size = new Size(151, 28);
            CboMetodoEntrega.TabIndex = 13;
            // 
            // lblFechaInicio
            // 
            lblFechaInicio.AutoSize = true;
            lblFechaInicio.BackColor = Color.DarkGray;
            lblFechaInicio.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblFechaInicio.ForeColor = SystemColors.ButtonHighlight;
            lblFechaInicio.Location = new Point(397, 112);
            lblFechaInicio.Name = "lblFechaInicio";
            lblFechaInicio.Size = new Size(66, 25);
            lblFechaInicio.TabIndex = 14;
            lblFechaInicio.Text = "Inicio:";
            // 
            // DtpFechaInicio
            // 
            DtpFechaInicio.Format = DateTimePickerFormat.Custom;
            DtpFechaInicio.Location = new Point(469, 112);
            DtpFechaInicio.Name = "DtpFechaInicio";
            DtpFechaInicio.Size = new Size(111, 27);
            DtpFechaInicio.TabIndex = 15;
            // 
            // DtpFechaFin
            // 
            DtpFechaFin.Format = DateTimePickerFormat.Custom;
            DtpFechaFin.Location = new Point(656, 114);
            DtpFechaFin.Name = "DtpFechaFin";
            DtpFechaFin.Size = new Size(111, 27);
            DtpFechaFin.TabIndex = 17;
            // 
            // lblFechaFin
            // 
            lblFechaFin.AutoSize = true;
            lblFechaFin.BackColor = Color.DarkGray;
            lblFechaFin.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblFechaFin.ForeColor = SystemColors.ButtonHighlight;
            lblFechaFin.Location = new Point(606, 114);
            lblFechaFin.Name = "lblFechaFin";
            lblFechaFin.Size = new Size(44, 25);
            lblFechaFin.TabIndex = 16;
            lblFechaFin.Text = "Fin:";
            // 
            // DgvEquipamientosC
            // 
            DgvEquipamientosC.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            DgvEquipamientosC.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            DgvEquipamientosC.Columns.AddRange(new DataGridViewColumn[] { colIdEquipamientoC, TipoEquipamientoC, colStock, colAsignar });
            DgvEquipamientosC.Location = new Point(439, 293);
            DgvEquipamientosC.Name = "DgvEquipamientosC";
            DgvEquipamientosC.RowHeadersWidth = 51;
            DgvEquipamientosC.Size = new Size(377, 320);
            DgvEquipamientosC.TabIndex = 18;
            // 
            // colIdEquipamientoC
            // 
            colIdEquipamientoC.HeaderText = "Id Equipamiento";
            colIdEquipamientoC.MinimumWidth = 6;
            colIdEquipamientoC.Name = "colIdEquipamientoC";
            // 
            // TipoEquipamientoC
            // 
            TipoEquipamientoC.HeaderText = "Tipo Equipamiento";
            TipoEquipamientoC.MinimumWidth = 6;
            TipoEquipamientoC.Name = "TipoEquipamientoC";
            // 
            // colStock
            // 
            colStock.HeaderText = "Stock";
            colStock.MinimumWidth = 6;
            colStock.Name = "colStock";
            // 
            // colAsignar
            // 
            colAsignar.HeaderText = "Asignar";
            colAsignar.MinimumWidth = 6;
            colAsignar.Name = "colAsignar";
            // 
            // lblEquipamientoC
            // 
            lblEquipamientoC.AutoSize = true;
            lblEquipamientoC.BackColor = Color.Gray;
            lblEquipamientoC.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblEquipamientoC.ForeColor = SystemColors.ControlLightLight;
            lblEquipamientoC.Location = new Point(580, 245);
            lblEquipamientoC.Name = "lblEquipamientoC";
            lblEquipamientoC.Size = new Size(131, 32);
            lblEquipamientoC.TabIndex = 19;
            lblEquipamientoC.Text = "Colectivos";
            // 
            // lblEquipamientosI
            // 
            lblEquipamientosI.AutoSize = true;
            lblEquipamientosI.BackColor = Color.Gray;
            lblEquipamientosI.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblEquipamientosI.ForeColor = SystemColors.ControlLightLight;
            lblEquipamientosI.Location = new Point(893, 245);
            lblEquipamientosI.Name = "lblEquipamientosI";
            lblEquipamientosI.Size = new Size(153, 32);
            lblEquipamientosI.TabIndex = 20;
            lblEquipamientosI.Text = "Individuales";
            // 
            // BtnConfirmar
            // 
            BtnConfirmar.Location = new Point(893, 630);
            BtnConfirmar.Name = "BtnConfirmar";
            BtnConfirmar.Size = new Size(146, 42);
            BtnConfirmar.TabIndex = 21;
            BtnConfirmar.Text = "Confirmar Pedido";
            BtnConfirmar.UseVisualStyleBackColor = true;
            BtnConfirmar.Click += BtnConfirmar_Click;
            // 
            // FrmCrearPedido
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.fondo_main;
            ClientSize = new Size(1180, 684);
            Controls.Add(BtnConfirmar);
            Controls.Add(lblEquipamientosI);
            Controls.Add(lblEquipamientoC);
            Controls.Add(DgvEquipamientosC);
            Controls.Add(DtpFechaFin);
            Controls.Add(lblFechaFin);
            Controls.Add(DtpFechaInicio);
            Controls.Add(lblFechaInicio);
            Controls.Add(CboMetodoEntrega);
            Controls.Add(lblMetodoEntrega);
            Controls.Add(DgvEquipamientosI);
            Controls.Add(lblSelectEquipamiento);
            Controls.Add(lblEquipamientosSolicitados);
            Controls.Add(lblVFecha);
            Controls.Add(lblFecha);
            Controls.Add(DgvEquipSolicitados);
            Controls.Add(lblVEvento);
            Controls.Add(lblVCliente);
            Controls.Add(lblVIdSolicitud);
            Controls.Add(lblEvento);
            Controls.Add(lblCliente);
            Controls.Add(lblIdSolicitud);
            Name = "FrmCrearPedido";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Aceptar Pedido";
            ((System.ComponentModel.ISupportInitialize)DgvEquipSolicitados).EndInit();
            ((System.ComponentModel.ISupportInitialize)DgvEquipamientosI).EndInit();
            ((System.ComponentModel.ISupportInitialize)DgvEquipamientosC).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblIdSolicitud;
        private Label lblCliente;
        private Label lblEvento;
        private Label lblVIdSolicitud;
        private Label lblVCliente;
        private Label lblVEvento;
        private DataGridView DgvEquipSolicitados;
        private Label lblFecha;
        private Label lblVFecha;
        private Label lblEquipamientosSolicitados;
        private Label lblSelectEquipamiento;
        private DataGridView DgvEquipamientosI;
        private Label lblMetodoEntrega;
        private ComboBox CboMetodoEntrega;
        private Label lblFechaInicio;
        private DateTimePicker DtpFechaInicio;
        private DateTimePicker DtpFechaFin;
        private Label lblFechaFin;
        private DataGridView DgvEquipamientosC;
        private Label lblEquipamientoC;
        private Label lblEquipamientosI;
        private Button BtnConfirmar;
        private DataGridViewCheckBoxColumn colSeleccionado;
        private DataGridViewTextBoxColumn colIdEquipamientoI;
        private DataGridViewTextBoxColumn colTipoEquipamiento;
        private DataGridViewTextBoxColumn colIdEquipamientoC;
        private DataGridViewTextBoxColumn TipoEquipamientoC;
        private DataGridViewTextBoxColumn colStock;
        private DataGridViewTextBoxColumn colAsignar;
        private DataGridViewTextBoxColumn colTipoEquipamientoSol;
        private DataGridViewTextBoxColumn colCantidadSolicitada;
    }
}
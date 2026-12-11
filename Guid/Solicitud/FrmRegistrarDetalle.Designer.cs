namespace Guid.Solicitud
{
    partial class FrmRegistrarDetalle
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
            DgvDetalleSolicitud = new DataGridView();
            colTipoEquipamiento = new DataGridViewTextBoxColumn();
            colCantidad = new DataGridViewTextBoxColumn();
            lblEquipamiento = new Label();
            CboEquipamiento = new ComboBox();
            lblCantidad = new Label();
            NudCantidad = new NumericUpDown();
            BtnAgregar = new Button();
            btnFinalizar = new Button();
            BtnEliminar = new Button();
            ((System.ComponentModel.ISupportInitialize)DgvDetalleSolicitud).BeginInit();
            ((System.ComponentModel.ISupportInitialize)NudCantidad).BeginInit();
            SuspendLayout();
            // 
            // DgvDetalleSolicitud
            // 
            DgvDetalleSolicitud.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            DgvDetalleSolicitud.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            DgvDetalleSolicitud.Columns.AddRange(new DataGridViewColumn[] { colTipoEquipamiento, colCantidad });
            DgvDetalleSolicitud.Location = new Point(56, 236);
            DgvDetalleSolicitud.Name = "DgvDetalleSolicitud";
            DgvDetalleSolicitud.RowHeadersWidth = 51;
            DgvDetalleSolicitud.Size = new Size(427, 222);
            DgvDetalleSolicitud.TabIndex = 0;
            // 
            // colTipoEquipamiento
            // 
            colTipoEquipamiento.HeaderText = "TipoEquipamiento";
            colTipoEquipamiento.MinimumWidth = 6;
            colTipoEquipamiento.Name = "colTipoEquipamiento";
            // 
            // colCantidad
            // 
            colCantidad.HeaderText = "Cantidad";
            colCantidad.MinimumWidth = 6;
            colCantidad.Name = "colCantidad";
            // 
            // lblEquipamiento
            // 
            lblEquipamiento.AutoSize = true;
            lblEquipamiento.BackColor = Color.Transparent;
            lblEquipamiento.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblEquipamiento.Location = new Point(90, 41);
            lblEquipamiento.Name = "lblEquipamiento";
            lblEquipamiento.Size = new Size(148, 28);
            lblEquipamiento.TabIndex = 1;
            lblEquipamiento.Text = "Equipamiento:";
            // 
            // CboEquipamiento
            // 
            CboEquipamiento.FormattingEnabled = true;
            CboEquipamiento.Location = new Point(244, 45);
            CboEquipamiento.Name = "CboEquipamiento";
            CboEquipamiento.Size = new Size(165, 28);
            CboEquipamiento.TabIndex = 2;
            // 
            // lblCantidad
            // 
            lblCantidad.AutoSize = true;
            lblCantidad.BackColor = Color.Transparent;
            lblCantidad.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblCantidad.Location = new Point(137, 100);
            lblCantidad.Name = "lblCantidad";
            lblCantidad.Size = new Size(101, 28);
            lblCantidad.TabIndex = 3;
            lblCantidad.Text = "Cantidad:";
            // 
            // NudCantidad
            // 
            NudCantidad.Location = new Point(244, 105);
            NudCantidad.Maximum = new decimal(new int[] { 999999, 0, 0, 0 });
            NudCantidad.Name = "NudCantidad";
            NudCantidad.Size = new Size(165, 27);
            NudCantidad.TabIndex = 4;
            // 
            // BtnAgregar
            // 
            BtnAgregar.BackColor = Color.Transparent;
            BtnAgregar.BackgroundImage = Properties.Resources.agregar_icon;
            BtnAgregar.BackgroundImageLayout = ImageLayout.Stretch;
            BtnAgregar.Location = new Point(309, 171);
            BtnAgregar.Name = "BtnAgregar";
            BtnAgregar.Size = new Size(61, 47);
            BtnAgregar.TabIndex = 5;
            BtnAgregar.UseVisualStyleBackColor = false;
            BtnAgregar.Click += BtnAgregar_Click;
            // 
            // btnFinalizar
            // 
            btnFinalizar.Location = new Point(193, 481);
            btnFinalizar.Name = "btnFinalizar";
            btnFinalizar.Size = new Size(123, 42);
            btnFinalizar.TabIndex = 6;
            btnFinalizar.Text = "Finalizar";
            btnFinalizar.UseVisualStyleBackColor = true;
            btnFinalizar.Click += btnFinalizar_Click;
            // 
            // BtnEliminar
            // 
            BtnEliminar.BackColor = Color.Transparent;
            BtnEliminar.BackgroundImage = Properties.Resources.eliminar_icon;
            BtnEliminar.BackgroundImageLayout = ImageLayout.Stretch;
            BtnEliminar.Location = new Point(162, 171);
            BtnEliminar.Name = "BtnEliminar";
            BtnEliminar.Size = new Size(61, 44);
            BtnEliminar.TabIndex = 7;
            BtnEliminar.UseVisualStyleBackColor = false;
            BtnEliminar.Click += BtnEliminar_Click;
            // 
            // FrmRegistrarDetalle
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.fondo_registros;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(543, 535);
            Controls.Add(BtnEliminar);
            Controls.Add(btnFinalizar);
            Controls.Add(BtnAgregar);
            Controls.Add(NudCantidad);
            Controls.Add(lblCantidad);
            Controls.Add(CboEquipamiento);
            Controls.Add(lblEquipamiento);
            Controls.Add(DgvDetalleSolicitud);
            Name = "FrmRegistrarDetalle";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Detalle de la Solicitud";
            ((System.ComponentModel.ISupportInitialize)DgvDetalleSolicitud).EndInit();
            ((System.ComponentModel.ISupportInitialize)NudCantidad).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView DgvDetalleSolicitud;
        private Label lblEquipamiento;
        private ComboBox CboEquipamiento;
        private Label lblCantidad;
        private NumericUpDown NudCantidad;
        private Button BtnAgregar;
        private Button btnFinalizar;
        private DataGridViewTextBoxColumn colTipoEquipamiento;
        private DataGridViewTextBoxColumn colCantidad;
        private Button BtnEliminar;
    }
}
namespace Guid.Equipamientos
{
    partial class FrmIngresarEquipamientoI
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
            CboTipoEquipamiento = new ComboBox();
            txtProveedor = new Label();
            label2 = new Label();
            CboProveedor = new ComboBox();
            label1 = new Label();
            CboModelo = new ComboBox();
            SuspendLayout();
            // 
            // BtnCancelar
            // 
            BtnCancelar.Location = new Point(154, 221);
            BtnCancelar.Margin = new Padding(3, 4, 3, 4);
            BtnCancelar.Name = "BtnCancelar";
            BtnCancelar.Size = new Size(104, 37);
            BtnCancelar.TabIndex = 30;
            BtnCancelar.Text = "Cancelar";
            BtnCancelar.UseVisualStyleBackColor = true;
            BtnCancelar.Click += BtnCancelar_Click;
            // 
            // BtnGuardar
            // 
            BtnGuardar.Location = new Point(294, 221);
            BtnGuardar.Margin = new Padding(3, 4, 3, 4);
            BtnGuardar.Name = "BtnGuardar";
            BtnGuardar.Size = new Size(104, 37);
            BtnGuardar.TabIndex = 29;
            BtnGuardar.Text = "Guardar";
            BtnGuardar.UseVisualStyleBackColor = true;
            BtnGuardar.Click += BtnGuardar_Click;
            // 
            // CboTipoEquipamiento
            // 
            CboTipoEquipamiento.FormattingEnabled = true;
            CboTipoEquipamiento.Location = new Point(189, 49);
            CboTipoEquipamiento.Margin = new Padding(3, 4, 3, 4);
            CboTipoEquipamiento.Name = "CboTipoEquipamiento";
            CboTipoEquipamiento.Size = new Size(225, 28);
            CboTipoEquipamiento.TabIndex = 28;
            CboTipoEquipamiento.SelectedIndexChanged += CboTipoEquipamiento_SelectedIndexChanged;
            // 
            // txtProveedor
            // 
            txtProveedor.AutoSize = true;
            txtProveedor.Location = new Point(86, 115);
            txtProveedor.Name = "txtProveedor";
            txtProveedor.Size = new Size(77, 20);
            txtProveedor.TabIndex = 18;
            txtProveedor.Text = "Proveedor";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(48, 53);
            label2.Name = "label2";
            label2.Size = new Size(136, 20);
            label2.TabIndex = 17;
            label2.Text = "Tipo Equipamiento";
            // 
            // CboProveedor
            // 
            CboProveedor.FormattingEnabled = true;
            CboProveedor.Location = new Point(189, 116);
            CboProveedor.Name = "CboProveedor";
            CboProveedor.Size = new Size(225, 28);
            CboProveedor.TabIndex = 31;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(110, 168);
            label1.Name = "label1";
            label1.Size = new Size(64, 20);
            label1.TabIndex = 32;
            label1.Text = "Modelo;";
            // 
            // CboModelo
            // 
            CboModelo.FormattingEnabled = true;
            CboModelo.Location = new Point(189, 168);
            CboModelo.Name = "CboModelo";
            CboModelo.Size = new Size(225, 28);
            CboModelo.TabIndex = 33;
            // 
            // FrmIngresarEquipamientoI
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(464, 508);
            Controls.Add(CboModelo);
            Controls.Add(label1);
            Controls.Add(CboProveedor);
            Controls.Add(BtnCancelar);
            Controls.Add(BtnGuardar);
            Controls.Add(CboTipoEquipamiento);
            Controls.Add(txtProveedor);
            Controls.Add(label2);
            Margin = new Padding(3, 4, 3, 4);
            Name = "FrmIngresarEquipamientoI";
            Text = "Ingresar Equipamiento Indiviudal";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button BtnCancelar;
        private Button BtnGuardar;
        private ComboBox CboTipoEquipamiento;
        private Label txtProveedor;
        private Label label2;
        private ComboBox CboProveedor;
        private Label label1;
        private ComboBox CboModelo;
    }
}
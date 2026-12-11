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
            BtnCancelar.Location = new Point(135, 166);
            BtnCancelar.Name = "BtnCancelar";
            BtnCancelar.Size = new Size(91, 28);
            BtnCancelar.TabIndex = 30;
            BtnCancelar.Text = "Cancelar";
            BtnCancelar.UseVisualStyleBackColor = true;
            BtnCancelar.Click += BtnCancelar_Click;
            // 
            // BtnGuardar
            // 
            BtnGuardar.Location = new Point(257, 166);
            BtnGuardar.Name = "BtnGuardar";
            BtnGuardar.Size = new Size(91, 28);
            BtnGuardar.TabIndex = 29;
            BtnGuardar.Text = "Guardar";
            BtnGuardar.UseVisualStyleBackColor = true;
            BtnGuardar.Click += BtnGuardar_Click;
            // 
            // CboTipoEquipamiento
            // 
            CboTipoEquipamiento.FormattingEnabled = true;
            CboTipoEquipamiento.Location = new Point(165, 37);
            CboTipoEquipamiento.Name = "CboTipoEquipamiento";
            CboTipoEquipamiento.Size = new Size(197, 23);
            CboTipoEquipamiento.TabIndex = 28;
            CboTipoEquipamiento.SelectedIndexChanged += CboTipoEquipamiento_SelectedIndexChanged;
            // 
            // txtProveedor
            // 
            txtProveedor.AutoSize = true;
            txtProveedor.Location = new Point(75, 86);
            txtProveedor.Name = "txtProveedor";
            txtProveedor.Size = new Size(61, 15);
            txtProveedor.TabIndex = 18;
            txtProveedor.Text = "Proveedor";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(42, 40);
            label2.Name = "label2";
            label2.Size = new Size(108, 15);
            label2.TabIndex = 17;
            label2.Text = "Tipo Equipamiento";
            // 
            // CboProveedor
            // 
            CboProveedor.FormattingEnabled = true;
            CboProveedor.Location = new Point(165, 87);
            CboProveedor.Margin = new Padding(3, 2, 3, 2);
            CboProveedor.Name = "CboProveedor";
            CboProveedor.Size = new Size(197, 23);
            CboProveedor.TabIndex = 31;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(96, 126);
            label1.Name = "label1";
            label1.Size = new Size(48, 15);
            label1.TabIndex = 32;
            label1.Text = "Modelo";
            // 
            // CboModelo
            // 
            CboModelo.FormattingEnabled = true;
            CboModelo.Location = new Point(165, 126);
            CboModelo.Margin = new Padding(3, 2, 3, 2);
            CboModelo.Name = "CboModelo";
            CboModelo.Size = new Size(197, 23);
            CboModelo.TabIndex = 33;
            // 
            // FrmIngresarEquipamientoI
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(406, 381);
            Controls.Add(CboModelo);
            Controls.Add(label1);
            Controls.Add(CboProveedor);
            Controls.Add(BtnCancelar);
            Controls.Add(BtnGuardar);
            Controls.Add(CboTipoEquipamiento);
            Controls.Add(txtProveedor);
            Controls.Add(label2);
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
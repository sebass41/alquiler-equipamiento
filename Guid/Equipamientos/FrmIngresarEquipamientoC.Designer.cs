namespace Guid.Equipamientos
{
    partial class FrmIngresarEquipamientoC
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
            BoxTipoEquipamiento = new ComboBox();
            textProveedor = new TextBox();
            txtProveedor = new Label();
            label2 = new Label();
            txtEstado = new Label();
            textEstado = new TextBox();
            SuspendLayout();
            // 
            // BtnCancelar
            // 
            BtnCancelar.Location = new Point(189, 232);
            BtnCancelar.Margin = new Padding(3, 4, 3, 4);
            BtnCancelar.Name = "BtnCancelar";
            BtnCancelar.Size = new Size(104, 37);
            BtnCancelar.TabIndex = 30;
            BtnCancelar.Text = "Cancelar";
            BtnCancelar.UseVisualStyleBackColor = true;
            // 
            // BtnGuardar
            // 
            BtnGuardar.Location = new Point(310, 232);
            BtnGuardar.Margin = new Padding(3, 4, 3, 4);
            BtnGuardar.Name = "BtnGuardar";
            BtnGuardar.Size = new Size(104, 37);
            BtnGuardar.TabIndex = 29;
            BtnGuardar.Text = "Guardar";
            BtnGuardar.UseVisualStyleBackColor = true;
            // 
            // BoxTipoEquipamiento
            // 
            BoxTipoEquipamiento.FormattingEnabled = true;
            BoxTipoEquipamiento.Location = new Point(189, 49);
            BoxTipoEquipamiento.Margin = new Padding(3, 4, 3, 4);
            BoxTipoEquipamiento.Name = "BoxTipoEquipamiento";
            BoxTipoEquipamiento.Size = new Size(225, 28);
            BoxTipoEquipamiento.TabIndex = 28;
            // 
            // textProveedor
            // 
            textProveedor.Location = new Point(189, 104);
            textProveedor.Margin = new Padding(3, 4, 3, 4);
            textProveedor.Name = "textProveedor";
            textProveedor.Size = new Size(225, 27);
            textProveedor.TabIndex = 23;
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
            // txtEstado
            // 
            txtEstado.AutoSize = true;
            txtEstado.Location = new Point(86, 179);
            txtEstado.Name = "txtEstado";
            txtEstado.Size = new Size(54, 20);
            txtEstado.TabIndex = 19;
            txtEstado.Text = "Estado";
            // 
            // textEstado
            // 
            textEstado.Location = new Point(189, 168);
            textEstado.Margin = new Padding(3, 4, 3, 4);
            textEstado.Name = "textEstado";
            textEstado.Size = new Size(225, 27);
            textEstado.TabIndex = 24;
            // 
            // FrmIngresarEquipamientoC
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(464, 323);
            Controls.Add(BtnCancelar);
            Controls.Add(BtnGuardar);
            Controls.Add(BoxTipoEquipamiento);
            Controls.Add(textEstado);
            Controls.Add(textProveedor);
            Controls.Add(txtEstado);
            Controls.Add(txtProveedor);
            Controls.Add(label2);
            Margin = new Padding(3, 4, 3, 4);
            Name = "FrmIngresarEquipamientoC";
            Text = "Ingresar Equipamiento";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button BtnCancelar;
        private Button BtnGuardar;
        private ComboBox BoxTipoEquipamiento;
        private TextBox textProveedor;
        private Label txtProveedor;
        private Label label2;
        private Label txtEstado;
        private TextBox textEstado;
    }
}
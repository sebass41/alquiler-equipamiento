namespace Guid.Equipamientos
{
    partial class FrmIngresarEquipamiento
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
            comboBox1 = new ComboBox();
            textBox4 = new TextBox();
            txtProveedor = new Label();
            label2 = new Label();
            txtEstado = new Label();
            textBox3 = new TextBox();
            SuspendLayout();
            // 
            // BtnCancelar
            // 
            BtnCancelar.Location = new Point(165, 174);
            BtnCancelar.Name = "BtnCancelar";
            BtnCancelar.Size = new Size(91, 28);
            BtnCancelar.TabIndex = 30;
            BtnCancelar.Text = "Cancelar";
            BtnCancelar.UseVisualStyleBackColor = true;
            // 
            // BtnGuardar
            // 
            BtnGuardar.Location = new Point(271, 174);
            BtnGuardar.Name = "BtnGuardar";
            BtnGuardar.Size = new Size(91, 28);
            BtnGuardar.TabIndex = 29;
            BtnGuardar.Text = "Guardar";
            BtnGuardar.UseVisualStyleBackColor = true;
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(165, 37);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(197, 23);
            comboBox1.TabIndex = 28;
            // 
            // textBox4
            // 
            textBox4.Location = new Point(165, 78);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(197, 23);
            textBox4.TabIndex = 23;
            // 
            // txtProveedor
            // 
            txtProveedor.AutoSize = true;
            txtProveedor.Location = new Point(75, 86);
            txtProveedor.Name = "txtProveedor";
            txtProveedor.Size = new Size(61, 15);
            txtProveedor.TabIndex = 18;
            txtProveedor.Text = "Proveedor";
            //txtProveedor.Click += label3_Click;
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
            // txtEstado
            // 
            txtEstado.AutoSize = true;
            txtEstado.Location = new Point(75, 134);
            txtEstado.Name = "txtEstado";
            txtEstado.Size = new Size(42, 15);
            txtEstado.TabIndex = 19;
            txtEstado.Text = "Estado";
            // 
            // textBox3
            // 
            textBox3.Location = new Point(165, 126);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(197, 23);
            textBox3.TabIndex = 24;
            // 
            // FrmIngresarEquipamiento
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(406, 242);
            Controls.Add(BtnCancelar);
            Controls.Add(BtnGuardar);
            Controls.Add(comboBox1);
            Controls.Add(textBox3);
            Controls.Add(textBox4);
            Controls.Add(txtEstado);
            Controls.Add(txtProveedor);
            Controls.Add(label2);
            Name = "FrmIngresarEquipamiento";
            Text = "Ingresar Equipamiento";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button BtnCancelar;
        private Button BtnGuardar;
        private ComboBox comboBox1;
        private TextBox textBox4;
        private Label txtProveedor;
        private Label label2;
        private Label txtEstado;
        private TextBox textBox3;
    }
}
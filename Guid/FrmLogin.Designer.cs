namespace Guid
{
    partial class FrmLogin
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
            BtnLogin = new Button();
            lblCorreo = new Label();
            TxtEmail = new TextBox();
            TxtContrasenia = new TextBox();
            lblContrasenia = new Label();
            SuspendLayout();
            // 
            // BtnLogin
            // 
            BtnLogin.BackColor = SystemColors.HotTrack;
            BtnLogin.Cursor = Cursors.Hand;
            BtnLogin.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            BtnLogin.ForeColor = Color.White;
            BtnLogin.Location = new Point(321, 314);
            BtnLogin.Name = "BtnLogin";
            BtnLogin.Size = new Size(132, 29);
            BtnLogin.TabIndex = 0;
            BtnLogin.Text = "Iniciar Sesion";
            BtnLogin.UseVisualStyleBackColor = false;
            BtnLogin.Click += BtnLogin_Click;
            // 
            // lblCorreo
            // 
            lblCorreo.AutoSize = true;
            lblCorreo.BackColor = Color.Transparent;
            lblCorreo.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblCorreo.ForeColor = SystemColors.ControlLight;
            lblCorreo.Location = new Point(350, 66);
            lblCorreo.Name = "lblCorreo";
            lblCorreo.Size = new Size(76, 32);
            lblCorreo.TabIndex = 1;
            lblCorreo.Text = "Email";
            lblCorreo.Click += lblCorreo_Click;
            // 
            // TxtEmail
            // 
            TxtEmail.Location = new Point(297, 112);
            TxtEmail.Name = "TxtEmail";
            TxtEmail.Size = new Size(191, 27);
            TxtEmail.TabIndex = 2;
            TxtEmail.Text = "admin@gmail.com";
            // 
            // TxtContrasenia
            // 
            TxtContrasenia.Location = new Point(297, 241);
            TxtContrasenia.Name = "TxtContrasenia";
            TxtContrasenia.Size = new Size(191, 27);
            TxtContrasenia.TabIndex = 3;
            TxtContrasenia.Text = "admin1234";
            // 
            // lblContrasenia
            // 
            lblContrasenia.AutoSize = true;
            lblContrasenia.BackColor = Color.Transparent;
            lblContrasenia.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblContrasenia.ForeColor = SystemColors.ButtonHighlight;
            lblContrasenia.Location = new Point(321, 189);
            lblContrasenia.Name = "lblContrasenia";
            lblContrasenia.Size = new Size(143, 32);
            lblContrasenia.TabIndex = 4;
            lblContrasenia.Text = "Contraseña";
            lblContrasenia.TextAlign = ContentAlignment.TopCenter;
            // 
            // FrmLogin
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.fondo_login;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(777, 450);
            Controls.Add(lblContrasenia);
            Controls.Add(TxtContrasenia);
            Controls.Add(TxtEmail);
            Controls.Add(lblCorreo);
            Controls.Add(BtnLogin);
            Name = "FrmLogin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Iniciar Sesion";
            Load += FrmLogin_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button BtnLogin;
        private Label lblCorreo;
        private TextBox TxtEmail;
        private TextBox TxtContrasenia;
        private Label lblContrasenia;
    }
}
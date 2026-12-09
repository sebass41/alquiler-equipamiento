namespace WinFormsApp1
{
    partial class FrmMainAdmin
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            toolTip1 = new ToolTip(components);
            menuStrip1 = new MenuStrip();
            clientesToolStripMenuItem = new ToolStripMenuItem();
            TsmiAgregarCliente = new ToolStripMenuItem();
            verTodosToolStripMenuItem = new ToolStripMenuItem();
            equipamientosToolStripMenuItem = new ToolStripMenuItem();
            solicitudesToolStripMenuItem = new ToolStripMenuItem();
            eventosToolStripMenuItem = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.BackColor = SystemColors.ActiveCaption;
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { clientesToolStripMenuItem, equipamientosToolStripMenuItem, solicitudesToolStripMenuItem, eventosToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(1183, 28);
            menuStrip1.TabIndex = 1;
            menuStrip1.Text = "menuStrip1";
            // 
            // clientesToolStripMenuItem
            // 
            clientesToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { TsmiAgregarCliente, verTodosToolStripMenuItem });
            clientesToolStripMenuItem.Image = Guid.Properties.Resources.clientes;
            clientesToolStripMenuItem.Name = "clientesToolStripMenuItem";
            clientesToolStripMenuItem.Size = new Size(95, 24);
            clientesToolStripMenuItem.Text = "Clientes";
            // 
            // TsmiAgregarCliente
            // 
            TsmiAgregarCliente.Image = Guid.Properties.Resources.agregar_icon;
            TsmiAgregarCliente.Name = "TsmiAgregarCliente";
            TsmiAgregarCliente.Size = new Size(224, 26);
            TsmiAgregarCliente.Text = "Nuevo";
            TsmiAgregarCliente.Click += TsmiAgregarCliente_Click;
            // 
            // verTodosToolStripMenuItem
            // 
            verTodosToolStripMenuItem.Image = Guid.Properties.Resources.view_icon;
            verTodosToolStripMenuItem.Name = "verTodosToolStripMenuItem";
            verTodosToolStripMenuItem.Size = new Size(224, 26);
            verTodosToolStripMenuItem.Text = "Ver Todos";
            // 
            // equipamientosToolStripMenuItem
            // 
            equipamientosToolStripMenuItem.Name = "equipamientosToolStripMenuItem";
            equipamientosToolStripMenuItem.Size = new Size(122, 24);
            equipamientosToolStripMenuItem.Text = "Equipamientos";
            // 
            // solicitudesToolStripMenuItem
            // 
            solicitudesToolStripMenuItem.Name = "solicitudesToolStripMenuItem";
            solicitudesToolStripMenuItem.Size = new Size(95, 24);
            solicitudesToolStripMenuItem.Text = "Solicitudes";
            // 
            // eventosToolStripMenuItem
            // 
            eventosToolStripMenuItem.Name = "eventosToolStripMenuItem";
            eventosToolStripMenuItem.Size = new Size(74, 24);
            eventosToolStripMenuItem.Text = "Eventos";
            // 
            // FrmMainAdmin
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Guid.Properties.Resources.fondo_main;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1183, 609);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "FrmMainAdmin";
            Text = "Principal Administrador";
            WindowState = FormWindowState.Maximized;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ToolTip toolTip1;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem clientesToolStripMenuItem;
        private ToolStripMenuItem TsmiAgregarCliente;
        private ToolStripMenuItem verTodosToolStripMenuItem;
        private ToolStripMenuItem equipamientosToolStripMenuItem;
        private ToolStripMenuItem solicitudesToolStripMenuItem;
        private ToolStripMenuItem eventosToolStripMenuItem;
    }
}

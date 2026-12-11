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
            TsmiVerTodos = new ToolStripMenuItem();
            equipamientosToolStripMenuItem = new ToolStripMenuItem();
            nuevoToolStripMenuItem = new ToolStripMenuItem();
            TsmiAgregarEquipamientoI = new ToolStripMenuItem();
            TsmiAgregarEquipamientoC = new ToolStripMenuItem();
            verTodosToolStripMenuItem = new ToolStripMenuItem();
            solicitudesToolStripMenuItem = new ToolStripMenuItem();
            TsmiNuevaSolicitud = new ToolStripMenuItem();
            eventosToolStripMenuItem = new ToolStripMenuItem();
            TsmiVerSolicitudes = new ToolStripMenuItem();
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
            clientesToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { TsmiAgregarCliente, TsmiVerTodos });
            clientesToolStripMenuItem.Image = Guid.Properties.Resources.clientes;
            clientesToolStripMenuItem.Name = "clientesToolStripMenuItem";
            clientesToolStripMenuItem.Size = new Size(95, 24);
            clientesToolStripMenuItem.Text = "Clientes";
            // 
            // TsmiAgregarCliente
            // 
            TsmiAgregarCliente.Image = Guid.Properties.Resources.agregar_icon;
            TsmiAgregarCliente.Name = "TsmiAgregarCliente";
            TsmiAgregarCliente.Size = new Size(157, 26);
            TsmiAgregarCliente.Text = "Nuevo";
            TsmiAgregarCliente.Click += TsmiAgregarCliente_Click;
            // 
            // TsmiVerTodos
            // 
            TsmiVerTodos.Image = Guid.Properties.Resources.view_icon;
            TsmiVerTodos.Name = "TsmiVerTodos";
            TsmiVerTodos.Size = new Size(157, 26);
            TsmiVerTodos.Text = "Ver Todos";
            TsmiVerTodos.Click += TsmiVerTodos_Click;
            // 
            // equipamientosToolStripMenuItem
            // 
            equipamientosToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { nuevoToolStripMenuItem, verTodosToolStripMenuItem });
            equipamientosToolStripMenuItem.Image = Guid.Properties.Resources.proyeccion_icon;
            equipamientosToolStripMenuItem.Name = "equipamientosToolStripMenuItem";
            equipamientosToolStripMenuItem.Size = new Size(142, 24);
            equipamientosToolStripMenuItem.Text = "Equipamientos";
            // 
            // nuevoToolStripMenuItem
            // 
            nuevoToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { TsmiAgregarEquipamientoI, TsmiAgregarEquipamientoC });
            nuevoToolStripMenuItem.Image = Guid.Properties.Resources.agregar_icon;
            nuevoToolStripMenuItem.Name = "nuevoToolStripMenuItem";
            nuevoToolStripMenuItem.Size = new Size(157, 26);
            nuevoToolStripMenuItem.Text = "Nuevo";
            // 
            // TsmiAgregarEquipamientoI
            // 
            TsmiAgregarEquipamientoI.Name = "TsmiAgregarEquipamientoI";
            TsmiAgregarEquipamientoI.Size = new Size(157, 26);
            TsmiAgregarEquipamientoI.Text = "Individual";
            TsmiAgregarEquipamientoI.Click += TsmiAgregarEquipamientoI_Click;
            // 
            // TsmiAgregarEquipamientoC
            // 
            TsmiAgregarEquipamientoC.Name = "TsmiAgregarEquipamientoC";
            TsmiAgregarEquipamientoC.Size = new Size(157, 26);
            TsmiAgregarEquipamientoC.Text = "Cantidad";
            TsmiAgregarEquipamientoC.Click += TsmiAgregarEquipamientoC_Click;
            // 
            // verTodosToolStripMenuItem
            // 
            verTodosToolStripMenuItem.Image = Guid.Properties.Resources.view_icon;
            verTodosToolStripMenuItem.Name = "verTodosToolStripMenuItem";
            verTodosToolStripMenuItem.Size = new Size(157, 26);
            verTodosToolStripMenuItem.Text = "Ver Todos";
            // 
            // solicitudesToolStripMenuItem
            // 
            solicitudesToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { TsmiNuevaSolicitud, TsmiVerSolicitudes });
            solicitudesToolStripMenuItem.Image = Guid.Properties.Resources.solicitud_icon;
            solicitudesToolStripMenuItem.Name = "solicitudesToolStripMenuItem";
            solicitudesToolStripMenuItem.Size = new Size(115, 24);
            solicitudesToolStripMenuItem.Text = "Solicitudes";
            // 
            // TsmiNuevaSolicitud
            // 
            TsmiNuevaSolicitud.Image = Guid.Properties.Resources.agregar_icon;
            TsmiNuevaSolicitud.Name = "TsmiNuevaSolicitud";
            TsmiNuevaSolicitud.Size = new Size(224, 26);
            TsmiNuevaSolicitud.Text = "Nueva Solicitud";
            TsmiNuevaSolicitud.Click += TsmiNuevaSolicitud_Click;
            // 
            // eventosToolStripMenuItem
            // 
            eventosToolStripMenuItem.Name = "eventosToolStripMenuItem";
            eventosToolStripMenuItem.Size = new Size(74, 24);
            eventosToolStripMenuItem.Text = "Eventos";
            // 
            // TsmiVerSolicitudes
            // 
            TsmiVerSolicitudes.Image = Guid.Properties.Resources.view_icon;
            TsmiVerSolicitudes.Name = "TsmiVerSolicitudes";
            TsmiVerSolicitudes.Size = new Size(224, 26);
            TsmiVerSolicitudes.Text = "Ver ";
            TsmiVerSolicitudes.Click += TsmiVerSolicitudes_Click;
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
        private ToolStripMenuItem TsmiVerTodos;
        private ToolStripMenuItem equipamientosToolStripMenuItem;
        private ToolStripMenuItem solicitudesToolStripMenuItem;
        private ToolStripMenuItem eventosToolStripMenuItem;
        private ToolStripMenuItem nuevoToolStripMenuItem;
        private ToolStripMenuItem TsmiAgregarEquipamientoI;
        private ToolStripMenuItem TsmiAgregarEquipamientoC;
        private ToolStripMenuItem verTodosToolStripMenuItem;
        private ToolStripMenuItem TsmiNuevaSolicitud;
        private ToolStripMenuItem TsmiVerSolicitudes;
    }
}

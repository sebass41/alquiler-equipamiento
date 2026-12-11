namespace Guid.Clientes
{
    partial class FrmVerSolicitudes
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
            BtnAgregar = new Button();
            BtnDetalle = new Button();
            BtnEditar = new Button();
            gbAccionesCliente = new GroupBox();
            BtnBuscar = new Button();
            splitContainer1 = new SplitContainer();
            dgvListaClientes = new DataGridView();
            nombreDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            apellidoDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            emailDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            telefonoDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            tipoClienteDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            clienteBindingSource = new BindingSource(components);
            tareaBindingSource = new BindingSource(components);
            gbAccionesCliente.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvListaClientes).BeginInit();
            ((System.ComponentModel.ISupportInitialize)clienteBindingSource).BeginInit();
            ((System.ComponentModel.ISupportInitialize)tareaBindingSource).BeginInit();
            SuspendLayout();
            // 
            // BtnAgregar
            // 
            BtnAgregar.BackgroundImage = Properties.Resources.agregar_usuario_icon;
            BtnAgregar.BackgroundImageLayout = ImageLayout.Stretch;
            BtnAgregar.Cursor = Cursors.Hand;
            BtnAgregar.FlatStyle = FlatStyle.Flat;
            BtnAgregar.Location = new Point(686, 12);
            BtnAgregar.Name = "BtnAgregar";
            BtnAgregar.Size = new Size(50, 49);
            BtnAgregar.TabIndex = 1;
            BtnAgregar.UseVisualStyleBackColor = true;
            // 
            // BtnDetalle
            // 
            BtnDetalle.BackgroundImage = Properties.Resources.detalle_icon;
            BtnDetalle.BackgroundImageLayout = ImageLayout.Stretch;
            BtnDetalle.Cursor = Cursors.Hand;
            BtnDetalle.FlatStyle = FlatStyle.Flat;
            BtnDetalle.Location = new Point(45, 22);
            BtnDetalle.Name = "BtnDetalle";
            BtnDetalle.Size = new Size(60, 49);
            BtnDetalle.TabIndex = 1;
            BtnDetalle.UseVisualStyleBackColor = true;
            // 
            // BtnEditar
            // 
            BtnEditar.BackgroundImage = Properties.Resources.editar_icon;
            BtnEditar.BackgroundImageLayout = ImageLayout.Stretch;
            BtnEditar.Cursor = Cursors.Hand;
            BtnEditar.FlatStyle = FlatStyle.Flat;
            BtnEditar.Location = new Point(139, 22);
            BtnEditar.Name = "BtnEditar";
            BtnEditar.Size = new Size(66, 49);
            BtnEditar.TabIndex = 1;
            BtnEditar.UseVisualStyleBackColor = true;
            // 
            // gbAccionesCliente
            // 
            gbAccionesCliente.Controls.Add(BtnDetalle);
            gbAccionesCliente.Controls.Add(BtnEditar);
            gbAccionesCliente.Enabled = false;
            gbAccionesCliente.Location = new Point(850, 3);
            gbAccionesCliente.Name = "gbAccionesCliente";
            gbAccionesCliente.Size = new Size(233, 77);
            gbAccionesCliente.TabIndex = 3;
            gbAccionesCliente.TabStop = false;
            gbAccionesCliente.Text = "Acciones sobre clientes";
            // 
            // BtnBuscar
            // 
            BtnBuscar.BackgroundImage = Properties.Resources.lupa_icon;
            BtnBuscar.BackgroundImageLayout = ImageLayout.Stretch;
            BtnBuscar.Cursor = Cursors.Hand;
            BtnBuscar.FlatStyle = FlatStyle.Flat;
            BtnBuscar.Location = new Point(773, 12);
            BtnBuscar.Name = "BtnBuscar";
            BtnBuscar.Size = new Size(47, 49);
            BtnBuscar.TabIndex = 2;
            BtnBuscar.UseVisualStyleBackColor = true;
            // 
            // splitContainer1
            // 
            splitContainer1.Dock = DockStyle.Fill;
            splitContainer1.Location = new Point(0, 0);
            splitContainer1.Name = "splitContainer1";
            splitContainer1.Orientation = Orientation.Horizontal;
            // 
            // splitContainer1.Panel1
            // 
            splitContainer1.Panel1.BackColor = SystemColors.ActiveCaption;
            splitContainer1.Panel1.Controls.Add(gbAccionesCliente);
            splitContainer1.Panel1.Controls.Add(BtnBuscar);
            splitContainer1.Panel1.Controls.Add(BtnAgregar);
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.Controls.Add(dgvListaClientes);
            splitContainer1.Size = new Size(1086, 555);
            splitContainer1.SplitterDistance = 77;
            splitContainer1.TabIndex = 2;
            // 
            // dgvListaClientes
            // 
            dgvListaClientes.AllowUserToAddRows = false;
            dgvListaClientes.AllowUserToDeleteRows = false;
            dgvListaClientes.AllowUserToResizeColumns = false;
            dgvListaClientes.AutoGenerateColumns = false;
            dgvListaClientes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvListaClientes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvListaClientes.Columns.AddRange(new DataGridViewColumn[] { nombreDataGridViewTextBoxColumn, apellidoDataGridViewTextBoxColumn, emailDataGridViewTextBoxColumn, telefonoDataGridViewTextBoxColumn, tipoClienteDataGridViewTextBoxColumn });
            dgvListaClientes.DataSource = clienteBindingSource;
            dgvListaClientes.Dock = DockStyle.Fill;
            dgvListaClientes.Location = new Point(0, 0);
            dgvListaClientes.Name = "dgvListaClientes";
            dgvListaClientes.ReadOnly = true;
            dgvListaClientes.RowHeadersWidth = 51;
            dgvListaClientes.Size = new Size(1086, 474);
            dgvListaClientes.TabIndex = 0;
            dgvListaClientes.SelectionChanged += dgvListaClientes_SelectionChanged;
            // 
            // nombreDataGridViewTextBoxColumn
            // 
            nombreDataGridViewTextBoxColumn.DataPropertyName = "Nombre";
            nombreDataGridViewTextBoxColumn.HeaderText = "Nombre";
            nombreDataGridViewTextBoxColumn.MinimumWidth = 6;
            nombreDataGridViewTextBoxColumn.Name = "nombreDataGridViewTextBoxColumn";
            nombreDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // apellidoDataGridViewTextBoxColumn
            // 
            apellidoDataGridViewTextBoxColumn.DataPropertyName = "Apellido";
            apellidoDataGridViewTextBoxColumn.HeaderText = "Apellido";
            apellidoDataGridViewTextBoxColumn.MinimumWidth = 6;
            apellidoDataGridViewTextBoxColumn.Name = "apellidoDataGridViewTextBoxColumn";
            apellidoDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // emailDataGridViewTextBoxColumn
            // 
            emailDataGridViewTextBoxColumn.DataPropertyName = "Email";
            emailDataGridViewTextBoxColumn.HeaderText = "Email";
            emailDataGridViewTextBoxColumn.MinimumWidth = 6;
            emailDataGridViewTextBoxColumn.Name = "emailDataGridViewTextBoxColumn";
            emailDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // telefonoDataGridViewTextBoxColumn
            // 
            telefonoDataGridViewTextBoxColumn.DataPropertyName = "Telefono";
            telefonoDataGridViewTextBoxColumn.HeaderText = "Telefono";
            telefonoDataGridViewTextBoxColumn.MinimumWidth = 6;
            telefonoDataGridViewTextBoxColumn.Name = "telefonoDataGridViewTextBoxColumn";
            telefonoDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // tipoClienteDataGridViewTextBoxColumn
            // 
            tipoClienteDataGridViewTextBoxColumn.DataPropertyName = "TipoCliente";
            tipoClienteDataGridViewTextBoxColumn.HeaderText = "Tipo de Cliente";
            tipoClienteDataGridViewTextBoxColumn.MinimumWidth = 6;
            tipoClienteDataGridViewTextBoxColumn.Name = "tipoClienteDataGridViewTextBoxColumn";
            tipoClienteDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // clienteBindingSource
            // 
            clienteBindingSource.DataSource = typeof(Entidades.Cliente);
            // 
            // FrmListaClientes
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1086, 555);
            Controls.Add(splitContainer1);
            Margin = new Padding(3, 4, 3, 4);
            Name = "FrmListaClientes";
            Text = "Ver Clientes";
            gbAccionesCliente.ResumeLayout(false);
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvListaClientes).EndInit();
            ((System.ComponentModel.ISupportInitialize)clienteBindingSource).EndInit();
            ((System.ComponentModel.ISupportInitialize)tareaBindingSource).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Button BtnAgregar;
        private Button BtnDetalle;
        private Button BtnEditar;
        private GroupBox gbAccionesCliente;
        private Button BtnBuscar;
        private SplitContainer splitContainer1;
        private DataGridView dgvListaClientes;
        private BindingSource tareaBindingSource;
        private BindingSource clienteBindingSource;
        private DataGridViewTextBoxColumn nombreDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn apellidoDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn emailDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn telefonoDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn tipoClienteDataGridViewTextBoxColumn;
    }
}
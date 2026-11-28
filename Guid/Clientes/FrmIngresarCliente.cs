using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Guid.Clientes
{
    public partial class FrmIngresarCliente : Form
    {
        public FrmIngresarCliente()
        {
            InitializeComponent();
        }
        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            string nombre = txtNombre.Text;
            string apellido = txtApellido.Text;
            string telefono = Telefono.Text;
            string email = txtEmail.Text;
            string tarjeta = txtTarjeta.Text.Trim();
        }
        private void BtnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
            Application.Exit();
        }
    }
}

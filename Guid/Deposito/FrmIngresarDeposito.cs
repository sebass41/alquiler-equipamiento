using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Guid.Deposito
{
    public partial class FrmIngresarDeposito : Form
    {
        public FrmIngresarDeposito()
        {
            InitializeComponent();
        }

        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            string direccion = txtDireccion.Text;
            string descripcion = txtDescripcion.Text;
        }

        private void BtnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
            Application.Exit();
        }
    }
}

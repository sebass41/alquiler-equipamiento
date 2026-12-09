using Guid.Clientes;
using Gestores;
using Entidades;

namespace WinFormsApp1
{
    public partial class FrmMainAdmin : Form
    {
        public FrmMainAdmin()
        {
            InitializeComponent();
        }

        private void TsmiAgregarCliente_Click(object sender, EventArgs e)
        {
            Guid.Clientes.FrmIngresarCliente frmAlta = new Guid.Clientes.FrmIngresarCliente();
            //frmAlta.MdiParent = this;
            DialogResult resultALta = frmAlta.ShowDialog();
            if (resultALta == DialogResult.OK)
            {
                MessageBox.Show($"El cliente fue agregado satisfactoriamente.");
            }

        }
    }
}

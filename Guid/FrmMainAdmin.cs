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
            this.IsMdiContainer = true;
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

        
        private void TsmiVerTodos_Click(object sender, EventArgs e)
        {
            Guid.Clientes.FrmListaClientes frmLista = new Guid.Clientes.FrmListaClientes();
            frmLista.MdiParent = this;
            frmLista.Show();
        }
    }
}

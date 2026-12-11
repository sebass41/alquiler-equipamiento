using Gestores;
using Entidades;

namespace Guid.Clientes
{
    public partial class FrmVerSolicitudes : Form
    {
        private GestorCliente _gestor = new GestorCliente();
        public FrmVerSolicitudes()
        {
            InitializeComponent();
            CargarClientes();
        }

        private void btnAsign_Click(object sender, EventArgs e)
        {

        }

        private void CargarClientes()
        {
            dgvListaClientes.DataSource = null;
            dgvListaClientes.DataSource = _gestor.ObtenerClientes();
        }

        private void dgvListaClientes_SelectionChanged(object sender, EventArgs e)
        {
            SeleccionCliente(dgvListaClientes.SelectedRows.Count);
            if (dgvListaClientes.SelectedRows.Count > 0)
            {
                // Obtener datos de la fila seleccionada
                var cliente = dgvListaClientes.SelectedRows[0].DataBoundItem as Entidades.Cliente;
            }

        }

        private void SeleccionCliente(int numeroClienteSelect)
        {
            gbAccionesCliente.Enabled = (numeroClienteSelect > 0);
            if (numeroClienteSelect > 1)
            {
                BtnEditar.Enabled = false;
                BtnDetalle.Enabled = false;
            }
            else
            {
                BtnEditar.Enabled = true;
                BtnDetalle.Enabled = true;
            }
        }

    }
}

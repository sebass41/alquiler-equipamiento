using Gestores;
using Entidades;

namespace Guid.Solicitud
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
            dgvListaSolicitudes.DataSource = null;
            dgvListaSolicitudes.DataSource = _gestor.ObtenerClientes();
        }

        private void dgvListaClientes_SelectionChanged(object sender, EventArgs e)
        {
            SeleccionCliente(dgvListaSolicitudes.SelectedRows.Count);
            if (dgvListaSolicitudes.SelectedRows.Count > 0)
            {
                // Obtener datos de la fila seleccionada
                var cliente = dgvListaSolicitudes.SelectedRows[0].DataBoundItem as Entidades.Cliente;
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

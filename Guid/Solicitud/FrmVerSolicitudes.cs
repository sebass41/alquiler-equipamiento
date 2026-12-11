using Gestores;
using Entidades;
using Entidades.Vistas;

namespace Guid.Solicitud
{
    public partial class FrmVerSolicitudes : Form
    {
        private GestorSolicitud _gestor = new GestorSolicitud();
        private List<SolicitudLista> _solicitudes = new();
        public FrmVerSolicitudes()
        {
            InitializeComponent();
            _solicitudes = _gestor.ObtenerSolicitudes();
            CargarSolicitudes();
        }

        private void btnAsign_Click(object sender, EventArgs e)
        {

        }

        private void CargarSolicitudes()
        {
            dgvListaSolicitudes.DataSource = null;
            dgvListaSolicitudes.DataSource = _gestor.ObtenerSolicitudes();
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

        private void BtnAgregar_Click(object sender, EventArgs e)
        {

        }
    }
}

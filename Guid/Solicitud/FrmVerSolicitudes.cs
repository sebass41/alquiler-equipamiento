using Gestores;
using Entidades;
using Entidades.Vistas;

namespace Guid.Solicitud
{
    public partial class FrmVerSolicitudes : Form
    {
        private GestorSolicitud _gestor = new GestorSolicitud();
        private List<SolicitudLista> _solicitudes = new();
        private int _idSolicitud;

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


        private void SeleccionSolicitud(int numeroSolicitudSelect)
        {
            gbAccionesSolicitudes.Enabled = (numeroSolicitudSelect > 0);
            if (numeroSolicitudSelect > 1)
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

        private void BtnAceptar_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Solicitud aprobada correctamente.");
            FrmCrearPedido frmCrearPedido = new(_idSolicitud);
            DialogResult result = frmCrearPedido.ShowDialog();
            if (result == DialogResult.OK)
            {
                MessageBox.Show($"El pedido fue agregado satisfactoriamente.");
            }
        }

        private void dgvListaSolicitudes_SelectionChanged(object sender, EventArgs e)
        {
            SeleccionSolicitud(dgvListaSolicitudes.SelectedRows.Count);
            if (dgvListaSolicitudes.SelectedRows.Count > 0)
            {
                _idSolicitud = Convert.ToInt32(
                    dgvListaSolicitudes.SelectedRows[0].Cells[0].Value
                );
            }
        }
    }
}

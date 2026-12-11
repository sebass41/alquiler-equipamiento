
using Entidades;
using Entidades.Enums;
using Entidades.Vistas;
using Gestores;

namespace Guid.Solicitud
{
    public partial class FrmCrearPedido : Form
    {
        private int _idSolicitud;
        private List<MetodoEntrega> metodosEntrega = new List<MetodoEntrega>
        {
            MetodoEntrega.DOMICILIO,
            MetodoEntrega.EVENTO,
            MetodoEntrega.lOCAL
        };
        public FrmCrearPedido(int idSolicitud)
        {
            InitializeComponent();

            _idSolicitud = idSolicitud;
            CboMetodoEntrega.DataSource = metodosEntrega;
            CargarCabecera();
            CargarEquipamientosSolicitados();
            CargarEquipamientosColectivos();
            CargarEquipamientosIndividuales();
        }

        private void CargarCabecera()
        {
            GestorSolicitud gestor = new();

            CabeceraAceptarSolicitud cabecera =
                gestor.ObtenerDatosCabecera(_idSolicitud);

            lblVIdSolicitud.Text = _idSolicitud.ToString();
            lblVCliente.Text = cabecera.Cliente;
            lblVEvento.Text = cabecera.TipoEvento.ToString();
            lblVFecha.Text = cabecera.FechaEvento.ToShortDateString();
        }

        private void CargarEquipamientosSolicitados()
        {
            GestorSolicitud gestor = new();

            List<EquipamientoSolicitado> detalles =
                gestor.ObtenerEquipamientosSolicitados(_idSolicitud);

            DgvEquipSolicitados.Rows.Clear();

            foreach (EquipamientoSolicitado detalle in detalles)
            {
                DgvEquipSolicitados.Rows.Add(
                    detalle.TipoEquipamiento,
                    detalle.CantidadSolicitada,
                    detalle.CantidadDisponible
                );
            }
        }

        private void CargarEquipamientosIndividuales()
        {
            GestorEquipamientoI gestor = new();

            List<EquipamientoIDisponible> equipamientos =
                gestor.ObtenerEquipamientosDisponibles(_idSolicitud);

            DgvEquipamientosI.Rows.Clear();

            foreach (EquipamientoIDisponible equipamiento in equipamientos)
            {
                DgvEquipamientosI.Rows.Add(
                    false,
                    equipamiento.IdEquipamiento,
                    equipamiento.TipoEquipamiento
                );
            }
        }

        private void CargarEquipamientosColectivos()
        {
            GestorEquipamientoC gestor = new();

            List<EquipamientoCDisponible> equipamientos =
                gestor.ObtenerEquipamientosDisponibles(_idSolicitud);

            DgvEquipamientosC.Rows.Clear();

            foreach (EquipamientoCDisponible equipamiento in equipamientos)
            {
                DgvEquipamientosC.Rows.Add(
                    equipamiento.IdEquipamiento,
                    equipamiento.TipoEquipamiento,
                    equipamiento.Stock,
                    0
                );
            }
        }

        private void BtnConfirmar_Click(object sender, EventArgs e)
        {
            if (CboMetodoEntrega.SelectedItem is not MetodoEntrega entrega)
                throw new ArgumentException("Debe seleccionar un método de entrega");

            DateTime fechaInicio = DtpFechaInicio.Value;
            DateTime fechaFin = DtpFechaFin.Value;

        }
    }
}

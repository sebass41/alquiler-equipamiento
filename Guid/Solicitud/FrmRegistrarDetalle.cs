using Entidades;
using Entidades.Enums;
using Gestores;

namespace Guid.Solicitud
{
    public partial class FrmRegistrarDetalle : Form
    {
        private int _idSolicitud;
        private List<DetalleSolicitud> _detalles = new();

        private List<TipoEquipamiento> tipoEquipamientos = new List<TipoEquipamiento>()
        {
            TipoEquipamiento.MICROFONO,
            TipoEquipamiento.PARLANTE,
            TipoEquipamiento.PROYECTOR,
            TipoEquipamiento.CONSOLA_DE_AUDIO,
            TipoEquipamiento.PANTALLA,
            TipoEquipamiento.LUZ_LED,
            TipoEquipamiento.CABLES,
            TipoEquipamiento.EXTENSION,
            TipoEquipamiento.ADAPTADOR,
            TipoEquipamiento.SOPORTE,
            TipoEquipamiento.CAMARA,
            TipoEquipamiento.ATRIL
        };

        public FrmRegistrarDetalle(int idSolicitud)
        {
            InitializeComponent();
            _idSolicitud = idSolicitud;
            CboEquipamiento.DataSource = tipoEquipamientos;
        }

        private void BtnAgregar_Click(object sender, EventArgs e)
        {
            if (CboEquipamiento.SelectedItem is not TipoEquipamiento equipamiento)
            {
                MessageBox.Show("Debe seleccionar un equipamiento");
                return;
            }

            if (NudCantidad.Value <= 0)
            {
                MessageBox.Show("La cantidad debe ser mayor a 0");
                return;
            }

            DetalleSolicitud detalle = new DetalleSolicitud
            {
                IdSolicitud = _idSolicitud,
                TipoEquipamiento = equipamiento,
                Cantidad = (int)NudCantidad.Value
            };

            _detalles.Add(detalle);

            ActualizarGrilla();

            NudCantidad.Value = 1;
        }

        private void ActualizarGrilla()
        {
            DgvDetalleSolicitud.Rows.Clear();

            foreach (DetalleSolicitud detalle in _detalles)
            {
                DgvDetalleSolicitud.Rows.Add(
                    detalle.TipoEquipamiento,
                    detalle.Cantidad
                );
            }
        }

        private void btnFinalizar_Click(object sender, EventArgs e)
        {
            try
            {
                GestorSolicitud gestor = new();

                foreach (DetalleSolicitud detalle in _detalles)
                {
                    gestor.AgregarEquipamientoASolicitud(detalle);
                }

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void BtnEliminar_Click(object sender, EventArgs e)
        {
            if (DgvDetalleSolicitud.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selecciona un equipamiento.");
                return;
            }

            int indice = DgvDetalleSolicitud.SelectedRows[0].Index;

            _detalles.RemoveAt(indice);

            ActualizarGrilla();
        }
    }
}

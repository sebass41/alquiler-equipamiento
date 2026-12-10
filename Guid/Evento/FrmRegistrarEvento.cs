using Gestores;
using Entidades;
using Entidades.Enums;
using Guid.Solicitudes;

namespace Guid.Evento
{
    public partial class FrmRegistrarEvento : Form
    {
        private List<TipoEvento> tiposEvento = new List<TipoEvento>
        {
            TipoEvento.CUMPLEANOS,
            TipoEvento.CASAMIENTO,
            TipoEvento.CONGRESO,
            TipoEvento.EMPRESARIAL,
            TipoEvento.FERIA,
            TipoEvento.EXPOSICION,
            TipoEvento.FESTIVAL
        };
        public FrmRegistrarEvento()
        {
            InitializeComponent();
            CboTipoEvento.DataSource = tiposEvento;
        }
        private void BtnSiguiente_Click(object sender, EventArgs e)
        {

            try
            {
                TipoEvento tipoEvento = (TipoEvento)CboTipoEvento.SelectedItem;
                int direccionId = RegistrarDireccion(
                    new Direccion(txtCiudad.Text, txtCalle.Text, txtNumero.Text)
                );
                DateTime dateTime = DtpFecha.Value;
                TimeSpan horaInicio = DtpHoraInicio.Value.TimeOfDay;
                TimeSpan horaFin = DtpHoraFin.Value.TimeOfDay;

                var evento = new Entidades.Evento(tipoEvento, direccionId, dateTime, horaInicio, horaFin);

                GestorEvento gestor = new();
                int idEvento = gestor.RegistrarEvento(evento);

                FrmRegistrarSolicitud frmSolicitud = new FrmRegistrarSolicitud(idEvento);
                DialogResult resultado = frmSolicitud.ShowDialog();

                if (resultado == DialogResult.OK)
                {
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al agregar el cliente: {ex.Message}");
                this.DialogResult = DialogResult.Abort;
                this.Close();
            }
        }
        private void BtnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
            Application.Exit();
        }


        private void CboTipoCliente_SelectedIndexChanged(object sender, EventArgs e)
        {
            ComboBox comboBox = (ComboBox)sender;
            var selectedItem = comboBox.SelectedItem;
            TipoCliente tipo = (TipoCliente)selectedItem;
        }

        private int RegistrarDireccion(Direccion direccion)
        {
            try
            {
                GestorDireccion gestor = new GestorDireccion();
                return gestor.RegistrarDireccion(direccion);
            }
            catch
            {
                return 0;
            }
        }
    }
}

using Gestores;
using Entidades;
using Entidades.Enums;
using Guid.Solicitud;

namespace Guid.Solicitudes
{
    public partial class FrmRegistrarSolicitud : Form
    {
        private int _idEvento;

        public FrmRegistrarSolicitud(int idEvento)
        {
            InitializeComponent();
            _idEvento = idEvento;
            lblIdEvento.Text = _idEvento.ToString();
            CargarClientes();
        }
        private void BtnSiguiente_Click(object sender, EventArgs e)
        {

            int idCliente = (int)CboCliente.SelectedValue;
            string observaciones = txtObservaciones.Text;

            Entidades.Solicitud solicitud = new (
                idCliente,
                _idEvento,
                observaciones
            );
            try
            {
                GestorSolicitud gestor = new();
                int idSolicitud = gestor.AgregarSolicitud(solicitud);

                FrmRegistrarDetalle frmDetalle = new FrmRegistrarDetalle(idSolicitud);
                frmDetalle.ShowDialog();

                if(frmDetalle.DialogResult == DialogResult.OK)
                {
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Error al registrar la solicitud.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al registrar la solicitud: {ex.Message}");
                this.DialogResult = DialogResult.Abort;
                this.Close();
            }
        }
        private void BtnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
            Application.Exit();
        }

        private void CargarClientes()
        {
            GestorCliente gestorCliente = new GestorCliente();
            List<Cliente> clientes = gestorCliente.ObtenerClientes();
            CboCliente.DataSource = clientes;
            CboCliente.DisplayMember = "Nombre";
            CboCliente.ValueMember = "Id";
        }

        
    }
}

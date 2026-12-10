using Gestores;
using Entidades;
using Entidades.Enums;

namespace Guid.Solicitudes
{
    public partial class FrmRegistrarSolicitud : Form
    {
        private List<TipoCliente> tiposCliente = new List<TipoCliente>
        {
            TipoCliente.EMPRESA,
            TipoCliente.GOBIERNO,
            TipoCliente.INSTITUCION,
            TipoCliente.ORGANIZACION,
            TipoCliente.PERSONAL
        };
        public FrmRegistrarSolicitud()
        {
            InitializeComponent();
            CboCliente.DataSource = tiposCliente;
        }
        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            
            int cliente = (int)CboCliente.SelectedItem;
            //int evento = (int)CboEquipamiento.SelectedItem;
            string telefono = txtTelefono.Text;
            string email = txtEmail.Text;
            string? tarjeta = string.IsNullOrWhiteSpace(txtTarjeta.Text)
                ? null
                : txtTarjeta.Text.Trim();


            try
            {
                GestorSolicitud gestor = new();
                //gestor.AgregarCliente(cliente);
                this.DialogResult = DialogResult.OK;
                this.Close();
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

        private void BtnCancelar_Click_1(object sender, EventArgs e)
        {

        }

        private void CboTipoCliente_SelectedIndexChanged(object sender, EventArgs e)
        {
            ComboBox comboBox = (ComboBox)sender;
            var selectedItem = comboBox.SelectedItem;
            TipoCliente tipo = (TipoCliente)selectedItem;

        }
    }
}

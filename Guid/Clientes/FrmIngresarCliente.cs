using Gestores;
using Entidades;
using Entidades.Enums;

namespace Guid.Clientes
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
            CboTipoCliente.DataSource = tiposCliente;
        }
        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            
            string nombre = txtNombre.Text;
            string apellido = txtApellido.Text;
            string telefono = txtTelefono.Text;
            string email = txtEmail.Text;
            string? tarjeta = string.IsNullOrWhiteSpace(txtTarjeta.Text)
                ? null
                : txtTarjeta.Text.Trim();

            var cliente = new Cliente()
            {
                Nombre = nombre,
                Apellido = apellido,
                Telefono = telefono,
                Email = email,
                NroTarjeta = tarjeta,
                TipoCliente = (TipoCliente)CboTipoCliente.SelectedItem
            };

            try
            {
                GestorCliente gestor = new GestorCliente();
                gestor.AgregarCliente(cliente);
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

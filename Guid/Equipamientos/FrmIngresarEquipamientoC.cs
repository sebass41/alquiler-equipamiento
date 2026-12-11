using Entidades;
using Entidades.Enums;
using Gestores;

namespace Guid.Equipamientos
{
    public partial class FrmIngresarEquipamientoC : Form
    {
        private List<TipoEquipamiento> tiposEquipamiento = new List<TipoEquipamiento>
        {
            TipoEquipamiento.ATRIL,
            TipoEquipamiento.ALARGUES,
            TipoEquipamiento.PILAS,
            TipoEquipamiento.EXTENSION,
            TipoEquipamiento.SOPORTE,
            TipoEquipamiento.CABLES,
            TipoEquipamiento.ADAPTADOR
        };

        public FrmIngresarEquipamientoC()
        {
            InitializeComponent();
            CargarProveedores();
            CboTipoEquipamiento.DataSource = tiposEquipamiento;
        }

        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            if (CboTipoEquipamiento.SelectedItem is not TipoEquipamiento tipo)
                throw new ArgumentException("Debe seleccionar un tipo");
            string tipoEquipamiento = CboTipoEquipamiento.Text;
            string proveedor = txtProveedor.Text;
            string estado = txtEstado.Text;

            try
            {
                int idProveedor = (int)CboProveedor.SelectedValue;
                int stock = (int)NudStock.Value;

                EquipamientoI equipamiento = new EquipamientoI(
                    0,                  // Id (si es Identity)
                    tipo,
                    idProveedor,
                    EstadoEquipamiento.DISPONIBLE,
                    stock
                );

                GestorEquipamientoI gestor = new GestorEquipamientoI();

                gestor.AgregarEquipamientoI(equipamiento);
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

        }

        private void CargarProveedores()
        {
            GestorProveedor gestorProveedor = new GestorProveedor();
            List<Proveedor> proveedores = gestorProveedor.ObtenerProveedores();
            CboProveedor.DataSource = proveedores;
            CboProveedor.DisplayMember = "Nombre";
            CboProveedor.ValueMember = "Id";
        }
    }
}

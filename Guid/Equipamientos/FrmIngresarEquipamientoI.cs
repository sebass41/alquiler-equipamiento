using Entidades.Enums;
using Entidades;
using Gestores;

namespace Guid.Equipamientos
{
    public partial class FrmIngresarEquipamientoI : Form
    {
        private List<TipoEquipamiento> tiposEquipamiento = new List<TipoEquipamiento>
        {
            TipoEquipamiento.MICROFONO,
            TipoEquipamiento.PARLANTE,
            TipoEquipamiento.PROYECTOR,
            TipoEquipamiento.CONSOLA_DE_AUDIO,
            TipoEquipamiento.PANTALLA,
            TipoEquipamiento.LUZ_LED,
            TipoEquipamiento.SOSPORTE,
            TipoEquipamiento.CAMARA,
            TipoEquipamiento.ATRIL
        };


        public FrmIngresarEquipamientoI()
        {
            InitializeComponent();
            CargarProveedores();
            CboTipoEquipamiento.DataSource = tiposEquipamiento;
        }

        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            if (CboTipoEquipamiento.SelectedItem is not TipoEquipamiento tipo)
                throw new ArgumentException("Debe seleccionar un tipo");

            try
            {
                int idProveedor = Convert.ToInt32(CboProveedor.SelectedValue);

                EquipamientoI equipamiento = new EquipamientoI(
                    0,                  // Id (si es Identity)
                    tipo,
                    idProveedor,
                    "Disponible",
                    Convert.ToInt32(txtModelo.Text)
                );

                GestorEquipamientoI gestor = new GestorEquipamientoI();

                gestor.AgregarEquipamientoI(equipamiento);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void CargarProveedores()
        {
            GestorProveedor gestorProveedor = new GestorProveedor();
            List<Proveedor> proveedores = gestorProveedor.ObtenerProveedores();
            CboProveedor.DataSource = proveedores;
            CboProveedor.DisplayMember = "Nombre";
            CboProveedor.ValueMember = "Id";
        }

        private void CboTipoEquipamiento_SelectedIndexChanged(object sender, EventArgs e)
        {
            ComboBox comboBox = (ComboBox)sender;
            var selectedItem = comboBox.SelectedItem;
            TipoEquipamiento tipo = (TipoEquipamiento)selectedItem;

        }

        private void CboProveedor_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (CboProveedor.SelectedValue != null)
            {
                int idProveedor = Convert.ToInt32(CboProveedor.SelectedValue);
            }
        }
    }
}

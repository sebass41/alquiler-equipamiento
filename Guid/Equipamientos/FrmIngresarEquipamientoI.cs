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
            TipoEquipamiento.SOPORTE,
            TipoEquipamiento.CAMARA,
            TipoEquipamiento.ATRIL
        };


        public FrmIngresarEquipamientoI()
        {
            InitializeComponent();
            CargarProveedores();
            CargarModelos();
            CboTipoEquipamiento.DataSource = tiposEquipamiento;

        }

        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            if (CboTipoEquipamiento.SelectedItem is not TipoEquipamiento tipo)
                throw new ArgumentException("Debe seleccionar un tipo");

            try
            {
                int idProveedor = (int)CboProveedor.SelectedValue;
                int idModelo = (int)CboModelo.SelectedValue;

                EquipamientoI equipamiento = new EquipamientoI(
                    0,                  // Id (si es Identity)
                    tipo,
                    idProveedor,
                    EstadoEquipamiento.DISPONIBLE,
                    idModelo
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

        private void CargarProveedores()
        {
            GestorProveedor gestorProveedor = new GestorProveedor();
            List<Proveedor> proveedores = gestorProveedor.ObtenerProveedores();
            CboProveedor.DataSource = proveedores;
            CboProveedor.DisplayMember = "Nombre";
            CboProveedor.ValueMember = "Id";
        }

        private void CargarModelos()
        {
            GestorModelo gestorModelo = new GestorModelo();
            List<Modelo> modelos = gestorModelo.ObtenerModelos();
            CboModelo.DataSource = modelos;
            CboModelo.DisplayMember = "Nombre";
            CboModelo.ValueMember = "Id";
        }


        private void CboTipoEquipamiento_SelectedIndexChanged(object sender, EventArgs e)
        {
            ComboBox comboBox = (ComboBox)sender;
            var selectedItem = comboBox.SelectedItem;
            TipoEquipamiento tipo = (TipoEquipamiento)selectedItem;

        }

        private void BtnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
            Application.Exit();
        }
    }
}

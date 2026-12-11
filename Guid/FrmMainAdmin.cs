using Guid.Clientes;
using Guid.Equipamientos;
using Guid.Solicitud;
using Guid.Evento;
using Gestores;
using Entidades;

namespace WinFormsApp1
{
    public partial class FrmMainAdmin : Form
    {
        public FrmMainAdmin()
        {
            InitializeComponent();
            this.IsMdiContainer = true;
        }

        private void TsmiAgregarCliente_Click(object sender, EventArgs e)
        {
            FrmIngresarCliente frmAlta = new();
            //frmAlta.MdiParent = this;
            DialogResult resultALta = frmAlta.ShowDialog();
            if (resultALta == DialogResult.OK)
            {
                MessageBox.Show($"El cliente fue agregado satisfactoriamente.");
            }
        }


        private void TsmiVerTodos_Click(object sender, EventArgs e)
        {
            Guid.Clientes.FrmListaClientes frmLista = new Guid.Clientes.FrmListaClientes();
            frmLista.MdiParent = this;
            frmLista.Show();
        }

        private void TsmiAgregarEquipamientoI_Click(object sender, EventArgs e)
        {

            FrmIngresarEquipamientoI frmAlta = new();
            DialogResult resultALta = frmAlta.ShowDialog();
            if (resultALta == DialogResult.OK)
            {
                MessageBox.Show($"El equipamiento fue agregado satisfactoriamente.");
            }
        }

        private void TsmiAgregarEquipamientoC_Click(object sender, EventArgs e)
        {
            FrmIngresarEquipamientoC frmAlta = new();
            DialogResult resultALta = frmAlta.ShowDialog();
            if (resultALta == DialogResult.OK)
            {
                MessageBox.Show($"El equipamiento fue agregado satisfactoriamente.");
            }
        }

        private void TsmiNuevaSolicitud_Click(object sender, EventArgs e)
        {
            FrmRegistrarEvento nuevoEvento = new();
            DialogResult resultALta = nuevoEvento.ShowDialog();
            if (resultALta == DialogResult.OK)
            {
                MessageBox.Show($"El evento fue agregado satisfactoriamente.");
            }
        }

        private void TsmiVerSolicitudes_Click(object sender, EventArgs e)
        {
            FrmVerSolicitudes frmLista = new();
            frmLista.MdiParent = this;
            frmLista.Show();

        }
    }
}

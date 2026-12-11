using Entidades.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Guid.Equipamientos
{
    public partial class FrmIngresarEquipamientoC : Form
    {
        private List<TipoEquipamiento> tiposEquipamiento = new List<TipoEquipamiento>
        {
            TipoEquipamiento.CABLES,
            TipoEquipamiento.ALARGUES,
            TipoEquipamiento.PILAS
        };

        public FrmIngresarEquipamientoC()
        {
            InitializeComponent();
            CargarProveedores();
            CboTipoEquipamiento.DataSource = tiposEquipamiento;
        }

        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            if (BoxTipoEquipamiento.SelectedItem is not TipoEquipamiento tipo)
                throw new ArgumentException("Debe seleccionar un tipo");
            string tipoEquipamiento = BoxTipoEquipamiento.Text;
            string proveedor = txtProveedor.Text;
            string estado = txtEstado.Text;
        }

        private void BtnCancelar_Click(object sender, EventArgs e)
        {

        }
    }
}

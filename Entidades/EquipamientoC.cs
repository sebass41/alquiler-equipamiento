using Entidades.Enums;
namespace Entidades
{
    public class EquipamientoC : Equipamiento
    {
        public int Stock { get; set; }

        public EquipamientoC(TipoEquipamiento tipo, string proveedor, string estado, int stock) : base(tipo, proveedor, estado)
        {
            Stock = stock;
        }
    }
}

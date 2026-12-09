using Entidades.Enums;
namespace Entidades
{
    public class EquipamientoC : Equipamiento
    {
        public int Stock { get; set; }

        public EquipamientoC(int id, TipoEquipamiento tipo, int proveedor, string estado, int stock) : base(id, tipo, proveedor, estado)
        {
            Stock = stock;
        }
    }
}

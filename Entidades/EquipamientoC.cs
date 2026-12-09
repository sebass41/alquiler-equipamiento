using Entidades.Enums;
namespace Entidades
{
    public class EquipamientoC : Equipamiento
    {
        public int Stock { get; set; }

        public EquipamientoC(int id, TipoEquipamiento tipo, int proveedor, EstadoEquipamiento estado, int stock) : base(id, tipo, proveedor, estado)
        {
            Stock = stock;
        }
    }
}

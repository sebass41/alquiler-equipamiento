using Entidades.Enums;
namespace Entidades
{
    public class EquipamientoI : Equipamiento
    {
        public int Modelo { get; set; }

        public EquipamientoI(int id, TipoEquipamiento tipo, int proveedor, EstadoEquipamiento estado, int modelo) : base(id, tipo, proveedor, estado)
        {
            Modelo = modelo;
        }
    }
}

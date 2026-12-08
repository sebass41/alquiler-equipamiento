using Entidades.Enums;
namespace Entidades
{
    public class EquipamientoI : Equipamiento
    {
        public int Modelo { get; set; }

        public EquipamientoI(TipoEquipamiento tipo, string proveedor, string estado, int modelo) : base(tipo, proveedor, estado)
        {
            Modelo = modelo;
        }
    }
}

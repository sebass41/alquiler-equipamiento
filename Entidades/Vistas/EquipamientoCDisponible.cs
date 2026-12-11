
using Entidades.Enums;

namespace Entidades.Vistas
{
    public class EquipamientoCDisponible
    {
        public int IdEquipamiento { get; set; }
        public TipoEquipamiento TipoEquipamiento { get; set; }
        public int Stock { get; set; }
    }
}


using Entidades.Enums;

namespace Entidades
{
    public class DetalleSolicitud
    {
        public int IdSolicitud { get; set; }
        public TipoEquipamiento TipoEquipamiento { get; set; }
        public int Cantidad { get; set; }
    }
}

using Entidades.Enums;

namespace Entidades.Vistas
{
    public class EquipamientoSolicitado
    {
        public int IdSolicitud { get; set; }
        public TipoEquipamiento TipoEquipamiento { get; set; }
        public int CantidadSolicitada { get; set; }
        public int CantidadDisponible { get; set; }
    }
}



using Entidades.Enums;

namespace Entidades.Vistas
{
    public class CabeceraAceptarSolicitud
    {
        public int IdSolicitud { get; set; }
        public string Cliente { get; set; }
        public TipoEvento TipoEvento { get; set; }
        public DateTime FechaEvento { get; set; }
    }
}

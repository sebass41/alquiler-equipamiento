
using Entidades.Enums;

namespace Entidades.Vistas
{
    public class SolicitudLista
    {
        public int IdSolicitud { get; set; }
        public string Cliente { get; set; }
        public TipoEvento TipoEvento { get; set; }
        public DateTime FechaSolicitud { get; set; }
        public EstadoSolicitud Estado { get; set; }
        public DateTime FechaEvento { get; set; }
        public string Observaciones { get; set; }
    }
}

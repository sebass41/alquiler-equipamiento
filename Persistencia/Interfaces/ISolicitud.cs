using Entidades;
using Entidades.Vistas;

namespace Persistencia.Interfaces
{
    public interface ISolicitud
    {
        public List<SolicitudLista> ObtenerSolicitudes();
        public int AgregarSolicitud(Solicitud solicitud);
        public int AgregarEquipamientoASolicitud(DetalleSolicitud detalle);
    }
}

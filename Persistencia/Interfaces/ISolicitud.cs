using Entidades;

namespace Persistencia.Interfaces
{
    public interface ISolicitud
    {
        public List<Solicitud> ObtenerSolicitudes();
        public int AgregarSolicitud(Solicitud solicitud);
        public int AgregarEquipamientoASolicitud(DetalleSolicitud detalle);
    }
}

using Entidades;
using Entidades.Enums;
using Entidades.Vistas;
using Persistencia.DalDatabase;

namespace Gestores
{
    public class GestorSolicitud
    {
        private readonly SolicitudDb solicitudDb;
        public GestorSolicitud()
        {
            solicitudDb = new SolicitudDb();
        }
        public int AgregarSolicitud(Solicitud solicitud)
        {
            solicitud.Estado = EstadoSolicitud.PENDIENTE;
            return solicitudDb.AgregarSolicitud(solicitud);
        }
        public int AgregarEquipamientoASolicitud(DetalleSolicitud detalle)
        {
            return solicitudDb.AgregarEquipamientoASolicitud(detalle);
        }

        public List<SolicitudLista> ObtenerSolicitudes()
        {
            return solicitudDb.ObtenerSolicitudes();
        }
    }
}

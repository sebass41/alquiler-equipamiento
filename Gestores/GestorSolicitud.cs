using Entidades;
using Entidades.Enums;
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
        public int AgregarEquipamientoASolicitud(int idSolicitud, int idEquipamiento, int cantidad)
        {
            return solicitudDb.AgregarEquipamientoASolicitud(idSolicitud, idEquipamiento, cantidad);
        }
    }
}

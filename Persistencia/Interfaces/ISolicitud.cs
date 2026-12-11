using Entidades;
using Entidades.Enums;
using Entidades.Vistas;

namespace Persistencia.Interfaces
{
    public interface ISolicitud
    {
        public List<SolicitudLista> ObtenerSolicitudes();
        public int AgregarSolicitud(Solicitud solicitud);
        public int AgregarEquipamientoASolicitud(DetalleSolicitud detalle);
        public bool CambiarEstado(int idSolicitud, EstadoSolicitud estado);
        public CabeceraAceptarSolicitud ObtenerDatosCabecera(int idSolicitud);
    }
}
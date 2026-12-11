using Entidades;
using Entidades.Enums;
using Entidades.Vistas;
using Persistencia.DalDatabase;
using Persistencia.Interfaces;

namespace Gestores
{
    public class GestorSolicitud
    {
        private readonly ISolicitud _solicitudPersistencia;
        private readonly IEquipamientoCPersistencia _equipamientoCPersistencia;
        private readonly IEquipamientoIPersistencia _equipamientoIPersistencia;
        public GestorSolicitud()
        {
            _solicitudPersistencia = new SolicitudDb();
            _equipamientoCPersistencia = new EquipamientoCDb();
            _equipamientoIPersistencia = new EquipamientoIDb();
        }
        public int AgregarSolicitud(Solicitud solicitud)
        {
            solicitud.Estado = EstadoSolicitud.PENDIENTE;
            return _solicitudPersistencia.AgregarSolicitud(solicitud);
        }
        public int AgregarEquipamientoASolicitud(DetalleSolicitud detalle)
        {
            return _solicitudPersistencia.AgregarEquipamientoASolicitud(detalle);
        }

        public List<SolicitudLista> ObtenerSolicitudes()
        {
            return _solicitudPersistencia.ObtenerSolicitudes();
        }

        public bool CambiarEstado(int idSolicitud, EstadoSolicitud estado)
        {
            return _solicitudPersistencia.CambiarEstado(idSolicitud, estado);
        }
        public CabeceraAceptarSolicitud ObtenerDatosCabecera(int idSolicitud)
        {
            return _solicitudPersistencia.ObtenerDatosCabecera(idSolicitud);
        }

        public List<EquipamientoSolicitado> ObtenerEquipamientosSolicitados(int idSolicitud)
        {
            List<EquipamientoSolicitado> lista = new List<EquipamientoSolicitado>();

            lista.AddRange(_equipamientoCPersistencia.ObtenerEquipamientosSolicitados(idSolicitud));
            lista.AddRange(_equipamientoIPersistencia.ObtenerEquipamientosSolicitados(idSolicitud));

            return lista;
        }


    }
}

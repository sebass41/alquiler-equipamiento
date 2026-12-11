using Entidades;
using Entidades.Vistas;

namespace Persistencia.Interfaces
{
    public interface IEquipamientoIPersistencia
    {
        List<EquipamientoI> ObtenerEquipamientos();
        EquipamientoI ObtenerEquipamiento(int idEquipamiento);
        int AgregarEquipamiento(EquipamientoI equipamiento);
        bool ModificarEquipamiento(EquipamientoI equipamiento);
        bool EliminarEquipamiento(int idEquipamiento);
        bool AgregarADesposito(int idEquipamiento, int idDeposito);
        public List<EquipamientoIDisponible> ObtenerEquipamientosDisponibles(int idSolicitud);
        public List<EquipamientoSolicitado> ObtenerEquipamientosSolicitados(int idSolicitud);


    }
}
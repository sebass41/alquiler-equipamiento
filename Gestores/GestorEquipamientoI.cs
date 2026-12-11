using Entidades;
using Entidades.Enums;
using Entidades.Vistas;
using Persistencia.DalDatabase;
using Persistencia.Interfaces;

namespace Gestores
{
    public class GestorEquipamientoI
    {
        IEquipamientoIPersistencia? _persistenciaEquipamientosI;

        public GestorEquipamientoI()
        {
            _persistenciaEquipamientosI = new EquipamientoIDb();
        }
        public EquipamientoI AgregarEquipamientoI(EquipamientoI equipamiento)
        {
            //Validar datos de entrada
            if (equipamiento.Proveedor == 0)
            {
                throw new ArgumentException("El proveedor no puede estar vacío");
            }

            equipamiento.Estado = EstadoEquipamiento.DISPONIBLE;

            if (!equipamiento.IsValid())
                throw new ArgumentException("Los datos del usuario no son válidos.");

            equipamiento.Id = _persistenciaEquipamientosI?.AgregarEquipamiento(equipamiento) ?? 0;
            return equipamiento;
        }
        public List<EquipamientoI> ObtenerEquipamientosI()
        {
            return _persistenciaEquipamientosI.ObtenerEquipamientos();
        }
        public EquipamientoI ObtenerEquipamiento(int idEquipamientoI)
        {
            return _persistenciaEquipamientosI.ObtenerEquipamiento(idEquipamientoI);
        }

        public List<EquipamientoIDisponible> ObtenerEquipamientosDisponibles(int idSolicitud)
        {
            return _persistenciaEquipamientosI.ObtenerEquipamientosDisponibles(idSolicitud);
        }

    }
}

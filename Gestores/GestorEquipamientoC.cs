using Entidades;
using Entidades.Enums;
using Entidades.Vistas;
using Persistencia.DalDatabase;
using Persistencia.Interfaces;

namespace Gestores
{
    public class GestorEquipamientoC
    {
        IEquipamientoCPersistencia? _persistenciaEquipamientosC;
        
        public GestorEquipamientoC()
        {
            _persistenciaEquipamientosC = new EquipamientoCDb();
        }
        public EquipamientoC AgregarEquipamientoC(EquipamientoC equipamiento)
        {
            //Validar datos de entrada
            if (equipamiento.Proveedor == 0)
            {
                throw new ArgumentException("El proveedor no puede estar vacío");
            }
          
            equipamiento.Estado = EstadoEquipamiento.DISPONIBLE;

            if (!equipamiento.IsValid()) 
                throw new ArgumentException("Los datos del equipamiento no son válidos.");
          
            equipamiento.Id = _persistenciaEquipamientosC?.AgregarEquipamiento(equipamiento) ?? 0;
            return equipamiento;
        }

        public List<EquipamientoC> ObtenerEquipamientosC()
        {
            return _persistenciaEquipamientosC.ObtenerEquipamientos();
        }
        public EquipamientoC ObtenerEquipamiento(int idEquipamientoC)
        {
            return _persistenciaEquipamientosC.ObtenerEquipamiento(idEquipamientoC);
        }
        public List<EquipamientoCDisponible> ObtenerEquipamientosDisponibles(int idSolicitud)
        {
            return _persistenciaEquipamientosC.ObtenerEquipamientosDisponibles(idSolicitud);
        }

    }
}

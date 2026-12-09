using Entidades;
using Entidades.Enums;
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
        public EquipamientoC AgregarEquipamientoC(int id, TipoEquipamiento tipo, int proveedor, string estado, int stock)
        {
            //Validar datos de entrada
            if (proveedor == 0)
            {
                throw new ArgumentException("El proveedor no puede estar vacío");
            }
          
            if (string.IsNullOrEmpty(estado))
            {
                throw new ArgumentException("Debe especificar un estado");
            }
            EquipamientoC equipamiento = new(id, tipo, proveedor, estado, stock);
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
    }
}

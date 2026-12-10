using Entidades;

namespace Persistencia.Interfaces
{
    public interface IEquipamientoCPersistencia
    {
        List<EquipamientoC> ObtenerEquipamientos();
        EquipamientoC ObtenerEquipamiento(int idEquipamiento);
        int AgregarEquipamiento(EquipamientoC equipamiento);
        bool ModificarEquipamiento(EquipamientoC equipamiento);
        bool EliminarEquipamiento(int idEquipamiento);
        bool AgregarADesposito(int idEquipamiento, int idDeposito, int cantidad);
    }
}

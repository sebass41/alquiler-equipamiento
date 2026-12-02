using Entidades;

namespace Persistencia.Interfaces
{
    public interface IEquipamientoPersistencia
    {
        List<Entidades.Equipamiento> ObtenerEquipamientos();
        Entidades.Equipamiento ObtenerEquipamiento(int idEquipamiento);
        int AgregarEquipamiento(Entidades.Equipamiento equipamiento);
        bool ModificarEquipamiento(Entidades.Equipamiento equipamiento);
        bool EliminarEquipamiento(int idEquipamiento);
    }
}
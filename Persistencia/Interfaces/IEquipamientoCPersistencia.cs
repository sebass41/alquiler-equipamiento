using System;
using System.Collections.Generic;
using System.Text;

namespace Persistencia.Interfaces
{
    public interface IEquipamientoCPersistencia
    {
        List<Entidades.Equipamiento> ObtenerEquipamientos();
        Entidades.Equipamiento ObtenerEquipamiento(int idEquipamiento);
        int AgregarEquipamiento(Entidades.Equipamiento equipamiento);
        bool ModificarEquipamiento(Entidades.Equipamiento equipamiento);
        bool EliminarEquipamiento(int idEquipamiento);
    }
}

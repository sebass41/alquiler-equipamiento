using Persistencia.Interfaces;
using Entidades;
using Microsoft.Data.SqlClient;

namespace Persistencia.DalDatabase
{
    public class EquipamientoCDb : IEquipamientoCPersistencia
    {
        public List<Equipamiento> ObtenerEquipamientos()
        {
            throw new NotImplementedException();
        }
        public Equipamiento ObtenerEquipamiento(int idEquipamiento)
        {
            throw new NotImplementedException();
        }
        public int AgregarEquipamiento(Equipamiento equipamiento)
        {
            throw new NotImplementedException();
        }
        public bool ModificarEquipamiento(Equipamiento equipamiento)
        {
            throw new NotImplementedException();
        }
        public bool EliminarEquipamiento(int idEquipamiento)
        {
            throw new NotImplementedException();
        }

    }
}

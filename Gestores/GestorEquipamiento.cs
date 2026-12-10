using Entidades;
using Persistencia.DalDatabase;

namespace Gestores
{
    public class GestorEquipamiento
    {
        private EquipamientoDb _equipamientoDb;

        public GestorEquipamiento()
        {
            _equipamientoDb = new EquipamientoDb();
        }

        public List<Equipamiento> ObtenerEquipamientos()
        {
            return _equipamientoDb.ObtenerEquipamientos();
        }
    }
}

using Entidades;
using Persistencia.DalDatabase;
using Persistencia.Interfaces;

namespace Gestores
{
    public class GestorEquipamiento
    {
        private readonly IEquipamiento _equipamientoPersistencia;

        public GestorEquipamiento()
        {
            _equipamientoPersistencia = new EquipamientoDb();
        }

        public List<Equipamiento> ObtenerEquipamientos()
        {
            return _equipamientoPersistencia.ObtenerEquipamientos();
        }
    }
}

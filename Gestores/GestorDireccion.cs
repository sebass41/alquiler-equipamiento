using Entidades;
using Persistencia.DalDatabase;
using Persistencia.Interfaces;

namespace Gestores
{
    public class GestorDireccion
    {
        private readonly IDireccionPersistencia _direccionPersistencia;
        public GestorDireccion()
        {
            _direccionPersistencia = new DireccionDb();
        }
        public int RegistrarDireccion(Direccion direccion)
        {
            return _direccionPersistencia.RegistrarDireccion(direccion);
        }
    }
}

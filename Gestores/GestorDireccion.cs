using Entidades;
using Persistencia.DalDatabase;

namespace Gestores
{
    public class GestorDireccion
    {
        private DireccionDb direccionDb;
        public GestorDireccion()
        {
            direccionDb = new DireccionDb();
        }
        public int RegistrarDireccion(Direccion direccion)
        {
            return direccionDb.RegistrarDireccion(direccion);
        }
    }
}

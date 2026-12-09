using Entidades;
using Persistencia.DalDatabase;

namespace Gestores
{
    public class GestorProveedor
    {
        private ProveedorDb _proveedorDb;
        public GestorProveedor()
        {
            _proveedorDb = new ProveedorDb();
        }
        public List<Proveedor> ObtenerProveedores()
        {
            return _proveedorDb.ObtenerProveedores();
        }
    }
}

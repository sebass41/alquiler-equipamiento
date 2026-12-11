using Entidades;
using Persistencia.DalDatabase;
using Persistencia.Interfaces;

namespace Gestores
{
    public class GestorProveedor
    {
        private readonly IProveedorPersistencia _proveedorPersistencia;
        public GestorProveedor()
        {
            _proveedorPersistencia = new ProveedorDb();
        }
        public List<Proveedor> ObtenerProveedores()
        {
            return _proveedorPersistencia.ObtenerProveedores();
        }
    }
}

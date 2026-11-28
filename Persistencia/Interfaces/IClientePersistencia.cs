using Entidades;

namespace Persistencia.Interfaces
{
    public interface IClientePersistencia
    {
        public int AgregarCliente(Cliente cliente);
        public bool ModificarCliente(Cliente cliente);
        public bool EliminarCliente(int id);
        public Cliente ObtenerCliente(int id);
        public List<Cliente> ObtenerClientes();
    }
}

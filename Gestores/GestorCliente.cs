using Persistencia.Interfaces;
using Entidades;

namespace Gestores
{
    public class GestorCliente
    {
        private readonly IClientePersistencia? _persistenciaClientes;

        public GestorCliente()
        {
            _persistenciaClientes = new Persistencia.DalDatabase.ClienteDb();
        }

        public int AgregarCliente(Cliente cliente)
        {

            if (cliente.NroTarjeta is not null &&
                cliente.NroTarjeta.Length != 16
               )
            {
                throw new ArgumentException("El número de tarjeta debe tener 16 dígitosasos.");
            }

            var clientes = _persistenciaClientes.ObtenerClientes();
            int ultimoId = clientes.Any() ? clientes.Max(c => c.Id) : 0;
            cliente.Id = ultimoId + 1;

            return _persistenciaClientes.AgregarCliente(cliente);
        }

        public bool ModificarCliente(Cliente cliente)
        {
            return _persistenciaClientes.ModificarCliente(cliente);
        }

        public List<Cliente> ObtenerClientes()
        {
            return _persistenciaClientes.ObtenerClientes();
        }

        public Cliente ObtenerCliente(int idCliente)
        {
            return _persistenciaClientes.ObtenerCliente(idCliente);
        }
    }
}
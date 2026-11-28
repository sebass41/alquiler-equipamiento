using Persistencia.Interfaces;
using Entidades;

namespace Gestores
{
    public class GestorCliente
    {
        IClientePersistencia? _persistenciaClientes;

        public GestorCliente()
        {
            _persistenciaClientes = new Persistencia.DalDatabase.ClienteDb();
        }

        public int AgregarCliente(Cliente cliente)
        {
            if(cliente.NroTarjeta.ToString().Length != 16)
            {
                throw new ArgumentException("El número de tarjeta debe tener 16 dígitos.");
            }

            return _persistenciaClientes.AgregarCliente(cliente);
        }

        public List<Cliente> ObtenerClientes()
        {
            return _persistenciaClientes.ObtenerClientes();
        }
    }
}
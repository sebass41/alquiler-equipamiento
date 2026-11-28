using Entidades;
using Microsoft.Data.SqlClient;
using Persistencia.Interfaces;

namespace Persistencia.DalDatabase
{
    public class ClienteDb : IClientePersistencia
    {
        public int AgregarCliente(Cliente cliente)
        {
            SqlConnection connection = new SqlConnection(Constantes.CONEXION_BD);
            try
            {
                connection.Open();
                string query = "INSERT INTO Cliente (Nombre, Apellido, Telefono, Email, NroTarjeta, id_tipoCliente) " +
                    "VALUES (@Nombre, @Apellido, @Telefono, @Email, @NroTarjeta, @id_tipoCliente)";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@Nombre", cliente.Nombre);
                command.Parameters.AddWithValue("@Apellido", cliente.Apellido);
                command.Parameters.AddWithValue("@Telefono", cliente.Telefono);
                command.Parameters.AddWithValue("@Email", cliente.Email);
                command.Parameters.AddWithValue("@NroTarjeta", cliente.NroTarjeta);
                command.Parameters.AddWithValue("@id_tipoCliente", cliente.TipoCliente);
                command.ExecuteNonQuery();

                command.CommandText = "SELECT MAX(Id) FROM Cliente";
                int clienteId = Convert.ToInt32(command.ExecuteScalar());
                return clienteId;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al guardar el usuario: {ex.Message}");
                return 0;
            }
            finally
            {
                if (connection.State == System.Data.ConnectionState.Open)
                    connection.Close();
            }

        }
        public bool ModificarCliente(Cliente cliente)
        {
            throw new NotImplementedException();
        }
        public bool EliminarCliente(int id)
        {
            throw new NotImplementedException();
        }
        public Cliente ObtenerCliente(int id)
        {
            throw new NotImplementedException();
        }
        public List<Cliente> ObtenerClientes()
        {
            throw new NotImplementedException();
        }
    }
}

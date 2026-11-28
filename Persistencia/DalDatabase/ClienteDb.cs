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
                string query = "INSERT INTO Cliente (Id_cliente, Nombre, Apellido, Telefono, Email, NroTarjeta, id_tipoCliente) " +
                    "VALUES (@Id_cliente, @Nombre, @Apellido, @Telefono, @Email, @NroTarjeta, @id_tipoCliente)";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@Id_cliente", cliente.Id);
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
            SqlConnection connection = new SqlConnection(Constantes.CONEXION_BD);
            try
            {
                connection.Open();
                string query = "UPDATE Cliente SET Nombre = @Nombre, " +
                                    "Apellido = @Apellido, " +
                                    "Telefono = @Telefono, " +
                                    "Email = @Email, " +
                                    "NroTarjeta = @NroTarjeta, " +
                                    "id_tipoCliente = @id_tipoCliente " +
                                "WHERE Id_cliente = @Id_cliente";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@Id_cliente", cliente.Id);
                command.Parameters.AddWithValue("@Nombre", cliente.Nombre);
                command.Parameters.AddWithValue("@Apellido", cliente.Apellido);
                command.Parameters.AddWithValue("@Telefono", cliente.Telefono);
                command.Parameters.AddWithValue("@Email", cliente.Email);
                command.Parameters.AddWithValue("@NroTarjeta", cliente.NroTarjeta);
                command.Parameters.AddWithValue("@id_tipoCliente", cliente.TipoCliente);
                command.ExecuteNonQuery();

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al guardar el usuario: {ex.Message}");
                return false;
            }
            finally
            {
                if (connection.State == System.Data.ConnectionState.Open)
                    connection.Close();
            }
        }
        public bool EliminarCliente(int id)
        {
            throw new NotImplementedException();
        }
        public Cliente ObtenerCliente(int id)
        {
            SqlConnection connection = new SqlConnection(Constantes.CONEXION_BD);
            try
            {
                connection.Open();
                string query = "SELECT Id_cliente, Nombre, Apellido, Telefono, Email, NroTarjeta, id_tipoCliente " +
                                "FROM Cliente " +
                                "WHERE Id_cliente = @Id_cliente";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@Id_cliente", id);
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    Cliente cliente = new Cliente()
                    {
                        Id = reader.GetInt32(0),
                        Nombre = reader.GetString(1),
                        Apellido = reader.GetString(2),
                        Telefono = reader.GetString(3),
                        Email = reader.GetString(4),
                        NroTarjeta = Convert.ToInt64(reader[5]),
                        TipoCliente = (Entidades.Enums.TipoCliente)reader.GetInt32(6)
                    };
                    return cliente;
                }
                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener los usuarios: {ex.Message}");
                return null;
            }
            finally
            {
                if (connection.State == System.Data.ConnectionState.Open)
                    connection.Close();
            }
         }
        public List<Cliente> ObtenerClientes()
        {
            SqlConnection connection = new SqlConnection(Constantes.CONEXION_BD);
            try
            {
                List<Cliente> clientes = new List<Cliente>();
                connection.Open();
                string query = "SELECT Id_cliente, Nombre, Apellido, Telefono, Email, NroTarjeta, id_tipoCliente " +
                                "FROM Cliente";
                SqlCommand command = new SqlCommand(query, connection);
                SqlDataReader reader = command.ExecuteReader();
                while (reader.Read())
                {
                    Cliente cliente = new Cliente()
                    {
                        Id = reader.GetInt32(0),
                        Nombre = reader.GetString(1),
                        Apellido = reader.GetString(2),
                        Telefono = reader.GetString(3),
                        Email = reader.GetString(4),
                        NroTarjeta = reader.IsDBNull(5)
                            ? 0
                            : Convert.ToInt64(reader[5]),
                        TipoCliente = (Entidades.Enums.TipoCliente)reader.GetInt32(6)
                    };
                    clientes.Add(cliente);
                }
                return clientes;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener los usuarios: {ex.Message}");
                return null;
            }
            finally
            {
                if (connection.State == System.Data.ConnectionState.Open)
                    connection.Close();
            }
        }
    }
}

using Entidades;
using Microsoft.Data.SqlClient;
using Persistencia.Interfaces;

namespace Persistencia.DalDatabase
{
    internal class ClienteDb : IClientePersistencia
    {
        public int AgregarCliente(Cliente cliente)
        {
       /*     SqlConnection connection = new SqlConnection(Constantes.CONEXION_BD);
            try
            {
                connection.Open();
                string query = "INSERT INTO Cliente (Name, Email, Password) VALUES (@Name, @Email, @Password)";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@Name", usuario.Nombre);
                command.Parameters.AddWithValue("@Email", usuario.Email);
                command.Parameters.AddWithValue("@Password", usuario.Password);
                command.ExecuteNonQuery();
                //Retornar el ID del usuario creado.
                //Para ello, se puede ejecutar una consulta adicional para obtener el ID del último registro insertado.
                command.CommandText = "SELECT MAX(Id) FROM Usuario";
                int usuarioId = Convert.ToInt32(command.ExecuteScalar());
                return usuarioId;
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
       /*     SqlConnection connection = new SqlConnection(Constantes.CONEXION_BD);
            try
            {
                connection.Open();
                string query = "UPDATE Cliente SET Name = @Name, Email = @Email, Password = @Password WHERE Id = @Id";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@Name", usuario.Nombre);
                command.Parameters.AddWithValue("@Email", usuario.Email);
                command.Parameters.AddWithValue("@Password", usuario.Password);
                command.Parameters.AddWithValue("@Id", usuario.Id);
                command.ExecuteNonQuery();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al actualizar el usuario: {ex.Message}");
                return false;
            }
            finally
            {
                if (connection.State == System.Data.ConnectionState.Open)
                    connection.Close();
            }
        */  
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

        public bool ModificarCliente(Cliente cliente)
        {
            throw new NotImplementedException();
        }
    }
}

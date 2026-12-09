using Entidades;
using Microsoft.Data.SqlClient;
using Persistencia.Interfaces;

namespace Persistencia.DalDatabase
{
    public class UsuarioDb : IUsuarioPersistencia
    {
        public Usuario ObtenerUsuarioPorCorreo(string email)
        {
            SqlConnection connection = new SqlConnection(Constantes.CONEXION_BD);
            try
            {
                connection.Open();
                string query = "SELECT Nombre, Tipo_empleado, Contrasenia " +
                    "FROM USUARIO " +
                    "WHERE Correo = @Correo";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@Correo", email);

                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    return new Usuario
                    {
                        Nombre = reader["Nombre"].ToString(),
                        Correo = email,
                        Contrasena = reader["Contrasenia"].ToString(),
                        TipoUsuario = reader["Tipo_empleado"].ToString()
                    };
                }
                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al autenticar el usuario: {ex.Message}");
                return null;
            }
            finally
            {
                if (connection.State == System.Data.ConnectionState.Open)
                    connection.Close();
            }
        }

        public bool Login(string email, string contrasena)
        {
            SqlConnection connection = new SqlConnection(Constantes.CONEXION_BD);
            try
            {
                connection.Open();
                string query = "SELECT COUNT(*) FROM USUARIO WHERE Correo = @Correo AND Contrasenia = @Contrasenia";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@Correo", email);
                command.Parameters.AddWithValue("@Contrasenia", contrasena);
                int count = (int)command.ExecuteScalar();
                return count > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al autenticar el usuario: {ex.Message}");
                return false;
            }
            finally
            {
                if (connection.State == System.Data.ConnectionState.Open)
                    connection.Close();
            }
        }
    }
}

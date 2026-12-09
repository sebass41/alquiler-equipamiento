using Entidades;
using Microsoft.Data.SqlClient;
using Persistencia.Interfaces;

namespace Persistencia.DalDatabase
{
    internal class UsuarioDb : IUsuarioPersistencia
    {
        public Usuario ObtenerUsuario(Usuario usuario)
        {
            SqlConnection connection = new SqlConnection(Constantes.CONEXION_BD);
            try
            {
                connection.Open();
                string query = "SELECT Nombre, Tipo_empleado, Contrasenia " +
                    "FROM USUARIO " +
                    "WHERE Correo = @Correo";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@Correo", usuario.Correo);

                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    return new Usuario
                    {
                        Nombre = reader["Nombre"].ToString(),
                        Correo = usuario.Correo,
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
    }
}

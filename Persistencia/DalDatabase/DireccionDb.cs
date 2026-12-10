using Entidades;
using Microsoft.Data.SqlClient;
using Persistencia.Interfaces;

namespace Persistencia.DalDatabase
{
    public class DireccionDb : IDireccionPersistencia
    {
        public int RegistrarDireccion(Direccion direccion)
        {
            SqlConnection connection = new SqlConnection(Constantes.CONEXION_BD);
            try
            {
                connection.Open();
                string query = "INSERT INTO Direccion (Ciudad, Calle, Numero) " +
                               "VALUES (@Ciudad, @Calle, @Numero); " +
                               "SELECT SCOPE_IDENTITY();";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@Calle", direccion.Calle);
                command.Parameters.AddWithValue("@Numero", direccion.Numero);
                command.Parameters.AddWithValue("@Ciudad", direccion.Ciudad);
                int direccionId = Convert.ToInt32(command.ExecuteScalar());
                return direccionId;

            }
            catch (Exception ex)
            {
                throw new Exception($"Error al registrar la dirección: {ex.Message}");
            }
            finally
            {
                connection.Close();
            }
        }
    }
}

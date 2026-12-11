using Entidades;
using Microsoft.Data.SqlClient;
using Persistencia.Interfaces;

namespace Persistencia.DalDatabase
{
    public class DepositoDb : IDepositoPersistencia
    {
        public List<Deposito> ObtenerDepositos()
        {
            SqlConnection connection = new SqlConnection(Constantes.CONEXION_BD);
            try
            {
                List<Deposito> depositos = new List<Deposito>();
                connection.Open();
                string query = "SELECT Id_deposito, Nombre, Telefono " +
                                "FROM Deposito";
                SqlCommand command = new SqlCommand(query, connection);
                SqlDataReader reader = command.ExecuteReader();
                while (reader.Read())
                {
                    Deposito deposito = new Deposito()
                    {
                        Id = reader.GetInt32(0),
                        Nombre = reader.GetString(1),
                        Telefono = reader.GetString(2)
                    };
                    depositos.Add(deposito);
                }
                return depositos;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener los depósitos: {ex.Message}");
                return null;
            }
            finally
            {
                if (connection.State == System.Data.ConnectionState.Open)
                    connection.Close();
            }
        }
        public Deposito ObtenerDeposito(int idDeposito)
        {
            SqlConnection connection = new SqlConnection(Constantes.CONEXION_BD);
            try
            {
                connection.Open();
                string query = "SELECT Id_deposito, Nombre, Telefono" +
                                "FROM Deposito " +
                                "WHERE Id_deposito = @Id_deposito";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@Id_deposito", idDeposito);
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    Deposito deposito = new Deposito()
                    {
                        Id = reader.GetInt32(0),
                        Nombre = reader.GetString(1),
                        Telefono = reader.GetString(2)
                    };
                    return deposito;
                }
                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener el deposito: {ex.Message}");
                return null;
            }
            finally
            {
                if (connection.State == System.Data.ConnectionState.Open)
                    connection.Close();
            }
        }
        public int AgregarDeposito(Deposito deposito)
        {
            SqlConnection connection = new SqlConnection(Constantes.CONEXION_BD);
            try
            {
                connection.Open();
                string query = "INSERT INTO Deposito (Id_deposito, Nombre, Telefono) " +
                    "VALUES (@Id_deposito, @Nombre, @Telefono)";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@Id_deposito", deposito.Id);
                command.Parameters.AddWithValue("@Nombre", deposito.Nombre);
                command.Parameters.AddWithValue("@Telefono", deposito.Telefono ?? (object)DBNull.Value);
                command.ExecuteNonQuery();

                return deposito.Id;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al guardar el depósito: {ex.Message}");
                return 0;
            }
            finally
            {
                if (connection.State == System.Data.ConnectionState.Open)
                    connection.Close();
            }
        }
        public int ActualizarDeposito(Deposito deposito)
        {
            SqlConnection connection = new SqlConnection(Constantes.CONEXION_BD);
            try
            {
                connection.Open();
                string query = "UPDATE Deposito SET Nombre = @Nombre, " +
                                    "Telefono = @Telefono, " +
                                "WHERE Id_deposito = @Id_deposito";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@Id_deposito", deposito.Id);
                command.Parameters.AddWithValue("@Nombre", deposito.Nombre);
                command.Parameters.AddWithValue("@Telefono", deposito.Telefono ?? (object)DBNull.Value);
                int filasAfectadas = command.ExecuteNonQuery();

                return filasAfectadas > 0 ? deposito.Id : 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al actualizar el depósito: {ex.Message}");
                return 0;
            }
            finally
            {
                if (connection.State == System.Data.ConnectionState.Open)
                    connection.Close();
            }
        }
    }
}

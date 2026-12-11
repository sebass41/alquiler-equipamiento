using Entidades;
using Microsoft.Data.SqlClient;
using Persistencia.Interfaces;

namespace Persistencia.DalDatabase
{
    public class ContratacionDb : IContratacionPersistencia
    {
        public int CrearContratacion(Contratacion contratacion)
        {
            SqlConnection connection = new SqlConnection(Constantes.CONEXION_BD);

            try
            {
                connection.Open();
                string query = @"INSERT INTO CONTRATACION(Id_cliente, Id_pedido, Id_solicitud)
                                VALUES(@IdCliente, @IdPedido, @IdSolicitud)
                                SELECT SCOPE_IDENTITY();";
                SqlCommand command = new SqlCommand(query, connection);

                command.Parameters.AddWithValue("@IdCliente", contratacion.IdCliente);
                command.Parameters.AddWithValue("@IdPedido", contratacion.IdPedido);
                command.Parameters.AddWithValue("@IdSolicitud", contratacion.IdSolicitud);

                int contratacionId = Convert.ToInt32(command.ExecuteScalar());
                return contratacionId;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al crear la contratacion: {ex.Message}");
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

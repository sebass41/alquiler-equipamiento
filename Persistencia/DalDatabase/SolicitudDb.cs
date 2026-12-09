using Entidades;
using Entidades.Enums;
using Microsoft.Data.SqlClient;
using Persistencia.Interfaces;

namespace Persistencia.DalDatabase
{
    public class SolicitudDb : ISolicitud
    {
        public List<Solicitud> ObtenerSolicitudes()
        {
            throw new NotImplementedException();
        }

        public int AgregarSolicitud(Solicitud solicitud)
        {
            SqlConnection connection = new SqlConnection(Constantes.CONEXION_BD);

            try
            {
                connection.Open();
                string query = "INSERT INTO SOLICITUD (Id_cliente, Fecha_solicitud, Fecha_entrega, Estado) " +
                               "VALUES (@id_cliente, @fecha_solicitud, @fecha_entrega, @estado)";
                SqlCommand command = new SqlCommand(query, connection);

                command.Parameters.AddWithValue("@id_cliente", solicitud.IdCliente);
                command.Parameters.AddWithValue("@fecha_solicitud", solicitud.FechaSolicitud);
                command.Parameters.AddWithValue("@fecha_entrega", solicitud.FechaEntrega);
                command.Parameters.AddWithValue("@estado", solicitud.Estado.ToString());
                int rowsAffected = command.ExecuteNonQuery();
                return rowsAffected;

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al agregar la solicitud: {ex.Message}");
                return 0;
            }
            finally
            {
                if (connection.State == System.Data.ConnectionState.Open)
                    connection.Close();
            }
        }

        public int AgregarEquipamientoASolicitud(int idSolicitud, int idEquipamiento, int cantidad)
        {
            SqlConnection connection = new SqlConnection(Constantes.CONEXION_BD);
            try
            {
                connection.Open();
                string query = "INSERT INTO SOLICITUD_EQUIPAMIENTO (Id_solicitud, Id_equipamiento, Cantidad) " +
                               "VALUES (@id_solicitud, @id_equipamiento, @cantidad)";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@id_solicitud", idSolicitud);
                command.Parameters.AddWithValue("@id_equipamiento", idEquipamiento);
                command.Parameters.AddWithValue("@cantidad", cantidad);

                int rowsAffected = command.ExecuteNonQuery();
                return rowsAffected;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al agregar el equipamiento a la solicitud: {ex.Message}");
                return 0;
            }
        }
    }
}

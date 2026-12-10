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
                string query = "INSERT INTO SOLICITUD (Id_cliente, Id_evento, Fecha, Estado, Detalle) " +
                               "VALUES (@id_cliente, @id_evento, @fecha_solicitud, @estado, @detalle) "+
                                "SELECT SCOPE_IDENTITY();";
                SqlCommand command = new SqlCommand(query, connection);

                command.Parameters.AddWithValue("@id_cliente", solicitud.IdCliente);
                command.Parameters.AddWithValue("@id_evento", solicitud.IdEvento);
                command.Parameters.AddWithValue("@fecha_solicitud", solicitud.FechaSolicitud);
                command.Parameters.AddWithValue("@estado", solicitud.Estado.ToString());
                command.Parameters.AddWithValue("@detalle", solicitud.Observaciones ?? (object)DBNull.Value);
                
                int solicitudId = Convert.ToInt32(command.ExecuteScalar());
                return solicitudId;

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

        public int AgregarEquipamientoASolicitud(DetalleSolicitud detalle)
        {
            SqlConnection connection = new SqlConnection(Constantes.CONEXION_BD);
            try
            {
                connection.Open();
                string query = "INSERT INTO SOLICITUD_EQUIPAMIENTO (Id_solicitud, Id_equipamiento, Cantidad) " +
                               "VALUES (@id_solicitud, @id_equipamiento, @cantidad)";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@id_solicitud", detalle.IdSolicitud);
                command.Parameters.AddWithValue("@id_equipamiento", (int)detalle.TipoEquipamiento);
                command.Parameters.AddWithValue("@cantidad", detalle.Cantidad);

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

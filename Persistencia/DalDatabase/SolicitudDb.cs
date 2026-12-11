using Entidades;
using Entidades.Enums;
using Entidades.Vistas;
using Microsoft.Data.SqlClient;
using Persistencia.Interfaces;

namespace Persistencia.DalDatabase
{
    public class SolicitudDb : ISolicitud
    {
        public List<SolicitudLista> ObtenerSolicitudes()
        {
            SqlConnection connection = new SqlConnection(Constantes.CONEXION_BD);

            try
            {
                connection.Open();

                string query = @"SELECT
                            s.Id_Solicitud,
                            c.Nombre + ' ' + c.Apellido AS Cliente,
                            e.Id_tipoEvento AS Evento,
                            s.Fecha AS Fecha_solicitud,
                            s.Estado,
                            e.Fecha AS Fecha_evento,
                            s.Detalle
                        FROM Solicitud s
                        INNER JOIN Cliente c
                            ON s.Id_Cliente = c.Id_cliente
                        INNER JOIN Evento e
                            ON s.Id_evento = e.Id_evento;";

                SqlCommand command = new SqlCommand(query, connection);
                SqlDataReader reader = command.ExecuteReader();

                List<SolicitudLista> solicitudes = new List<SolicitudLista>();

                while (reader.Read())
                {
                    SolicitudLista solicitud = new SolicitudLista()
                    {
                        IdSolicitud = reader.GetInt32(0),
                        Cliente = reader.GetString(1),
                        TipoEvento = (TipoEvento)reader.GetInt32(2),
                        FechaSolicitud = reader.GetDateTime(3),
                        Estado = Enum.Parse<EstadoSolicitud>(reader.GetString(4)),
                        FechaEvento = reader.GetDateTime(5),
                        Observaciones = reader.IsDBNull(6)
                                            ? ""
                                            : reader.GetString(6)
                    };

                    solicitudes.Add(solicitud);
                }

                return solicitudes;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener las solicitudes: {ex.Message}");
                return new List<SolicitudLista>();
            }
            finally
            {
                if (connection.State == System.Data.ConnectionState.Open)
                    connection.Close();
            }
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

using Entidades;
using Microsoft.Data.SqlClient;
using Persistencia.Interfaces;

namespace Persistencia.DalDatabase
{
    public class EventoDb : IEventoPersistencia
    {
        public int RegistrarEvento(Evento evento)
        {
            SqlConnection connection = new SqlConnection(Constantes.CONEXION_BD);
            try
            {
                connection.Open();
                SqlCommand command = new SqlCommand("INSERT INTO Evento (Id_tipoEvento, Id_direccion, Fecha, Hora_inicio, Hora_fin) " +
                    "VALUES (@TipoEvento, @DireccionId, @Fecha, @HoraInicio, @HoraFin); SELECT SCOPE_IDENTITY();", connection);
                command.Parameters.AddWithValue("@TipoEvento", (int)evento.TipoEvento);
                command.Parameters.AddWithValue("@DireccionId", evento.DireccionId);
                command.Parameters.AddWithValue("@Fecha", evento.Fecha);
                command.Parameters.AddWithValue("@HoraInicio", evento.HoraInicio);
                command.Parameters.AddWithValue("@HoraFin", evento.HoraFin);
                int idEvento = Convert.ToInt32(command.ExecuteScalar());
                return idEvento;

            }
            catch (Exception ex)
            {
                throw new Exception($"Error al registrar el evento: {ex.Message}");
            }
            finally
            {
                connection.Close();
            }
        }
    }
}

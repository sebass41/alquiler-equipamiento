using Entidades.Enums;
namespace Entidades
{
    public class Solicitud
    {
        public int Id { get; set; }
        public int IdCliente { get; set; }
        public int IdEquipamiento { get; set; }
        public DateTime FechaSolicitud  { get; set; } = DateTime.Now;
        public DateTime FechaEntrega { get; set; }
        public EstadoSolicitud Estado { get; set; }
        public Solicitud(int id, int idCliente, int idEquipamiento, DateTime fechaSolicitud, DateTime fechaEntrega, EstadoSolicitud estado)
        {
            Id = id;
            IdCliente = idCliente;
            IdEquipamiento = idEquipamiento;
            FechaSolicitud = fechaSolicitud;
            FechaEntrega = fechaEntrega;
            Estado = estado;
        }
        public Solicitud(int idCliente, int idEquipamiento, DateTime fechaSolicitud, DateTime fechaEntrega, EstadoSolicitud estado)
        {
            IdCliente = idCliente;
            IdEquipamiento = idEquipamiento;
            FechaSolicitud = fechaSolicitud;
            FechaEntrega = fechaEntrega;
            Estado = estado;
        }
    }
}

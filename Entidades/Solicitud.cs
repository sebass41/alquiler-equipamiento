using Entidades.Enums;
namespace Entidades
{
    public class Solicitud
    {
        public int Id { get; set; }
        public int IdCliente { get; set; }
        public int IdEvento { get; set; }
        public DateTime FechaSolicitud  { get; set; } = DateTime.Now;
        public EstadoSolicitud Estado { get; set; }
        public string ? Observaciones { get; set; }

        public Solicitud(int id, int idCliente, int idEvento, DateTime fechaSolicitud, EstadoSolicitud estado, string? observaciones)
        {
            Id = id;
            IdCliente = idCliente;
            IdEvento = idEvento;
            FechaSolicitud = fechaSolicitud;
            Estado = estado;
            Observaciones = observaciones;
        }
        public Solicitud(int idCliente, int idEvento, DateTime fechaSolicitud, EstadoSolicitud estado, string? observaciones)
        {
            IdCliente = idCliente;
            IdEvento = idEvento;
            FechaSolicitud = fechaSolicitud;
            Estado = estado;
            Observaciones = observaciones;
        }

        public Solicitud(int idCliente, int idEvento, string? observaciones)
        {
            IdCliente = idCliente;
            IdEvento = idEvento;
            Observaciones = observaciones;
        }
    }
}

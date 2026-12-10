using Entidades.Enums;

namespace Entidades
{
	public class Evento
	{
		public int Id { get; set; }
		public TipoEvento TipoEvento { get; set; }
		public int DireccionId { get; set; }
        public DateTime Fecha { get; set; }
		public TimeSpan HoraInicio { get; set; }
		public TimeSpan HoraFin { get; set; }

		public Evento(int id, TipoEvento tipoEvento, int direccionId, DateTime fecha, TimeSpan horaInicio, TimeSpan horaFin)
		{
			Id = id;
			TipoEvento = tipoEvento;
			DireccionId = direccionId;
			Fecha = fecha;
			HoraInicio = horaInicio;
			HoraFin = horaFin;
		}

        public Evento( TipoEvento tipoEvento, int direccionId, DateTime fecha, TimeSpan horaInicio, TimeSpan horaFin)
        {
            TipoEvento = tipoEvento;
            DireccionId = direccionId;
            Fecha = fecha;
            HoraInicio = horaInicio;
            HoraFin = horaFin;
        }
    } 
}

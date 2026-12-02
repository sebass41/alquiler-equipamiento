using System;

namespace Entidades
{
	public class Evento
	{
		public int Id { get; set; }
		public int CantidadAsistentes { get; set; }
		public DateTime Fecha { get; set; }
		public int HoraInicio { get; set; }
		public int HoraFin { get; set; }

		public Evento(int id, int asistentes, DateTime fecha, int horaInicio, int horaFin)
		{
			Id = id;
			CantidadAsistentes = asistentes;
			Fecha = fecha;
			HoraInicio = horaInicio;
			HoraFin = horaFin;
		}
	} 
}

using System;

namespace Entidades
{
	public class Pedido
	{
		public int Id { get; set; }
		public string MetodoEntrega { get; set; }
		public string Comentarios { get; set; }
		public int Puntuacion { get; set; }
		public DateTime FechaInicio { get; set; }
		public DateTime FechaFin { get; set; }

		public Pedido(int id, string metodoEntrega, string comentarios, int puntuacion, DateTime fechaInicio, DateTime fechaFin)
		{
			Id = id;
			MetodoEntrega = metodoEntrega;
			Comentarios = comentarios;
			Puntuacion = puntuacion;
			FechaInicio = fechaInicio;
			FechaFin = fechaFin;
		}
	}
}

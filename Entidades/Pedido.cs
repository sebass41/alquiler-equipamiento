using System;

namespace Entidades
{
	public class Pedido
	{
		public int Id { get; set; }
		public int IdDireccion { get; set; }
		public string MetodoEntrega { get; set; }
		public DateTime FechaInicio { get; set; }
		public DateTime FechaFin { get; set; }
		public decimal MontoTotal { get; set; }

	}
}

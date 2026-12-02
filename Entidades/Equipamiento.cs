using System;
namespace Entidades {

	public class Equipamiento
	{
		public int Id { get; set; }
		public string Nombre { get; set; }

		public Equipamiento(int id, string nombre)
		{
			Id = id;
			Nombre = nombre;
		}

		public string VerEstado()
		{
			return "";
		}
	}
}

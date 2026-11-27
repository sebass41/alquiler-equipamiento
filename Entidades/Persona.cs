using System;

namespace Entidades
{

	public abstract class Persona
	{
		public int Id { get; set; }
		public string Nombre { get; set; }
		public string Apellido { get; set; }
		public required string Email { get; set; }
		public string Telefono { get; set; }

	}
}
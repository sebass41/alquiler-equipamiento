using Entidades.Enums;
using System;
namespace Entidades {

	public abstract class Equipamiento
	{
		public int Id { get; set; }
		public string Nombre { get; set; }
		public TipoEquipamiento Tipo { get; set; }


		public string VerEstado()
		{
			return "";
		}
	}
}

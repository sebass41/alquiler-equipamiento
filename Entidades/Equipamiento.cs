using Entidades.Enums;
using System;
namespace Entidades {

	public abstract class Equipamiento
	{
		public int Id { get; set; }
		public int Proveedor { get; set; }
		public TipoEquipamiento Tipo { get; set; }
		public string Estado { get; set; }


        public string VerEstado()
		{
			return "";
		}
	}
}

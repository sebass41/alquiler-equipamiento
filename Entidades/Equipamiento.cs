using Entidades.Enums;
using System;
using static System.Runtime.InteropServices.JavaScript.JSType;
namespace Entidades;

	public class Equipamiento
	{
		public int Id { get; set; }
        public TipoEquipamiento Tipo { get; set; }
        public string Proveedor { get; set; }
		public string Estado { get; set; }

        public Equipamiento(TipoEquipamiento tipo, string proveedor, string estado)
        {
            Tipo = tipo;
            Proveedor = proveedor;
            Estado = estado;
        }
    public bool IsValid()
        {
            if (string.IsNullOrEmpty(Proveedor))
                throw new ArgumentException("El proveedor no puede estar vacío");
            if (string.IsNullOrEmpty(Estado))
                throw new ArgumentException("Se debe especificar el estado");

            return true;
        }
        public string VerEstado()
		{
			return "";
		}
	}

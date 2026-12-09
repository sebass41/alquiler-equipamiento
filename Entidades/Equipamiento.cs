using Entidades.Enums;
using System;
using static System.Runtime.InteropServices.JavaScript.JSType;
namespace Entidades;

	public class Equipamiento
	{
		public int Id { get; set; }
        public TipoEquipamiento Tipo { get; set; }
        public int Proveedor { get; set; }
		public string Estado { get; set; }

        public Equipamiento(int id, TipoEquipamiento tipo, int proveedor, string estado)
        {
            Id = id;
            Tipo = tipo;
            Proveedor = proveedor;
            Estado = estado;
        }
    public bool IsValid()
        {
            if (Proveedor == 0)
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

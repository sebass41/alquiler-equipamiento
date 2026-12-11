using Entidades.Enums;
namespace Entidades
{
	public class Equipamiento
	{
		public int Id { get; set; }
        public int IdDeposito { get; set; }
        public TipoEquipamiento Tipo { get; set; }
        public int Proveedor { get; set; }
		public EstadoEquipamiento Estado { get; set; }

        public Equipamiento(int id, TipoEquipamiento tipo, int idDeposito, int proveedor, EstadoEquipamiento estado)
        {
            Id = id;
            IdDeposito = idDeposito;
            Tipo = tipo;
            Proveedor = proveedor;
            Estado = estado;
        }

        public Equipamiento(int id, TipoEquipamiento tipo, int proveedor, EstadoEquipamiento estado)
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

            return true;
        }
         public string VerEstado()
         {
	        return "";
		 }
	}



}


using System;

namespace Entidades
{
	public class Direccion
	{
		public int Id { get; set; }
		public string Ciudad { get; set; }
		public string Calle { get; set; }
		public string Numero { get; set; }

		public Direccion(int id, string ciudad, string calle, string numero)
		{
			Id = id;
			Ciudad = ciudad;
			Calle = calle;
			Numero = numero;	
		}

        public Direccion(string ciudad, string calle, string numero)
        {
            Ciudad = ciudad;
            Calle = calle;
            Numero = numero;
        }
    }
}

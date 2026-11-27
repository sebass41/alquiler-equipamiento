using System;

public abstract class Persona
{
	public int Id { get; set; }
	public string Nombre { get; set; }
	public string Apellido { get; set; }
    public required string Email { get; set; }
	public string Telefono { get; set; }

    public Persona(int id, string nombre, string apellido, string email, string telefono)
	{
		Id = id;
		Nombre = nombre;
		Apellido = apellido;
		Email = email;
		Telefono = telefono;
	}
}

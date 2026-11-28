using Entidades;
using Entidades.Enums;
using Gestores;

namespace ConsolaPruebas
{
    internal class Program
    {
        internal void MostrarClientes(List<Cliente> clientes)
        {
            foreach (Cliente cliente in clientes)
            {
                Console.WriteLine("-------------");
                Console.WriteLine($"Id: {cliente.Id}");
                Console.WriteLine($"Nombre: {cliente.Nombre}");
                Console.WriteLine($"Apellido: {cliente.Apellido}");
                Console.WriteLine($"Teléfono: {cliente.Telefono}");
                Console.WriteLine($"Email: {cliente.Email}");
                Console.WriteLine($"Tarjeta: {cliente.NroTarjeta}");
                Console.WriteLine($"Tipo: {cliente.TipoCliente}");
            }
        }

        static void Main(string[] args)
        {
            try
            {

                GestorCliente gestor = new();
                List<Cliente> clientes = gestor.ObtenerClientes();
                Cliente cliente = new Cliente
                {
                    Nombre = "Sebastian",
                    Apellido = "Perez",
                    Email = "sebastian2@email.com",
                    Telefono = "099123457",
                    TipoCliente = TipoCliente.PERSONAL
                };

                int idGenerado = gestor.AgregarCliente(cliente);

                Console.WriteLine($"Cliente agregado correctamente. ID: {idGenerado}");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error:");
                Console.WriteLine(ex.Message);
            }

            Console.WriteLine();
            Console.WriteLine("Presione una tecla para salir...");
            Console.ReadKey();
        }
    }
}
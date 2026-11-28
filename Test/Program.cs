using Entidades;
using Entidades.Enums;
using Gestores;

namespace ConsolaPruebas
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {

                GestorCliente gestor = new();
                List<Cliente> clientes = gestor.ObtenerClientes();
                //Cliente cliente = new Cliente
                //{
                //    Id = 1,
                //    Nombre = "Sebastian",
                //    Apellido = "Perez",
                //    Email = "sebastian@email.com",
                //    Telefono = "099123456",
                //    NroTarjeta = 1234567890123456,
                //    TipoCliente = TipoCliente.PERSONAL
                //};

                //int idGenerado = gestor.AgregarCliente(cliente);

                //Console.WriteLine($"Cliente agregado correctamente. ID: {idGenerado}");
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
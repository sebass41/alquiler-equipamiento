using Entidades;
using Entidades.config;
using Entidades.Enums;
using Gestores;
using Microsoft.Extensions.Configuration;

namespace ConsolaPruebas
{
    internal class Program
    {

        private static void MostrarClientes(List<Cliente> clientes)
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
            var configuration = new ConfigurationBuilder()
                .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();

            DbConfiguration.CadenaConexion = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Cadena de conexión no establecida");
            try
            {

                GestorCliente gestor = new();
                //Cliente cliente = gestor.ObtenerCliente(12);
                Cliente cliente = new Cliente
                {
                    Nombre = "Joseluis",
                    Apellido = "Pereira",
                    Email = "sjoses2@email.com",
                    Telefono = "099123458",
                    TipoCliente = TipoCliente.PERSONAL
                };
                int idCliente = gestor.AgregarCliente(cliente);
                bool idGenerado = gestor.ModificarCliente(cliente);

                Console.WriteLine($"Cliente agregado correctamente. Nombre: {idCliente}");
                MostrarClientes(gestor.ObtenerClientes());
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
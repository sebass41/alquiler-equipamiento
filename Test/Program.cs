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
            if(clientes != null && clientes.Count == 0)
            {
                Console.WriteLine("No se encontraron clientes.");
                return;
            }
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

        private static void MostrarEquipamientosI(List<EquipamientoI> equipamientos)
        {
            if(equipamientos != null && equipamientos.Count == 0)
            {
                Console.WriteLine("No se encontraron equipamientos individuales.");
                return;
            }   
            foreach (EquipamientoI equipamiento in equipamientos)
            {
                Console.WriteLine("-------------");
                Console.WriteLine($"Id: {equipamiento.Id}");
                Console.WriteLine($"Tipo: {equipamiento.Tipo}");
                Console.WriteLine($"Proveedor: {equipamiento.Proveedor}");
                Console.WriteLine($"Estado: {equipamiento.Estado}");
                Console.WriteLine($"Modelo: {equipamiento.Modelo}");
            }
        }

        private static void MostrarEquipamientosC(List<EquipamientoC> equipamientos)
        {
            if(equipamientos != null && equipamientos.Count == 0)
            {
                Console.WriteLine("No se encontraron equipamientos de consumo.");
                return;
            }
            foreach (EquipamientoC equipamiento in equipamientos)
            {
                Console.WriteLine("-------------");
                Console.WriteLine($"Id: {equipamiento.Id}");
                Console.WriteLine($"Tipo: {equipamiento.Tipo}");
                Console.WriteLine($"Proveedor: {equipamiento.Proveedor}");
                Console.WriteLine($"Estado: {equipamiento.Estado}");
                Console.WriteLine($"Stock: {equipamiento.Stock}");
            }
        }

        static void Main(string[] args)
        {
            var configuration = new ConfigurationBuilder()
                .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
                .AddJsonFile("appsettings.dev.json", optional: false, reloadOnChange: true)
                .Build();

            DbConfiguration.CadenaConexion = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Cadena de conexión no establecida");
            try
            {
                GestorEquipamientoC gestorE = new();
                List<EquipamientoC> equipamientos = gestorE.ObtenerEquipamientosC();
                MostrarEquipamientosC(equipamientos);
                GestorCliente gestor = new();
                //Cliente cliente = gestor.ObtenerCliente(12);
                //Cliente cliente = new Cliente
                //{
                //    Nombre = "Joseluis",
                //    Apellido = "Pereira",
                //    Email = "sjoses2@email.com",
                //    Telefono = "099123458",
                //    TipoCliente = TipoCliente.PERSONAL
                //};
                //int idCliente = gestor.AgregarCliente(cliente);
                //bool idGenerado = gestor.ModificarCliente(cliente);

                //Console.WriteLine($"Cliente agregado correctamente. Nombre: {idCliente}");
                //MostrarClientes(gestor.ObtenerClientes());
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
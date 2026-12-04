using Guid.Clientes;
using Microsoft.Extensions.Configuration;
using Entidades;
using Entidades.config;

namespace WinFormsApp1
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            var configuration = new ConfigurationBuilder()
                .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();

            DbConfiguration.CadenaConexion = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Cadena de conexión no establecida");

            ApplicationConfiguration.Initialize();
            Application.Run(new FrmIngresarCliente());
        }
    }
}
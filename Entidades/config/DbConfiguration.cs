namespace Entidades.config
{
    public static class DbConfiguration
    {
        private static string _cadenaConexion;

        public static string CadenaConexion
        {
            get => _cadenaConexion
                ?? throw new InvalidOperationException("Cadena de conexión no establecida");

            set => _cadenaConexion = value;
        }
    }
}

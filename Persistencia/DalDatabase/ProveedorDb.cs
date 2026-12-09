using Microsoft.Data.SqlClient;
using Persistencia.Interfaces;
using Entidades;

namespace Persistencia.DalDatabase
{
    public class ProveedorDb : IProveedorPersistencia
    {
        public List<Proveedor> ObtenerProveedores()
        {
            SqlConnection connection = new SqlConnection(Constantes.CONEXION_BD);
            try
            {
                connection.Open();
                SqlCommand command = new SqlCommand("SELECT Id_proveedor, Nombre, Telefono FROM PROVEEDOR", connection);
                SqlDataReader reader = command.ExecuteReader();
                List<Proveedor> proveedores = new List<Proveedor>();
                while (reader.Read())
                {
                    Proveedor proveedor = new Proveedor
                    {
                        Id = reader.GetInt32(0),
                        Nombre = reader.GetString(1),
                        Telefono = reader.GetString(2)
                    };
                    proveedores.Add(proveedor);
                }
                return proveedores;

            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener los proveedores: {ex.Message}");
            }
            finally
            {
                connection.Close();
            }
        }
    }
}
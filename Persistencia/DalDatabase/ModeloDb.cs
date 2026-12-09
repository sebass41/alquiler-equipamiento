using Entidades;
using Persistencia.Interfaces;
using Microsoft.Data.SqlClient;

namespace Persistencia.DalDatabase
{
    public class ModeloDb : IModeloPersistencia
    {
        public List<Modelo> ObtenerModelos()
        {
            SqlConnection connection = new SqlConnection(Constantes.CONEXION_BD);
            try
            {
                connection.Open();
                SqlCommand command = new SqlCommand("SELECT Id_modelo, Id_Marca, Nombre FROM MODELO", connection);
                SqlDataReader reader = command.ExecuteReader();
                List<Modelo> modelos = new List<Modelo>();
                while (reader.Read())
                {
                    Modelo modelo = new Modelo
                    {
                        Id = reader.GetInt32(0),
                        IdMarca = reader.GetInt32(1),
                        Nombre = reader.GetString(2)
                    };
                    modelos.Add(modelo);
                }
                return modelos;

            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener los modelos: {ex.Message}");
            }
            finally
            {
                connection.Close();
            }
        }
    }
}
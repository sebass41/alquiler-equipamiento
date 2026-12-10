using Entidades;
using Entidades.Enums;
using Microsoft.Data.SqlClient;
using Persistencia.Interfaces;

namespace Persistencia.DalDatabase
{
    public class EquipamientoDb : IEquipamiento
    {
        public List<Equipamiento> ObtenerEquipamientos()
        {
            SqlConnection connection = new SqlConnection(Constantes.CONEXION_BD);
            try
            {
                connection.Open();
                string query = "SELECT Id_equipamiento, Id_tipoEquipamiento, Id_proveedor, Estado, " +
                                "FROM EQUIPAMIENTO";

                SqlCommand command = new SqlCommand(query, connection);
                SqlDataReader reader = command.ExecuteReader();
                List<Equipamiento> equipamientos = new List<Equipamiento>();
                while (reader.Read())
                {
                    int Id = reader.GetInt32(0);
                    TipoEquipamiento Tipo = (TipoEquipamiento)reader.GetInt32(1);
                    int Proveedor = reader.GetInt32(2);
                    EstadoEquipamiento Estado = (EstadoEquipamiento)Enum.Parse(typeof(EstadoEquipamiento), reader.GetString(3));
               

                    Equipamiento equipamiento = new Equipamiento(Id, Tipo, Proveedor, Estado);
                    equipamientos.Add(equipamiento);
                }
                return equipamientos;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener los usuarios: {ex.Message}");
                return null;
            }
            finally
            {
                if (connection.State == System.Data.ConnectionState.Open)
                    connection.Close();
            }

        }
    }
}

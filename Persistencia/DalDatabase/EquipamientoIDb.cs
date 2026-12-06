using Entidades;
using Microsoft.Data.SqlClient;
using Persistencia.Interfaces;

namespace Persistencia.DalDatabase
{
    public class EquipamientoIDb : IEquipamientoIPersistencia
    {
        public List<Equipamiento> ObtenerEquipamientos()
        {
            throw new NotImplementedException();
        }
        public Equipamiento ObtenerEquipamiento(int idEquipamiento)
        {
            throw new NotImplementedException();
        }
        public int AgregarEquipamiento(Equipamiento equipamiento)
        {
            if (equipamiento is not EquipamientoI individual)
                return 0;
            try
            {
                SqlConnection connection = new SqlConnection(Constantes.CONEXION_BD);
            
                connection.Open();

                const string query = @"INSERT INTO Equipamiento (Tipo, Proveedor, Estado)
                               OUTPUT INSERTED.Id
                               VALUES (@Tipo, @Proveedor, @Estado)";
                using SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@Tipo", (int)individual.Tipo);
                command.Parameters.AddWithValue("@Proveedor", individual.Proveedor);
                command.Parameters.AddWithValue("@Estado", individual.Estado);

                return (int)command.ExecuteScalar();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al agregar el equipamiento: {ex.Message}");
                throw;
            }
        }
        public bool ModificarEquipamiento(Equipamiento equipamiento)
        {
            throw new NotImplementedException();
        }
        public bool EliminarEquipamiento(int idEquipamiento)
        {
            throw new NotImplementedException();
        }

    }
}

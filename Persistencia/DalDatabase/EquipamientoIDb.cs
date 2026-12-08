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

                string query = "INSERT INTO EQUIPAMIENTO (id_TipoEquipamiento, Id_proveedor, Estado) " +
                                "OUTPUT INSERTED.Id_equipamiento " + // hace que SQL Server devuelva el ID recién generado.
                                "VALUES (@id_tipoEquipamiento, @id_proveedor, @estado)";

                SqlTransaction transaction = connection.BeginTransaction();
                SqlCommand command = new SqlCommand(query, connection, transaction);
                command.Parameters.AddWithValue("@id_tipoEquipamiento", individual.Tipo);
                command.Parameters.AddWithValue("@id_proveedor", individual.Proveedor);
                command.Parameters.AddWithValue("@estado", individual.Estado);

                int idEquipamiento = (int)command.ExecuteScalar();


                command.ExecuteNonQuery();
                return 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al guardar el equipamiento: {ex.Message}");
                return 0;

            }
            finally
            {
                if (connection.State == System.Data.ConnectionState.Open)
                    connection.Close();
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

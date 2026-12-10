using Entidades;
using Entidades.Enums;
using Microsoft.Data.SqlClient;
using Persistencia.Interfaces;

namespace Persistencia.DalDatabase
{
    public class EquipamientoCDb : IEquipamientoCPersistencia
    {
        public List<EquipamientoC> ObtenerEquipamientos()
        {
            SqlConnection connection = new SqlConnection(Constantes.CONEXION_BD);
            try
            {
                connection.Open();
                string query = "SELECT e.Id_equipamiento, e.Id_tipoEquipamiento, e.Id_proveedor, e.Estado, ec.Stock " +
                                "FROM EQUIPAMIENTO e " +
                                "INNER JOIN EQUIPAMIENTO_C ec " +
                                    "ON ec.Id_equipamiento_C = e.Id_equipamiento";

                SqlCommand command = new SqlCommand(query, connection);
                SqlDataReader reader = command.ExecuteReader();
                List<EquipamientoC> equipamientos = new List<EquipamientoC>();
                while (reader.Read())
                {
                    int Id = reader.GetInt32(0);
                    TipoEquipamiento Tipo = (TipoEquipamiento)reader.GetInt32(1);
                    int Proveedor = reader.GetInt32(2);
                    EstadoEquipamiento Estado = (EstadoEquipamiento)Enum.Parse(typeof(EstadoEquipamiento), reader.GetString(3));
                    int Stock = reader.GetInt32(4);

                    EquipamientoC equipamiento = new EquipamientoC(Id, Tipo, Proveedor, Estado, Stock);
                    equipamientos.Add(equipamiento);
                }
                return equipamientos;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener los equipamientos: {ex.Message}");
                return null;
            }
            finally
            {
                if (connection.State == System.Data.ConnectionState.Open)
                    connection.Close();
            }

        }
        public EquipamientoC ObtenerEquipamiento(int idEquipamiento)
        {
            SqlConnection connection = new SqlConnection(Constantes.CONEXION_BD);
            try
            {
                connection.Open();
                string query = "SELECT e.Id_equipamiento, e.Id_tipoEquipamiento, e.Id_proveedor, e.Estado, ec.Stock " +
                               "FROM EQUIPAMIENTO e " +
                               "INNER JOIN EQUIPAMIENTO_C ec " +
                                   "ON ec.Id_equipamiento_C = e.Id_equipamiento " +
                               "WHERE e.Id_equipamiento = @id";

                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@id", idEquipamiento);
                SqlDataReader reader = command.ExecuteReader();

                EquipamientoC equipamiento = null;
                if (reader.Read())
                {
                    int Id = reader.GetInt32(0);
                    TipoEquipamiento Tipo = (TipoEquipamiento)reader.GetInt32(1);
                    int Proveedor = reader.GetInt32(2);
                    EstadoEquipamiento Estado = (EstadoEquipamiento)Enum.Parse(typeof(EstadoEquipamiento), reader.GetString(3));
                    int Stock = reader.GetInt32(4);

                    equipamiento = new EquipamientoC(Id, Tipo, Proveedor, Estado, Stock);
                }
                reader.Close();
                return equipamiento;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener el equipamiento: {ex.Message}");
                return null;
            }
            finally
            {
                if (connection.State == System.Data.ConnectionState.Open)
                    connection.Close();
            }
        }
        public int AgregarEquipamiento(EquipamientoC equipamiento)
        {
            throw new NotImplementedException();
        }
        public bool ModificarEquipamiento(EquipamientoC equipamiento)
        {
            throw new NotImplementedException();
        }
        public bool EliminarEquipamiento(int idEquipamiento)
        {
            throw new NotImplementedException();
        }

        public bool AgregarADesposito(int idEquipamiento, int idDeposito, int cantidad)
        {
            SqlConnection connection = new SqlConnection(Constantes.CONEXION_BD);
            try
            {
                connection.Open();
                string query = "INSERT INTO DEPOSITO_EQUIPAMIENTO (Id_deposito, Id_equipamiento, Cantidad) " +
                               "VALUES (@id_deposito, @id_equipamiento, @cantidad)";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@id_deposito", idDeposito);
                command.Parameters.AddWithValue("@id_equipamiento", idEquipamiento);
                command.Parameters.AddWithValue("@cantidad", cantidad);
                int rowsAffected = command.ExecuteNonQuery();
                return rowsAffected > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al agregar el equipamiento al depósito: {ex.Message}");
                return false;
            }
            finally
            {
                if (connection.State == System.Data.ConnectionState.Open)
                    connection.Close();
            }
        }
    }
}

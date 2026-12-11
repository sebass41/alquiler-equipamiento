using Entidades;
using Entidades.Enums;
using Entidades.Vistas;
using Microsoft.Data.SqlClient;
using Persistencia.Interfaces;
using System.Data;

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
        }
        public int AgregarEquipamiento(EquipamientoC equipamiento)
        {
            if (equipamiento is not EquipamientoC cantidad)
                return 0;
            SqlConnection connection = new SqlConnection(Constantes.CONEXION_BD);
            connection.Open();
            SqlTransaction transaction = connection.BeginTransaction();

            try
            {

                string query1 = "INSERT INTO EQUIPAMIENTO (Id_tipoEquipamiento, Id_proveedor, Estado) " +
                                "OUTPUT INSERTED.Id_equipamiento " + // hace que SQL Server devuelva el ID recién generado.
                                 "VALUES (@tipo, @proveedor, @estado); ";
                SqlCommand command1 = new SqlCommand(query1, connection, transaction);
                command1.Parameters.AddWithValue("@tipo", (int)equipamiento.Tipo);
                command1.Parameters.AddWithValue("@proveedor", equipamiento.Proveedor);
                command1.Parameters.AddWithValue("@estado", equipamiento.Estado.ToString());

                string query2 = "INSERT INTO EQUIPAMIENTO_C (Id_equipamiento_C, Stock) VALUES (@id, @stock)";
                SqlCommand command2 = new SqlCommand(query2, connection, transaction);
                command2.Parameters.AddWithValue("@id", equipamiento.Id);
                command2.Parameters.AddWithValue("@stock", equipamiento.Stock);
                command2.ExecuteNonQuery();

                transaction.Commit();
                return equipamiento.Id;
            }
            catch (Exception ex)
            {
                if (transaction != null) transaction.Rollback();
                Console.WriteLine($"Error al agregar el equipamiento: {ex.Message}");
                return 0;
            }
            finally
            {
                if (connection.State == System.Data.ConnectionState.Open)
                    connection.Close();
            }
        }
        public bool ModificarEquipamiento(EquipamientoC equipamiento)
        {
            SqlConnection connection = new SqlConnection(Constantes.CONEXION_BD);
            SqlTransaction transaction = null;
            try
            {
                connection.Open();
                transaction = connection.BeginTransaction();

                string query1 = "UPDATE EQUIPAMIENTO SET Id_tipoEquipamiento = @tipo, Id_proveedor = @proveedor, Estado = @estado " +
                        "WHERE Id_equipamiento = @id";
                SqlCommand command1 = new SqlCommand(query1, connection, transaction);
                command1.Parameters.AddWithValue("@tipo", (int)equipamiento.Tipo);
                command1.Parameters.AddWithValue("@proveedor", equipamiento.Proveedor);
                command1.Parameters.AddWithValue("@estado", equipamiento.Estado.ToString());
                command1.Parameters.AddWithValue("@id", equipamiento.Id);
                command1.ExecuteNonQuery();
                int filas1 = command1.ExecuteNonQuery();

                string query2 = "INSERT INTO EQUIPAMIENTO_C (Id_equipamiento_C, Stock) VALUES (@id, @stock)";
                SqlCommand command2 = new SqlCommand(query2, connection, transaction);
                command2.Parameters.AddWithValue("@id", equipamiento.Id);
                command2.Parameters.AddWithValue("@stock", equipamiento.Stock);
                command2.ExecuteNonQuery();
                int filas2 = command2.ExecuteNonQuery();

                transaction.Commit();
                return filas1 > 0 && filas2 > 0;
            }
            catch (Exception ex)
            {
                if (transaction != null) transaction.Rollback();
                Console.WriteLine($"Error al modificar el equipamiento: {ex.Message}");
                return false;
            }
            finally
            {
                if (connection.State == System.Data.ConnectionState.Open)
                    connection.Close();
            }
        }
    

        
        public bool EliminarEquipamiento(int idEquipamiento)
        {
            SqlConnection connection = new SqlConnection(Constantes.CONEXION_BD);
            SqlTransaction transaction = null;
            try
            {
                connection.Open();
                transaction = connection.BeginTransaction();

                string query1 = "DELETE FROM EQUIPAMIENTO_C WHERE Id_equipamiento_C = @id";
                SqlCommand command1 = new SqlCommand(query1, connection, transaction);
                command1.Parameters.AddWithValue("@id", idEquipamiento);
                command1.ExecuteNonQuery();

                string query2 = "DELETE FROM EQUIPAMIENTO WHERE Id_equipamiento = @id";
                SqlCommand command2 = new SqlCommand(query2, connection, transaction);
                command2.Parameters.AddWithValue("@id", idEquipamiento);
                int filas = command2.ExecuteNonQuery();

                transaction.Commit();
                return filas > 0;
            }
            catch (Exception ex)
            {
                if (transaction != null) transaction.Rollback();
                Console.WriteLine($"Error al eliminar el equipamiento: {ex.Message}");
                return false;
            }
            finally
            {
                if (connection.State == System.Data.ConnectionState.Open)
                    connection.Close();
            }
        }

        public List<EquipamientoCDisponible> ObtenerEquipamientosDisponibles(int idSolicitud)
        {
            SqlConnection connection = new SqlConnection(Constantes.CONEXION_BD);

            try
            {
                connection.Open();

                string query = @"SELECT E.Id_equipamiento, E.Id_tipoEquipamiento, EC.Stock
                                FROM EQUIPAMIENTO E
                                INNER JOIN EQUIPAMIENTO_C EC
                                    ON E.Id_equipamiento = EC.Id_equipamiento_C
                                INNER JOIN SOLICITUD_EQUIPAMIENTO SE
                                    ON E.Id_tipoEquipamiento = SE.Id_tipoEquipamiento
                                WHERE SE.Id_solicitud = @IdSolicitud
                                AND EC.Stock > 0;";

                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@IdSolicitud", idSolicitud);

                SqlDataReader reader = command.ExecuteReader();

                List<EquipamientoCDisponible> equipamientos = new();

                while (reader.Read())
                {
                    EquipamientoCDisponible equipamiento = new EquipamientoCDisponible()
                    {
                        IdEquipamiento = reader.GetInt32(0),
                        TipoEquipamiento = (TipoEquipamiento)reader.GetInt32(1),
                        Stock = reader.GetInt32(2)
                    };

                    equipamientos.Add(equipamiento);
                }

                return equipamientos;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener equipamientos disponibles: {ex.Message}");
                return new List<EquipamientoCDisponible>();
            }
            finally
            {
                if (connection.State == ConnectionState.Open)
                    connection.Close();
            }
        }

        public List<EquipamientoSolicitado> ObtenerEquipamientosSolicitados(int idSolicitud)
        {
            SqlConnection connection =
                new SqlConnection(Constantes.CONEXION_BD);

            try
            {
                connection.Open();

                string query = @"SELECT
                                    SE.Id_solicitud AS IdSolicitud,
                                    TE.Id_tipoEquipamiento AS IdTipoEquipamiento,
                                    TE.Nombre AS NombreTipoEquipamiento,
                                    SE.Cantidad AS CantidadSolicitada,
                                    (
                                        SELECT ISNULL(SUM(EC.Stock), 0)
                                        FROM EQUIPAMIENTO_C EC
                                        INNER JOIN EQUIPAMIENTO E
                                            ON EC.Id_equipamiento_C = E.Id_equipamiento
                                        WHERE E.Id_tipoEquipamiento = TE.Id_tipoEquipamiento
                                          AND E.Estado = 'DISPONIBLE'
                                    ) AS CantidadDisponible

                                FROM SOLICITUD_EQUIPAMIENTO SE
                                INNER JOIN TIPO_EQUIPAMIENTO TE
                                    ON SE.Id_equipamiento = TE.Id_tipoEquipamiento
                                WHERE SE.Id_solicitud = @IdSolicitud;";

                SqlCommand command =
                    new SqlCommand(query, connection);

                command.Parameters.AddWithValue(
                    "@IdSolicitud",
                    idSolicitud
                );

                SqlDataReader reader =
                    command.ExecuteReader();

                List<EquipamientoSolicitado> equipamientos =
                    new List<EquipamientoSolicitado>();

                while (reader.Read())
                {
                    EquipamientoSolicitado equipamiento =
                        new EquipamientoSolicitado()
                        {
                            IdSolicitud = reader.GetInt32(0),
                            TipoEquipamiento = (TipoEquipamiento)reader.GetInt32(1),
                            CantidadSolicitada = reader.GetInt32(3),
                            CantidadDisponible = reader.GetInt32(4)
                        };

                    equipamientos.Add(equipamiento);
                }

                return equipamientos;
            }
            catch (Exception ex)
            {
                Console.WriteLine(
                    $"Error al obtener los equipamientos solicitados: {ex.Message}"
                );

                return new List<EquipamientoSolicitado>();
            }
            finally
            {
                if (connection.State ==
                    System.Data.ConnectionState.Open)
                {
                    connection.Close();
                }
            }
        }

    }
}


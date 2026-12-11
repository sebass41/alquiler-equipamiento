using Entidades;
using Entidades.Enums;
using Entidades.Vistas;
using Microsoft.Data.SqlClient;
using Persistencia.Interfaces;
using System.Data;
using System.Reflection;

namespace Persistencia.DalDatabase
{
    public class EquipamientoIDb : IEquipamientoIPersistencia
    {
        public List<EquipamientoI> ObtenerEquipamientos()
        {
            SqlConnection connection = new SqlConnection(Constantes.CONEXION_BD);
            try
            {
                connection.Open();
                string query = "SELECT e.Id_equipamiento, e.Id_tipoEquipamiento, e.Id_proveedor, e.Estado, ei.Id_modelo " +
                                "FROM EQUIPAMIENTO e " +
                                "INNER JOIN EQUIPAMIENTO_I ei " +
                                    "ON ei.Id_equipamiento_I = e.Id_equipamiento";

                SqlCommand command = new SqlCommand(query, connection);
                SqlDataReader reader = command.ExecuteReader();
                List<EquipamientoI> equipamientos = new List<EquipamientoI>();
                while (reader.Read())
                {
                    int Id = reader.GetInt32(0);
                    TipoEquipamiento Tipo = (TipoEquipamiento)reader.GetInt32(1);
                    int Proveedor = reader.GetInt32(2);
                    EstadoEquipamiento Estado = (EstadoEquipamiento)Enum.Parse(typeof(EstadoEquipamiento), reader.GetString(3));
                    int Modelo = reader.GetInt32(4);

                    EquipamientoI equipamiento = new EquipamientoI(Id, Tipo, Proveedor, Estado, Modelo);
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
        public EquipamientoI ObtenerEquipamiento(int idEquipamiento)
        {
            throw new NotImplementedException();
        }
        public int AgregarEquipamiento(EquipamientoI equipamiento)
        {
            if (equipamiento is not EquipamientoI individual)
                return 0;
            SqlConnection connection = new SqlConnection(Constantes.CONEXION_BD);
            connection.Open();
            SqlTransaction transaction = connection.BeginTransaction();
            try
            {     

                string query = "INSERT INTO EQUIPAMIENTO (id_TipoEquipamiento, Id_proveedor, Estado) " +
                                "OUTPUT INSERTED.Id_equipamiento " + // hace que SQL Server devuelva el ID recién generado.
                                "VALUES (@id_tipoEquipamiento, @id_proveedor, @estado)";

                SqlCommand command = new SqlCommand(query, connection, transaction);
                command.Parameters.AddWithValue("@id_tipoEquipamiento", (int)individual.Tipo);
                command.Parameters.AddWithValue("@id_proveedor", individual.Proveedor);
                command.Parameters.AddWithValue("@estado", individual.Estado.ToString());

                int idEquipamiento = (int)command.ExecuteScalar();

                string queryEquipamientoI = "INSERT INTO EQUIPAMIENTO_I (Id_equipamiento_I, Id_modelo) " +
                                      "VALUES (@id_equipamiento_I, @id_modelo)";

                command = new SqlCommand(queryEquipamientoI, connection, transaction);
                command.Parameters.AddWithValue("@id_equipamiento_I", idEquipamiento);
                command.Parameters.AddWithValue("@id_modelo", individual.Modelo);

                command.ExecuteNonQuery();
                transaction.Commit();
                return idEquipamiento;
            }
            catch (Exception ex)
            {
                transaction?.Rollback();
                Console.WriteLine($"Error al guardar el equipamiento: {ex.Message}");
                return 0;

            }
            finally
            {
                if (connection.State == System.Data.ConnectionState.Open)
                    connection.Close();
            }

        }
        public bool ModificarEquipamiento(EquipamientoI equipamiento)
        {
            throw new NotImplementedException();
        }
        public bool EliminarEquipamiento(int idEquipamiento)
        {
            throw new NotImplementedException();
        }

        public bool AgregarADesposito(int idEquipamiento, int idDeposito)
        {
            SqlConnection connection = new SqlConnection(Constantes.CONEXION_BD);
            try
            {
                connection.Open();
                string query = "INSERT INTO DEPOSITO_EQUIPAMIENTO (Id_deposito, Id_equipamiento) " +
                               "VALUES (@id_deposito, @id_equipamiento)";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@id_deposito", idDeposito);
                command.Parameters.AddWithValue("@id_equipamiento", idEquipamiento);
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
        public List<EquipamientoIDisponible> ObtenerEquipamientosDisponibles(int idSolicitud)
        {
            SqlConnection connection = new SqlConnection(Constantes.CONEXION_BD);

            try
            {
                connection.Open();

                string query = @"SELECT E.Id_equipamiento, E.Id_tipoEquipamiento
                         FROM EQUIPAMIENTO E
                         INNER JOIN EQUIPAMIENTO_I EI
                             ON E.Id_equipamiento = EI.Id_equipamiento_I
                         INNER JOIN SOLICITUD_EQUIPAMIENTO SE
                             ON E.Id_tipoEquipamiento = SE.Id_tipoEquipamiento
                         WHERE SE.Id_solicitud = @IdSolicitud
                         AND E.Estado = 'DISPONIBLE'";

                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@IdSolicitud", idSolicitud);

                SqlDataReader reader = command.ExecuteReader();

                List<EquipamientoIDisponible> equipamientos = new();

                while (reader.Read())
                {
                    EquipamientoIDisponible equipamiento = new EquipamientoIDisponible()
                    {
                        IdEquipamiento = reader.GetInt32(0),
                        TipoEquipamiento = (TipoEquipamiento)reader.GetInt32(1)
                    };

                    equipamientos.Add(equipamiento);
                }

                return equipamientos;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener equipamientos disponibles: {ex.Message}");
                return new List<EquipamientoIDisponible>();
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
                                SELECT COUNT(*)
                                FROM EQUIPAMIENTO_I EI
                                INNER JOIN EQUIPAMIENTO E
                                    ON EI.Id_equipamiento_I = E.Id_equipamiento
                                WHERE E.Id_tipoEquipamiento = TE.Id_tipoEquipamiento
                                  AND E.Estado = 'DISPONIBLE'
                            ) AS CantidadDisponible
                        FROM SOLICITUD_EQUIPAMIENTO SE
                        INNER JOIN TIPO_EQUIPAMIENTO TE
                            ON SE.Id_equipamiento = TE.Id_tipoEquipamiento
                        WHERE SE.Id_solicitud = @IdSolicitud";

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

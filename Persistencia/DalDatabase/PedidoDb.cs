using Entidades;
using Microsoft.Data.SqlClient;
using Persistencia.DalDatabase;

using Persistencia.Interfaces;

namespace Persistencia.DalDatabase
{
    public class PedidoDb : IPedidoPersistencia
    {
        public int CrearPedido(Pedido pedido)
        {
            SqlConnection connection = new SqlConnection(Constantes.CONEXION_BD);

            try
            {
                connection.Open();
                string query = @"INSERT INTO PEDIDO (Id_direccion, Metodo_entrega, Fecha_desde, Fecha_hasta)
                                VALUES (@IdDireccion, @MetodoEntrega, @FechaDesde, @FechaHasta)
                                SELECT SCOPE_IDENTITY();";
                SqlCommand command = new SqlCommand(query, connection);

                command.Parameters.AddWithValue("@IdDireccion", pedido.IdDireccion);
                command.Parameters.AddWithValue("@MetodoEntrega", pedido.MetodoEntrega);
                command.Parameters.AddWithValue("@FechaDesde", pedido.FechaInicio);
                command.Parameters.AddWithValue("@FechaHasta", pedido.FechaFin);

                int pedidoId = Convert.ToInt32(command.ExecuteScalar());
                return pedidoId;

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al crear el pedido: {ex.Message}");
                return 0;
            }
            finally
            {
                if (connection.State == System.Data.ConnectionState.Open)
                    connection.Close();
            }

        }
    }
}

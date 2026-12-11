using Entidades;
using Persistencia.DalDatabase;
using Persistencia.Interfaces;

namespace Gestores
{
    public class GestorPedido
    {
        private readonly IPedidoPersistencia _pedidoPersistencia;
        public GestorPedido()
        {
            _pedidoPersistencia = new PedidoDb();
        }
        public int CrearPedido(Pedido pedido)
        {
            return _pedidoPersistencia.CrearPedido(pedido);
        }
    }
}

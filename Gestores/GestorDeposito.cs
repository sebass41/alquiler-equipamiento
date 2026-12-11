using Entidades;
using Persistencia.DalDatabase;
using Persistencia.Interfaces;

namespace Gestores
{
    internal class GestorDeposito
    {
        private readonly IDepositoPersistencia _depositoPersistencia;
        public GestorDeposito()
        {
            _depositoPersistencia = new DepositoDb();
        }
        public List<Deposito> ObtenerDepositos()
        {
            return _depositoPersistencia.ObtenerDepositos();
        }
    }
}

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
        public int AgregarDeposito(Deposito deposito)
        {
            if (deposito == null)
            {
                throw new ArgumentException("Debe indicar un deposito");
            }
            var depositos = _depositoPersistencia.ObtenerDepositos();
            int ultimoId = depositos.Any() ? depositos.Max(d => d.IdDeposito) : 0;
            deposito.IdDeposito = ultimoId + 1;

            return _depositoPersistencia.AgregarDeposito(deposito);
        }
    }
}

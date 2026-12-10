using Entidades;

namespace Persistencia.Interfaces
{
    public interface IDepositoPersistencia
    {
        List<Deposito> ObtenerDepositos();
        Deposito ObtenerDeposito(int idDeposito);
        int AgregarDeposito(Deposito deposito);
        int ActualizarDeposito(Deposito deposito);
    }
}

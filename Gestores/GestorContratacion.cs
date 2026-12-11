
using Entidades;
using Persistencia.DalDatabase;
using Persistencia.Interfaces;

namespace Gestores
{
    public class GestorContratacion
    {
        private readonly IContratacionPersistencia _contratacionPersistencia;
        public GestorContratacion()
        {
            _contratacionPersistencia = new ContratacionDb();
        }

        public int CrearContratacion(Contratacion contratacion)
        {
            return _contratacionPersistencia.CrearContratacion(contratacion);
        }
    }
}

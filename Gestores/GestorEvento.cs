using Entidades;
using Entidades.Enums;
using Persistencia.DalDatabase;
namespace Gestores
{
    public class GestorEvento
    {
        private EventoDb _eventoPersistencia;
        public GestorEvento()
        {
            _eventoPersistencia = new EventoDb();
        }
        public int RegistrarEvento(Evento evento)
        {
            return _eventoPersistencia.RegistrarEvento(evento);
        }
    }
}

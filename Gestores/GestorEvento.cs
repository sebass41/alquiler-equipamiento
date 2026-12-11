using Entidades;
using Entidades.Enums;
using Persistencia.DalDatabase;
using Persistencia.Interfaces;
namespace Gestores
{
    public class GestorEvento
    {
        private readonly IEventoPersistencia _eventoPersistencia;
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

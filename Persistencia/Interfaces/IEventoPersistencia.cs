using Entidades;

namespace Persistencia.Interfaces
{
    public interface IEventoPersistencia
    {
        int RegistrarEvento(Evento evento);
    }
}

using Entidades;
using Entidades.Enums;

namespace Persistencia.Interfaces
{
    public interface IUsuarioPersistencia
    {
        public Usuario ObtenerUsuarioPorCorreo(string Email);
    }
}

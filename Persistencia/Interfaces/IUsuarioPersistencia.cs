using Entidades;
using Entidades.Enums;

namespace Persistencia.Interfaces
{
    internal interface IUsuarioPersistencia
    {
        public Usuario ObtenerUsuario(string Email);
    }
}

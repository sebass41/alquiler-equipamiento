using Persistencia.Interfaces;
using Persistencia.DalDatabase;
using Entidades;

namespace Gestores
{
    public class GestorUsuario
    {
        private readonly IUsuarioPersistencia? _usuarioPersistencia;

        public GestorUsuario()
        {
            _usuarioPersistencia = new UsuarioDb();
        }

        public Usuario Login(string email, string contrasena)
        {
            if (string.IsNullOrEmpty(email))
                throw new ArgumentException("El correo no puede estar vacío.");
            if (string.IsNullOrEmpty(contrasena))
                throw new ArgumentException("La contraseña no puede estar vacía.");

            var usuario = _usuarioPersistencia.ObtenerUsuarioPorCorreo(email);
            if (usuario is null)
                throw new InvalidOperationException("No se pudo encontrar su usuario. Por favor verifique los datos.");

            try
            {
                if(usuario.Contrasena != contrasena)
                    throw new InvalidOperationException("Contraseña incorrecta. Por favor verifique los datos.");

                return usuario;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Error al autenticar el usuario: {ex.Message}");
            }
        }

        private bool ValidarContrasenia(string contrasenia)
        {
            return false;
        }
    }
}

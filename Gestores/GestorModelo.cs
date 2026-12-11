using Entidades;
using Persistencia.DalDatabase;
using Persistencia.Interfaces;

namespace Gestores
{
    public class GestorModelo
    {
        private readonly IModeloPersistencia _modeloPersistencia;
        public GestorModelo()
        {
            _modeloPersistencia = new ModeloDb();
        }
        public List<Modelo> ObtenerModelos()
        {
            return _modeloPersistencia.ObtenerModelos();
        }   
    }
}

using Entidades;
using Persistencia.DalDatabase;

namespace Gestores
{
    public class GestorModelo
    {
        private ModeloDb _modeloDb;
        public GestorModelo()
        {
            _modeloDb = new ModeloDb();
        }
        public List<Modelo> ObtenerModelos()
        {
            return _modeloDb.ObtenerModelos();
        }   
    }
}

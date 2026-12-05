using Entidades;
using Microsoft.Data.SqlClient;
using Persistencia.Interfaces;

namespace Persistencia.DalDatabase
{
    public class EquipamientoIDb : IEquipamientoIPersistencia
    {
        public List<Equipamiento> ObtenerEquipamientos()
        {
            throw new NotImplementedException();
        }
        public Equipamiento ObtenerEquipamiento(int idEquipamiento)
        {
            throw new NotImplementedException();
        }
        public int AgregarEquipamiento(Equipamiento equipamiento)
        {
            if (equipamiento is not EquipamientoI individual)
                return 0;

            SqlConnection connection = new SqlConnection(Constantes.CONEXION_BD);

            try
            {
                connection.Open();

                string query = "INSERT INTO";
            }
            catch (Exception ex)
            {

            }
        }
        public bool ModificarEquipamiento(Equipamiento equipamiento)
        {
            throw new NotImplementedException();
        }
        public bool EliminarEquipamiento(int idEquipamiento)
        {
            throw new NotImplementedException();
        }

    }
}

using Entidades;
using Entidades.Enums;
using Persistencia.DalDatabase;
using Persistencia.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Gestores
{
    public class GestorEquipamientoI
    {
        IEquipamientoIPersistencia? _persistenciaEquipamientosI;

        public GestorEquipamientoI()
        {
            _persistenciaEquipamientosI = new EquipamientoIDb();
        }
        public EquipamientoI AgregarEquipamientoI(int id, TipoEquipamiento tipo, int proveedor, string estado, int modelo)
        {
            //Validar datos de entrada
            if (proveedor == 0)
            {
                throw new ArgumentException("El proveedor no puede estar vacío");
            }

            if (string.IsNullOrEmpty(estado))
            {
                throw new ArgumentException("Debe especificar un estado");
            }
            EquipamientoI equipamiento = new(id, tipo, proveedor, estado, modelo);
            if (!equipamiento.IsValid())
                throw new ArgumentException("Los datos del usuario no son válidos.");

            equipamiento.Id = _persistenciaEquipamientosI?.AgregarEquipamiento(equipamiento) ?? 0;
            return equipamiento;
        }
        public List<EquipamientoI> ObtenerEquipamientosI()
        {
            return _persistenciaEquipamientosI.ObtenerEquipamientos();
        }
        public EquipamientoI ObtenerEquipamiento(int idEquipamientoI)
        {
            return _persistenciaEquipamientosI.ObtenerEquipamiento(idEquipamientoI);
        }

    }
}

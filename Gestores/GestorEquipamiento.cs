using Entidades;
using Entidades.Enums;
using Persistencia.DalDatabase;
using Persistencia.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Gestores
{
    public class GestorEquipamiento
    {
        IEquipamientoCPersistencia? _persistenciaEquipamientosC;
        IEquipamientoIPersistencia? _persistenciaEquipamientosI;
        
        public GestorEquipamiento()
        {
            _persistenciaEquipamientosC = new Persistencia.DalDatabase.EquipamientoCDb();
            _persistenciaEquipamientosI = new Persistencia.DalDatabase.EquipamientoIDb();
        }
        public Equipamiento AgregarEquipamiento(TipoEquipamiento tipo, string proveedor, string estado)
        {
            //Validar datos de entrada
            if (string.IsNullOrEmpty(proveedor))
            {
                throw new ArgumentException("El proveedor no puede estar vacío");
            }
          
            if (string.IsNullOrEmpty(estado))
            {
                throw new ArgumentException("Debe especificar un estado");
            }
            Equipamiento equipamiento = new(tipo, proveedor, estado);
            if (!equipamiento.IsValid()) 
                throw new ArgumentException("Los datos del usuario no son válidos.");
          
            equipamiento.Id = _persistenciaEquipamientosC?.AgregarEquipamiento(equipamiento) ?? 0;
            return equipamiento;
        }
        public List<Entidades.Equipamiento> ObtenerEquipamientos()
        {
            return _persistenciaEquipamientosC.ObtenerEquipamientos();
            return _persistenciaEquipamientosI.ObtenerEquipamientos();
        }
        public Equipamiento ObtenerEquipamiento(int idEquipamientoC)
        {
            return _persistenciaEquipamientosC.ObtenerEquipamiento(idEquipamientoC);
            return _persistenciaEquipamientosI.ObtenerEquipamiento(idEquipamientoC);
        }
    }
}

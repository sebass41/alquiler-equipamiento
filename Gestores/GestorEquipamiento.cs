using Persistencia.Interfaces;
using Entidades;
using System;
using System.Collections.Generic;
using System.Text;

namespace Gestores
{
    public class GestorEquipamiento
    {
        IEquipamientoCPersistencia? _persistenciaEquipamientosC;
        IEquipamientoIPersistencia? _persistenciaEquipamientosI;
        
        public GestorEquipamiento()
        {
            _persistenciaEquipamientosC = new Persistencia.DalDataBase.EquipamientoCDb();
            _persistenciaEquipamientosI = new Persistencia.DalDataBase.EquipamientoCDb();
        }
        public Equipamiento AgregarEquipamiento(string proveedor, string estado)
        {
            //Validar datos de entrada
            if (string.IsNullOrEmpty(proveedor))
                throw new ArgumentException("El proveedor no puede estar vacío");
            if (string.IsNullOrEmpty(estado))
                throw new ArgumentException("Debe seleccionar una opción para el estado");

            //Ingresar equipamiento y devolverlo
            var equipamientosC = _persistenciaEquipamientosC?.ObtenerEquipamientos();
            var equipamientosI = _persistenciaEquipamientosI?.ObtenerEquipamientos();
        }
    }
}

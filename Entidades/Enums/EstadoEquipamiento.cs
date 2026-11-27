using System;
using System.Collections.Generic;
using System.Text;

namespace Entidades.Enums
{
    public enum EstadoEquipamiento
    {
        Disponible = 1,
        Reservado, 
        EnMantenimiento, 
        EnPreparacion,
        Alquilado,
        FueraDeServicio

    }
}

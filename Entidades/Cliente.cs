using Entidades.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Entidades
{
    public class Cliente : Persona
    {
        public int NroTarjeta { get; set; }
        public TipoCliente TipoCliente { get; set; }
    }
}

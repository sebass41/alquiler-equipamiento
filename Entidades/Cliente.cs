using Entidades.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Entidades
{
    public class Cliente : Persona
    {
        public string NroTarjeta { get; set; }
        public required TipoCliente TipoCliente { get; set; }
    }
}

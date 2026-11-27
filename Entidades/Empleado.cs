using System;
using System.Collections.Generic;
using System.Text;

namespace Entidades
{
    public class Empleado : Persona
    {
        public required string Password { get; set; }

        public Empleado(string password)
        {
            Password = password;
        }
        public string ConsultarDatos()
        {
            return "";
        }
        public string CambiarEmail()
        {
            return "";
        }
    }
}

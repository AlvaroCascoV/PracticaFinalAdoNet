using PracticaFinalAdoNet.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace PracticaFinalAdoNet.Models
{
    public class Empleado
    {
        public int IdEmpleado { get; set; }
        public string Apellido { get; set; }
        public string Oficio { get; set; }
        public int Salario { get; set; }

    }
}
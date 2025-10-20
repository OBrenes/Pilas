using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp1
{
    public class Personas
    {
            public string Nombre { get; set; }
            public string Apellido { get; set; }
            public string Cargo { get; set; }
            public decimal Salario { get; set; }

            public string NombreCompleto => $"{Nombre} {Apellido}";
        

        // Pila para almacenar las personas
        Stack<Persona> pilaPersonas = new Stack<Persona>();
    }
}

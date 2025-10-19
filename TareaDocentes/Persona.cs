using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TareaDocentes
{
    public class Persona
    {
        public string Nombre { get; set; }
        public string Tipo { get; set; }

        public Persona(string nombre)
        {
            Nombre = nombre;
        }

        public void MostrarDatos()
        {
            Console.WriteLine($"Nombre: {Nombre}");
        }
    }
}

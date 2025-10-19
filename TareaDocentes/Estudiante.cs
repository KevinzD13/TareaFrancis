using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TareaDocentes
{
    public class Estudiante : Persona
    {
      
        public int Calificacion { get; set; }

        public Estudiante(string nombre, int calificacion) : base(nombre)
        {
            Calificacion = calificacion;
        }

        public void MostrarDatos()
        {
         Console.WriteLine($"Estudiante: {Nombre}, Calificación: {Calificacion}");
        }



    }
}

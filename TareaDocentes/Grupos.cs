using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TareaDocentes
{
    public class Grupo
    {
        public string NombreS { get; set; }
        public List<Estudiante> Estudiantes { get; set; }

        public Grupo(string nombreS)
        {
            NombreS = nombreS;
            Estudiantes = new List<Estudiante>();
        }

        public void AgregarEstudiantes(Estudiante estudiantes)
        {
            Estudiantes.Add(estudiantes);
        }

        public void MostrarDatos()
        {
            Console.WriteLine($"Grupo: {NombreS}");
            foreach (var e in Estudiantes)
            {
                e.MostrarDatos();
            }
        }

        public double PorcentajeAprobados()
        {
            if (Estudiantes.Count == 0) return 0;
            {
                int aprobados = Estudiantes.Count(e => e.Calificacion >= 70);
                return (aprobados * 100.00) / Estudiantes.Count;
            }

        }
    }
}

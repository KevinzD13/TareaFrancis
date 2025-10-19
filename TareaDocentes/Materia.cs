using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;

namespace TareaDocentes
{
    public class Materia
    {
        public string NombreA { get; set; }
        public bool Modalidad { get; set; }
        public List<Grupo> Grupos{ get; set; }

        public Materia(string nombreA, bool modalidad)
        {
            NombreA = nombreA;
            Modalidad = modalidad;
            Grupos = new List<Grupo>();
        }

        public void AgregarGrupo(Grupo grupo)
        {
            Grupos.Add(grupo);
        }

        public void MostrarDatos()
        {
            Console.WriteLine($"- {NombreA} modalidad: {(Modalidad ? "Virtual" : "Presencial")}");
            foreach (var grupo in Grupos)
            {
                grupo.MostrarDatos();
            }

        }

      


    }
}

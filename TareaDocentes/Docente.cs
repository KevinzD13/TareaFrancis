namespace TareaDocentes
{
    public class Docente : Persona
    {
        

        public List<Materia> Materias { get; set; }

        public Docente(string nombre) : base(nombre)
        {
            Materias = new List<Materia>();
        }

        public void AgregarMateria(Materia materia)
        {
            Materias.Add(materia);
        }

        public void MostrarDatos()
        {
            Console.WriteLine($"Docente: {Nombre}");
            Console.WriteLine("Materias:\n");

            foreach (var materia in Materias)
            {
                materia.MostrarDatos();
            }
            
        }
    }
}

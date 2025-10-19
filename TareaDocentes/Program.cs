using System;
namespace TareaDocentes
{
    public class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Ingrese el nombre del docente: ");
            string nombreDocente = Console.ReadLine()!;
            Docente docente = new Docente(nombreDocente);

            bool continuar = true;

            while (continuar)
            {
                Console.WriteLine("\n--- Menú ---");
                Console.WriteLine("1. Agregar materia");
                Console.WriteLine("2. Agregar grupo a materia");
                Console.WriteLine("3. Agregar estudiante a grupo");
                Console.WriteLine("4. Mostrar listado de calificaciones");
                Console.WriteLine("5. Mostrar porcentaje de aprobados por grupo");
                Console.WriteLine("6. Salir");

                Console.Write("Seleccione una opción: ");
                string opcion = Console.ReadLine()!;

                switch (opcion)
                {
                    case "1": 
                        Console.Write("Nombre de la materia: ");
                        string nombreMateria = Console.ReadLine()!;
                        Console.Write("Modalidad (1-Presencial, 2-Virtual): ");
                        bool modalidad = Console.ReadLine() == "2";
                        docente.Materias.Add(new Materia(nombreMateria, modalidad));
                        Console.WriteLine("Materia agregada.");
                        break;

                    case "2": 
                        if (docente.Materias.Count == 0)
                        {
                            Console.WriteLine("Primero debe agregar una materia.");
                            break;
                        }

                        Console.WriteLine("Seleccione la materia:");
                        for (int i = 0; i < docente.Materias.Count; i++)
                            Console.WriteLine($"{i + 1}. {docente.Materias[i].NombreA}");

                        int index = int.Parse(Console.ReadLine()!) - 1;
                        Console.Write("Nombre del grupo: ");
                        string nombreGrupo = Console.ReadLine()!;
                        docente.Materias[index].AgregarGrupo(new Grupo(nombreGrupo));
                        Console.WriteLine("Grupo agregado.");
                        break;
                        
                    case "3": 
                        if (docente.Materias.Count == 0)
                        {
                            Console.WriteLine("Primero debe agregar una materia.");
                            break;
                        }

                        Console.WriteLine("Seleccione la materia:");
                        for (int i = 0; i < docente.Materias.Count; i++)
                            Console.WriteLine($"{i + 1}. {docente.Materias[i].NombreA}");
                        index = int.Parse(Console.ReadLine()!) - 1;

                        if (docente.Materias[index].Grupos.Count == 0)
                        {
                            Console.WriteLine("Primero debe agregar un grupo.");
                            break;
                        }

                        Console.WriteLine("Seleccione el grupo:");
                        for (int i = 0; i < docente.Materias[index].Grupos.Count; i++)
                            Console.WriteLine($"{i + 1}. {docente.Materias[index].Grupos[i].NombreS}");
                        int Index2 = int.Parse(Console.ReadLine()!) - 1;

                        Console.Write("Nombre del estudiante: ");
                        string nombreEst = Console.ReadLine()!;
                        Console.Write("Calificación del estudiante: ");
                        int calificacion = int.Parse(Console.ReadLine()!);

                        docente.Materias[index].Grupos[Index2].AgregarEstudiantes(new Estudiante(nombreEst, calificacion));
                        Console.WriteLine("Estudiante agregado.");
                        break;

                    case "4": 
                        docente.MostrarDatos();
                        break;

                    case "5": 
                        foreach (var materia in docente.Materias)
                        {
                            Console.WriteLine($"\nMateria: {materia.NombreA}");
                            foreach (var grupo in materia.Grupos)
                            {
                                double porcentaje = grupo.PorcentajeAprobados();
                                Console.WriteLine($"Grupo {grupo.NombreS}: {porcentaje}% aprobados");
                            }
                        }
                        break;

                    case "6":
                        continuar = false;
                        Console.WriteLine("Saliendo...");
                        break;

                    default:
                        Console.WriteLine("Opción inválida.");
                        break;
                }
            }
        }
    }
}

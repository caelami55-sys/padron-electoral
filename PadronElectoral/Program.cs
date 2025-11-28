using System;
using System.Collections.Generic;

namespace RegistroPersonas
{
    // Clase Persona
    class Persona
    {
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string Dni { get; set; }
        public string PartidoPolitico { get; set; }

        public override string ToString()
        {
            return $"{Nombre} {Apellido} - DNI: {Dni} - Partido: {PartidoPolitico}";
        }
    }

    class Program
    {
        static List<Persona> personas = new List<Persona>();

        static void Main(string[] args)
        {
            bool salir = false;

            while (!salir)
            {
                Console.Clear();
                Console.WriteLine("=== MENÚ PRINCIPAL ===");
                Console.WriteLine("1. Cargar Persona");
                Console.WriteLine("2. Ver Lista de Personas");
                Console.WriteLine("3. Salir");
                Console.Write("Seleccione una opción: ");
                string opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1":
                        CargarPersona();
                        break;
                    case "2":
                        VerLista();
                        break;
                    case "3":
                        salir = true;
                        break;
                    default:
                        Console.WriteLine("Opción inválida, presione una tecla para continuar...");
                        Console.ReadKey();
                        break;
                }
            }
        }

        static void CargarPersona()
        {
            Console.Clear();
            Persona p = new Persona();

            Console.Write("Ingrese el nombre: ");
            p.Nombre = Console.ReadLine();

            Console.Write("Ingrese el apellido: ");
            p.Apellido = Console.ReadLine();

            Console.Write("Ingrese el DNI: ");
            p.Dni = Console.ReadLine();

            Console.Write("Ingrese el partido político: ");
            p.PartidoPolitico = Console.ReadLine();

            personas.Add(p);

            Console.WriteLine("\nPersona cargada exitosamente!");
            Console.WriteLine("Presione una tecla para volver al menú...");
            Console.ReadKey();
        }

        static void VerLista()
        {
            Console.Clear();
            Console.WriteLine("=== LISTA DE PERSONAS ===\n");

            if (personas.Count == 0)
            {
                Console.WriteLine("No hay personas cargadas.");
            }
            else
            {
                foreach (var p in personas)
                {
                    Console.WriteLine(p.ToString());
                }
            }

            Console.WriteLine("\nPresione una tecla para volver al menú...");
            Console.ReadKey();
        }
    }
}
using System;
using System.Collections.Generic;

namespace GestionEstudiantesSimple
{
    class Program
    {
        // Lista para almacenar todos los estudiantes
        static List<Estudiante> estudiantes = new List<Estudiante>();
        
        // Variable para llevar el control del ID (se incrementa automáticamente)
        static int siguienteID = 1;

        // Clase Estudiante (definida dentro del mismo archivo)
        class Estudiante
        {
            public int ID { get; set; }
            public string Nombres { get; set; }
            public string Apellidos { get; set; }
            public string Direccion { get; set; }
            public string Telefono1 { get; set; }
            public string Telefono2 { get; set; }
            public string Telefono3 { get; set; }

            // Constructor
            public Estudiante(int id, string nombres, string apellidos, string direccion, 
                            string telefono1, string telefono2, string telefono3)
            {
                ID = id;
                Nombres = nombres;
                Apellidos = apellidos;
                Direccion = direccion;
                Telefono1 = telefono1;
                Telefono2 = telefono2;
                Telefono3 = telefono3;
            }

            // Método para mostrar la información del estudiante
            public void Mostrar()
            {
                Console.WriteLine("\n══════════════════════════════════════");
                Console.WriteLine($"ID: {ID}");
                Console.WriteLine($"Nombres: {Nombres}");
                Console.WriteLine($"Apellidos: {Apellidos}");
                Console.WriteLine($"Dirección: {Direccion}");
                Console.WriteLine($"Teléfono 1: {Telefono1}");
                Console.WriteLine($"Teléfono 2: {Telefono2}");
                Console.WriteLine($"Teléfono 3: {Telefono3}");
                Console.WriteLine("══════════════════════════════════════\n");
            }
        }

        static void Main(string[] args)
        {
            Console.WriteLine("BIENVENIDO AL SISTEMA DE GESTIÓN DE ESTUDIANTES");
            Console.WriteLine("===============================================\n");

            bool continuar = true;

            while (continuar)
            {
                MostrarMenu();
                string opcion = Console.ReadLine() ??"";

                switch (opcion)
                {
                    case "1":
                        AgregarEstudiante();
                        break;
                    case "2":
                        MostrarEstudiantes();
                        break;
                    case "3":
                        BuscarEstudiante();
                        break;
                    case "4":
                        Console.WriteLine("\n¡Gracias por usar el sistema!");
                        continuar = false;
                        break;
                    default:
                        Console.WriteLine("\nOpción no válida. Intente de nuevo.");
                        break;
                }

                if (continuar)
                {
                    Console.WriteLine("\nPresione Enter para continuar...");
                    Console.ReadLine();
                }
            }
        }

        static void MostrarMenu()
        {
            Console.Clear();
            Console.WriteLine("MENÚ PRINCIPAL");
            Console.WriteLine("==============");
            Console.WriteLine("1. Agregar nuevo estudiante");
            Console.WriteLine("2. Ver todos los estudiantes");
            Console.WriteLine("3. Buscar estudiante por ID");
            Console.WriteLine("4. Salir");
            Console.Write("\nSeleccione una opción (1-4): ");
        }

        static void AgregarEstudiante()
        {
            Console.Clear();
            Console.WriteLine("AGREGAR NUEVO ESTUDIANTE");
            Console.WriteLine("========================\n");

            try
            {
                // Solicitar datos del estudiante
                Console.Write("Ingrese los nombres: ");
                string nombres = Console.ReadLine() ??"";

                Console.Write("Ingrese los apellidos: ");
                string apellidos = Console.ReadLine() ??"";

                Console.Write("Ingrese la dirección: ");
                string direccion = Console.ReadLine() ??"";

                Console.WriteLine("\nIngrese los números de teléfono (puede dejar en blanco):");
                
                Console.Write("Teléfono 1: ");
                string telefono1 = Console.ReadLine() ??"";
                
                Console.Write("Teléfono 2: ");
                string telefono2 = Console.ReadLine() ??"";
                
                Console.Write("Teléfono 3: ");
                string telefono3 = Console.ReadLine() ??"";

                // Crear el nuevo estudiante
                Estudiante nuevoEstudiante = new Estudiante(
                    siguienteID, 
                    nombres, 
                    apellidos, 
                    direccion, 
                    telefono1, 
                    telefono2, 
                    telefono3
                );

                // Agregar a la lista
                estudiantes.Add(nuevoEstudiante);

                Console.WriteLine($"\n✓ Estudiante agregado exitosamente con ID: {siguienteID}");
                
                // Incrementar el ID para el próximo estudiante
                siguienteID++;
            }
            catch (Exception error)
            {
                Console.WriteLine($"\n✗ Error al agregar estudiante: {error.Message}");
            }
        }

        static void MostrarEstudiantes()
        {
            Console.Clear();
            Console.WriteLine("LISTA DE ESTUDIANTES");
            Console.WriteLine("====================\n");

            if (estudiantes.Count == 0)
            {
                Console.WriteLine("No hay estudiantes registrados.");
            }
            else
            {
                Console.WriteLine($"Total de estudiantes: {estudiantes.Count}\n");

                foreach (Estudiante estudiante in estudiantes)
                {
                    estudiante.Mostrar();
                }
            }
        }

        static void BuscarEstudiante()
        {
            Console.Clear();
            Console.WriteLine("BUSCAR ESTUDIANTE");
            Console.WriteLine("=================\n");

            if (estudiantes.Count == 0)
            {
                Console.WriteLine("No hay estudiantes registrados.");
                return;
            }

            try
            {
                Console.Write("Ingrese el ID del estudiante a buscar: ");
                int idBuscado = Convert.ToInt32(Console.ReadLine());

                bool encontrado = false;

                foreach (Estudiante estudiante in estudiantes)
                {
                    if (estudiante.ID == idBuscado)
                    {
                        Console.WriteLine("\nESTUDIANTE ENCONTRADO:");
                        estudiante.Mostrar();
                        encontrado = true;
                        break;
                    }
                }

                if (!encontrado)
                {
                    Console.WriteLine($"\nNo se encontró ningún estudiante con ID: {idBuscado}");
                }
            }
            catch (FormatException)
            {
                Console.WriteLine("\nError: Debe ingresar un número válido para el ID.");
            }
            catch (Exception error)
            {
                Console.WriteLine($"\nError inesperado: {error.Message}");
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;

namespace EjerciciosPOO
{
    // ========== EJERCICIO 1 ==========
    public class GestionAsignaturas
    {
        private List<string> asignaturas;
        
        public GestionAsignaturas()
        {
            asignaturas = new List<string>();
        }
        
        public void AgregarAsignaturas(List<string> listaAsignaturas)
        {
            asignaturas.AddRange(listaAsignaturas);
        }
        
        public void MostrarAsignaturas()
        {
            Console.WriteLine("\n=== LISTA DE ASIGNATURAS ===");
            foreach (var asignatura in asignaturas)
            {
                Console.WriteLine($"- {asignatura}");
            }
        }
    }
    
    // ========== EJERCICIO 2 ==========
    public class LoteriaPrimitiva
    {
        private List<int> numerosGanadores;
        
        public LoteriaPrimitiva()
        {
            numerosGanadores = new List<int>();
        }
        
        public void SolicitarNumeros()
        {
            Console.WriteLine("\n=== LOTERÍA PRIMITIVA ===");
            Console.WriteLine("Introduce los 6 números ganadores (1-49):");
            
            for (int i = 1; i <= 6; i++)
            {
                bool numeroValido = false;
                while (!numeroValido)
                {
                    Console.Write($"Número {i}: ");
                    if (int.TryParse(Console.ReadLine(), out int numero))
                    {
                        if (numero >= 1 && numero <= 49)
                        {
                            if (!numerosGanadores.Contains(numero))
                            {
                                numerosGanadores.Add(numero);
                                numeroValido = true;
                            }
                            else
                            {
                                Console.WriteLine("¡Número repetido! Introduce un número diferente.");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Número inválido. Debe estar entre 1 y 49.");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Por favor, introduce un número válido.");
                    }
                }
            }
        }
        
        public void MostrarNumerosOrdenados()
        {
            // Ordenar de menor a mayor
            numerosGanadores.Sort();
            
            Console.WriteLine("\n=== NÚMEROS GANADORES ORDENADOS ===");
            Console.WriteLine(string.Join(", ", numerosGanadores));
        }
    }
    
    // ========== EJERCICIO 3 ==========
    public class NumerosInversos
    {
        private List<int> numeros;
        
        public NumerosInversos()
        {
            numeros = new List<int>();
        }
        
        public void GenerarNumeros()
        {
            for (int i = 1; i <= 10; i++)
            {
                numeros.Add(i);
            }
        }
        
        public void MostrarEnOrdenInverso()
        {
            Console.WriteLine("\n=== NÚMEROS EN ORDEN INVERSO ===");
            
            // Crear una copia invertida de la lista
            List<int> numerosInvertidos = new List<int>(numeros);
            numerosInvertidos.Reverse();
            
            Console.WriteLine(string.Join(", ", numerosInvertidos));
        }
        
        // Versión alternativa usando LINQ
        public void MostrarEnOrdenInversoLINQ()
        {
            Console.WriteLine("\n=== NÚMEROS EN ORDEN INVERSO (LINQ) ===");
            var numerosInvertidos = numeros.AsEnumerable().Reverse();
            Console.WriteLine(string.Join(", ", numerosInvertidos));
        }
    }
    
    // ========== EJERCICIO 4 ==========
    public class AbecedarioManipulador
    {
        private List<char> abecedario;
        
        public AbecedarioManipulador()
        {
            abecedario = new List<char>();
        }
        
        public void GenerarAbecedario()
        {
            // Generar letras de la 'a' a la 'z'
            for (char letra = 'a'; letra <= 'z'; letra++)
            {
                abecedario.Add(letra);
            }
        }
        
        public void EliminarMultiplosDeTres()
        {
            // Nota: Consideramos posiciones empezando en 1 (no 0)
            // Debemos eliminar desde el final hacia el principio para evitar problemas con índices
            
            for (int i = abecedario.Count - 1; i >= 0; i--)
            {
                // Posición humana (comenzando en 1)
                int posicion = i + 1;
                
                if (posicion % 3 == 0)
                {
                    abecedario.RemoveAt(i);
                }
            }
        }
        
        public void MostrarAbecedario(string titulo)
        {
            Console.WriteLine($"\n=== {titulo} ===");
            Console.WriteLine($"Abecedario ({abecedario.Count} letras):");
            
            // Mostrar en grupos de 5 letras para mejor visualización
            for (int i = 0; i < abecedario.Count; i++)
            {
                Console.Write($"{abecedario[i]} ");
                if ((i + 1) % 5 == 0)
                {
                    Console.WriteLine();
                }
            }
            
            if (abecedario.Count % 5 != 0)
            {
                Console.WriteLine();
            }
            
            // Mostrar también como string
            Console.WriteLine($"Como string: {string.Join("", abecedario)}");
        }
    }
    
    // ========== EJERCICIO 5 ==========
    public class ContadorVocales
    {
        private Dictionary<char, int> conteoVocales;
        
        public ContadorVocales()
        {
            // Inicializar el diccionario con las 5 vocales
            conteoVocales = new Dictionary<char, int>
            {
                { 'a', 0 },
                { 'e', 0 },
                { 'i', 0 },
                { 'o', 0 },
                { 'u', 0 }
            };
        }
        
        public void ContarVocalesEnPalabra(string palabra)
        {
            // Reiniciar conteo
            foreach (var vocal in conteoVocales.Keys.ToList())
            {
                conteoVocales[vocal] = 0;
            }
            
            // Contar vocales (considerando minúsculas)
            string palabraMinusculas = palabra.ToLower();
            
            foreach (char letra in palabraMinusculas)
            {
                if (conteoVocales.ContainsKey(letra))
                {
                    conteoVocales[letra]++;
                }
            }
        }
        
        public void MostrarConteoVocales(string palabra)
        {
            Console.WriteLine($"\n=== CONTEO DE VOCALES EN '{palabra.ToUpper()}' ===");
            
            int totalVocales = 0;
            foreach (var vocal in conteoVocales)
            {
                Console.WriteLine($"Vocal '{vocal.Key}': {vocal.Value} veces");
                totalVocales += vocal.Value;
            }
            
            Console.WriteLine($"\nTotal de vocales: {totalVocales}");
            
            // Mostrar resultado gráfico
            Console.WriteLine("\nRepresentación gráfica:");
            foreach (var vocal in conteoVocales)
            {
                Console.Write($"{vocal.Key}: ");
                Console.WriteLine(new string('█', vocal.Value));
            }
        }
    }
    
    // ========== PROGRAMA PRINCIPAL ==========
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("PROGRAMA DE EJERCICIOS CON LISTAS - C# POO");
            Console.WriteLine("===========================================\n");
            
            // EJERCICIO 1
            Console.WriteLine("EJERCICIO 1: Lista de Asignaturas");
            GestionAsignaturas asignaturas = new GestionAsignaturas();
            asignaturas.AgregarAsignaturas(new List<string>
            {
                "Matemáticas",
                "Física",
                "Química",
                "Historia",
                "Lengua"
            });
            asignaturas.MostrarAsignaturas();
            
            // EJERCICIO 2
            Console.WriteLine("\n\nEJERCICIO 2: Lotería Primitiva");
            LoteriaPrimitiva loteria = new LoteriaPrimitiva();
            loteria.SolicitarNumeros();
            loteria.MostrarNumerosOrdenados();
            
            // EJERCICIO 3
            Console.WriteLine("\n\nEJERCICIO 3: Números en Orden Inverso");
            NumerosInversos numerosInversos = new NumerosInversos();
            numerosInversos.GenerarNumeros();
            numerosInversos.MostrarEnOrdenInverso();
            
            // EJERCICIO 4
            Console.WriteLine("\n\nEJERCICIO 4: Abecedario sin Múltiplos de 3");
            AbecedarioManipulador abecedario = new AbecedarioManipulador();
            abecedario.GenerarAbecedario();
            abecedario.MostrarAbecedario("ABECEDARIO ORIGINAL");
            abecedario.EliminarMultiplosDeTres();
            abecedario.MostrarAbecedario("ABECEDARIO SIN POSICIONES MÚLTIPLOS DE 3");
            
            // EJERCICIO 5
            Console.WriteLine("\n\nEJERCICIO 5: Contador de Vocales");
            
            // Solicitar palabra al usuario
            Console.Write("Introduce una palabra: ");
            string palabra = Console.ReadLine()!;
            
            while (string.IsNullOrWhiteSpace(palabra))
            {
                Console.Write("Por favor, introduce una palabra válida: ");
                palabra = Console.ReadLine()!;
            }
            
            ContadorVocales contador = new ContadorVocales();
            contador.ContarVocalesEnPalabra(palabra);
            contador.MostrarConteoVocales(palabra);
            
            Console.WriteLine("\n\n=== PROGRAMA FINALIZADO ===");
            Console.WriteLine("Presiona cualquier tecla para salir...");
            Console.ReadKey();
        }
    }
}
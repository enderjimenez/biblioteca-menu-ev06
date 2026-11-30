using System;

namespace BibliotecaMenuEv06
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Sistema de Gestión de Biblioteca - Estructura base lista");
            Pause();
        }

        static int ReadMenuOption(int min, int max)
        {
            while (true)
            {
                Console.Write($"\nSeleccione una opción ({min}-{max}): ");
                string? input = Console.ReadLine();

                if (int.TryParse(input, out int option) && option >= min && option <= max)
                {
                    return option;
                }

                Console.WriteLine($"[Error]: Entrada inválida. Ingrese un número entre {min} y {max}.");
            }
        }

        static void Pause()
        {
            Console.WriteLine("\nPresione cualquier tecla para continuar...");
            Console.ReadKey(true);
        }
    }
}
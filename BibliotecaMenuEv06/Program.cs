using System;

namespace BibliotecaMenuEv06
{
    internal class Program
    {
        static void Main(string[] args)
        {
            bool exitRequested = false;

            while (!exitRequested)
            {
                ShowMainMenu();
                int option = ReadMenuOption(1, 6);

                switch (option)
                {
                    case 1:
                        ShowBooksMenu();
                        break;
                    case 2:
                        ShowUsersMenu();
                        break;
                    case 3:
                        ShowLoansMenu();
                        break;
                    case 4:
                        ShowSearchReportsMenu();
                        break;
                    case 5:
                        ShowPersistenceMenu();
                        break;
                    case 6:
                        exitRequested = true;
                        break;
                }
            }

            Console.WriteLine("\nPrograma finalizado. ¡Hasta pronto!");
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

        static void ShowMainMenu()
        {
            Console.Clear();
            Console.WriteLine("===================================================");
            Console.WriteLine("     SISTEMA DE GESTIÓN DE BIBLIOTECA - MENÚ       ");
            Console.WriteLine("===================================================");
            Console.WriteLine("1. Libros");
            Console.WriteLine("2. Usuarios");
            Console.WriteLine("3. Préstamos");
            Console.WriteLine("4. Búsquedas y reportes");
            Console.WriteLine("5. Guardar / Cargar datos");
            Console.WriteLine("6. Salir");
            Console.WriteLine("===================================================");
        }

        // Stubs temporales de navegación (se implementarán en sus respectivas ramas)
        static void ShowBooksMenu()
        {
            Console.WriteLine("\n[Libros] -> Módulo en construcción...");
            Pause();
        }

        static void ShowUsersMenu()
        {
            Console.WriteLine("\n[Usuarios] -> Módulo en construcción...");
            Pause();
        }

        static void ShowLoansMenu()
        {
            Console.WriteLine("\n[Préstamos] -> Módulo en construcción...");
            Pause();
        }

        static void ShowSearchReportsMenu()
        {
            Console.WriteLine("\n[Búsquedas y reportes] -> Módulo en construcción...");
            Pause();
        }

        static void ShowPersistenceMenu()
        {
            Console.WriteLine("\n[Guardar / Cargar datos] -> Módulo en construcción...");
            Pause();
        }
    }
}
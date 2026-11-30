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

        // =========================================================================
        // 1) MÓDULO DE LIBROS (feature/books-menu)
        // =========================================================================
        static void ShowBooksMenu()
        {
            bool back = false;
            while (!back)
            {
                Console.Clear();
                Console.WriteLine("=== 1. GESTIÓN DE LIBROS ===");
                Console.WriteLine("1. Registrar libro");
                Console.WriteLine("2. Listar libros");
                Console.WriteLine("3. Ver detalle (por ID/ISBN)");
                Console.WriteLine("4. Actualizar libro");
                Console.WriteLine("5. Eliminar libro");
                Console.WriteLine("6. Volver al menú principal");

                switch (ReadMenuOption(1, 6))
                {
                    case 1:
                        RegisterBook();
                        break;
                    case 2:
                        ListBooksMenu();
                        break;
                    case 3:
                        ViewBookDetail();
                        break;
                    case 4:
                        UpdateBookMenu();
                        break;
                    case 5:
                        DeleteBook();
                        break;
                    case 6:
                        back = true;
                        break;
                }
            }
        }

        static void RegisterBook()
        {
            Console.WriteLine("\n[RegisterBook] -> Simulación: Solicitar ISBN, título, autor, año/categoría y registrar nuevo libro.");
            Pause();
        }

        static void ListBooksMenu()
        {
            bool back = false;
            while (!back)
            {
                Console.Clear();
                Console.WriteLine("=== 1.2 LISTAR LIBROS ===");
                Console.WriteLine("1. Listar todos");
                Console.WriteLine("2. Listar disponibles");
                Console.WriteLine("3. Listar prestados");
                Console.WriteLine("4. Volver al menú de Libros");

                switch (ReadMenuOption(1, 4))
                {
                    case 1:
                        ListBooksAll();
                        break;
                    case 2:
                        ListBooksAvailable();
                        break;
                    case 3:
                        ListBooksBorrowed();
                        break;
                    case 4:
                        back = true;
                        break;
                }
            }
        }

        static void ListBooksAll()
        {
            Console.WriteLine("\n[ListBooksAll] -> Simulación: Mostrando el catálogo completo de libros registrados.");
            Pause();
        }

        static void ListBooksAvailable()
        {
            Console.WriteLine("\n[ListBooksAvailable] -> Simulación: Mostrando únicamente los libros con estado Disponible.");
            Pause();
        }

        static void ListBooksBorrowed()
        {
            Console.WriteLine("\n[ListBooksBorrowed] -> Simulación: Mostrando únicamente los libros actualmente Prestados.");
            Pause();
        }

        static void ViewBookDetail()
        {
            Console.WriteLine("\n[ViewBookDetail] -> Simulación: Buscando libro por ID o ISBN y mostrando ficha técnica completa.");
            Pause();
        }

        static void UpdateBookMenu()
        {
            bool back = false;
            while (!back)
            {
                Console.Clear();
                Console.WriteLine("=== 1.4 ACTUALIZAR LIBRO ===");
                Console.WriteLine("1. Editar título");
                Console.WriteLine("2. Editar autor");
                Console.WriteLine("3. Editar año / categoría");
                Console.WriteLine("4. Volver al menú de Libros");

                switch (ReadMenuOption(1, 4))
                {
                    case 1:
                        EditBookTitle();
                        break;
                    case 2:
                        EditBookAuthor();
                        break;
                    case 3:
                        EditBookYearCategory();
                        break;
                    case 4:
                        back = true;
                        break;
                }
            }
        }

        static void EditBookTitle()
        {
            Console.WriteLine("\n[EditBookTitle] -> Simulación: Actualizando el título del libro seleccionado.");
            Pause();
        }

        static void EditBookAuthor()
        {
            Console.WriteLine("\n[EditBookAuthor] -> Simulación: Actualizando el autor del libro seleccionado.");
            Pause();
        }

        static void EditBookYearCategory()
        {
            Console.WriteLine("\n[EditBookYearCategory] -> Simulación: Actualizando el año de publicación y la categoría del libro.");
            Pause();
        }

        static void DeleteBook()
        {
            Console.WriteLine("\n[DeleteBook] -> Regla de validación: Validar no permitir eliminar si el libro está prestado.");
            Pause();
        }

        // =========================================================================
        // 2) MÓDULO DE USUARIOS (feature/users-menu)
        // =========================================================================
        static void ShowUsersMenu()
        {
            bool back = false;
            while (!back)
            {
                Console.Clear();
                Console.WriteLine("=== 2. GESTIÓN DE USUARIOS ===");
                Console.WriteLine("1. Registrar usuario");
                Console.WriteLine("2. Listar usuarios");
                Console.WriteLine("3. Ver detalle (por ID/documento)");
                Console.WriteLine("4. Actualizar usuario");
                Console.WriteLine("5. Eliminar usuario");
                Console.WriteLine("6. Volver al menú principal");

                switch (ReadMenuOption(1, 6))
                {
                    case 1:
                        RegisterUser();
                        break;
                    case 2:
                        ListUsers();
                        break;
                    case 3:
                        ViewUserDetail();
                        break;
                    case 4:
                        UpdateUserMenu();
                        break;
                    case 5:
                        DeleteUser();
                        break;
                    case 6:
                        back = true;
                        break;
                }
            }
        }

        static void RegisterUser()
        {
            Console.WriteLine("\n[RegisterUser] -> Simulación: Registrando nuevo usuario lector con documento, nombre y contacto.");
            Pause();
        }

        static void ListUsers()
        {
            Console.WriteLine("\n[ListUsers] -> Simulación: Listando todos los usuarios registrados en el sistema.");
            Pause();
        }

        static void ViewUserDetail()
        {
            Console.WriteLine("\n[ViewUserDetail] -> Simulación: Consultando detalle del usuario por ID o número de documento.");
            Pause();
        }

        static void UpdateUserMenu()
        {
            bool back = false;
            while (!back)
            {
                Console.Clear();
                Console.WriteLine("=== 2.4 ACTUALIZAR USUARIO ===");
                Console.WriteLine("1. Editar nombre");
                Console.WriteLine("2. Editar contacto");
                Console.WriteLine("3. Activar / desactivar");
                Console.WriteLine("4. Volver al menú de Usuarios");

                switch (ReadMenuOption(1, 4))
                {
                    case 1:
                        EditUserName();
                        break;
                    case 2:
                        EditUserContact();
                        break;
                    case 3:
                        ToggleUserActiveStatus();
                        break;
                    case 4:
                        back = true;
                        break;
                }
            }
        }

        static void EditUserName()
        {
            Console.WriteLine("\n[EditUserName] -> Simulación: Modificando el nombre completo del usuario.");
            Pause();
        }

        static void EditUserContact()
        {
            Console.WriteLine("\n[EditUserContact] -> Simulación: Modificando el correo o teléfono de contacto del usuario.");
            Pause();
        }

        static void ToggleUserActiveStatus()
        {
            Console.WriteLine("\n[ToggleUserActiveStatus] -> Simulación: Alternando el estado del usuario entre Activo e Inactivo.");
            Pause();
        }

        static void DeleteUser()
        {
            Console.WriteLine("\n[DeleteUser] -> Regla de validación: Validar no permitir eliminar si tiene préstamos activos.");
            Pause();
        }

        // Stubs temporales de los siguientes módulos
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
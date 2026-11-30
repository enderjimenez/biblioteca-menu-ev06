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
                        exitRequested = ConfirmExitAndSave();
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

        // =========================================================================
        // 3) MÓDULO DE PRÉSTAMOS (feature/loans-menu)
        // =========================================================================
        static void ShowLoansMenu()
        {
            bool back = false;
            while (!back)
            {
                Console.Clear();
                Console.WriteLine("=== 3. GESTIÓN DE PRÉSTAMOS ===");
                Console.WriteLine("1. Crear préstamo");
                Console.WriteLine("2. Listar préstamos");
                Console.WriteLine("3. Ver detalle de préstamo (por ID)");
                Console.WriteLine("4. Registrar devolución");
                Console.WriteLine("5. Eliminar préstamo");
                Console.WriteLine("6. Volver al menú principal");

                switch (ReadMenuOption(1, 6))
                {
                    case 1:
                        CreateLoan();
                        break;
                    case 2:
                        ListLoansMenu();
                        break;
                    case 3:
                        ViewLoanDetail();
                        break;
                    case 4:
                        RegisterReturn();
                        break;
                    case 5:
                        DeleteLoan();
                        break;
                    case 6:
                        back = true;
                        break;
                }
            }
        }

        static void CreateLoan()
        {
            Console.WriteLine("\n[CreateLoan] -> Simulación de creación de préstamo. Validaciones requeridas:");
            Console.WriteLine("  1. Verificar que el libro exista y esté disponible.");
            Console.WriteLine("  2. Verificar que el usuario exista y se encuentre activo.");
            Console.WriteLine("  3. Validar que el usuario no tenga préstamos vencidos ni supere el límite permitido.");
            Console.WriteLine("  4. Asignar fecha de préstamo y fecha límite de devolución.");
            Pause();
        }

        static void ListLoansMenu()
        {
            bool back = false;
            while (!back)
            {
                Console.Clear();
                Console.WriteLine("=== 3.2 LISTAR PRÉSTAMOS ===");
                Console.WriteLine("1. Todos");
                Console.WriteLine("2. Activos");
                Console.WriteLine("3. Cerrados");
                Console.WriteLine("4. Volver al menú de Préstamos");

                switch (ReadMenuOption(1, 4))
                {
                    case 1:
                        ListLoansAll();
                        break;
                    case 2:
                        ListLoansActive();
                        break;
                    case 3:
                        ListLoansClosed();
                        break;
                    case 4:
                        back = true;
                        break;
                }
            }
        }

        static void ListLoansAll()
        {
            Console.WriteLine("\n[ListLoansAll] -> Simulación: Mostrando el historial completo de préstamos.");
            Pause();
        }

        static void ListLoansActive()
        {
            Console.WriteLine("\n[ListLoansActive] -> Simulación: Mostrando los préstamos vigentes (pendientes de devolución).");
            Pause();
        }

        static void ListLoansClosed()
        {
            Console.WriteLine("\n[ListLoansClosed] -> Simulación: Mostrando los préstamos cerrados / devueltos.");
            Pause();
        }

        static void ViewLoanDetail()
        {
            Console.WriteLine("\n[ViewLoanDetail] -> Simulación: Consultando detalle completo del préstamo por ID.");
            Pause();
        }

        static void RegisterReturn()
        {
            Console.WriteLine("\n[RegisterReturn] -> Simulación: Marcar préstamo como devuelto + actualizar estado del libro a disponible.");
            Pause();
        }

        static void DeleteLoan()
        {
            Console.WriteLine("\n[DeleteLoan] -> Reglas sugeridas: Solo permitir eliminar préstamos cerrados o anulados por error administrativo.");
            Pause();
        }

        // =========================================================================
        // 4) BÚSQUEDAS Y REPORTES (feature/search-reports-menu)
        // =========================================================================
        static void ShowSearchReportsMenu()
        {
            bool back = false;
            while (!back)
            {
                Console.Clear();
                Console.WriteLine("=== 4. BÚSQUEDAS Y REPORTES ===");
                Console.WriteLine("1. Buscar libro (título/autor/id/categoría)");
                Console.WriteLine("2. Buscar usuario (nombre/id)");
                Console.WriteLine("3. Reportes");
                Console.WriteLine("4. Volver al menú principal");

                switch (ReadMenuOption(1, 4))
                {
                    case 1:
                        SearchBook();
                        break;
                    case 2:
                        SearchUser();
                        break;
                    case 3:
                        ReportsMenu();
                        break;
                    case 4:
                        back = true;
                        break;
                }
            }
        }

        static void SearchBook()
        {
            Console.WriteLine("\n[SearchBook] -> Simulación: Filtrando libros por título, autor, ID o categoría.");
            Pause();
        }

        static void SearchUser()
        {
            Console.WriteLine("\n[SearchUser] -> Simulación: Filtrando usuarios por nombre o identificador.");
            Pause();
        }

        static void ReportsMenu()
        {
            bool back = false;
            while (!back)
            {
                Console.Clear();
                Console.WriteLine("=== 4.3 REPORTES DEL SISTEMA ===");
                Console.WriteLine("1. Reporte por usuario");
                Console.WriteLine("2. Reporte por libro");
                Console.WriteLine("3. Reporte de préstamos vencidos");
                Console.WriteLine("4. Resumen general");
                Console.WriteLine("5. Volver a Búsquedas y reportes");

                switch (ReadMenuOption(1, 5))
                {
                    case 1:
                        ReportByUser();
                        break;
                    case 2:
                        ReportByBook();
                        break;
                    case 3:
                        ReportOverdue();
                        break;
                    case 4:
                        ReportSummary();
                        break;
                    case 5:
                        back = true;
                        break;
                }
            }
        }

        static void ReportByUser()
        {
            Console.WriteLine("\n[ReportByUser] -> Simulación: Generando historial de préstamos agrupado por usuario.");
            Pause();
        }

        static void ReportByBook()
        {
            Console.WriteLine("\n[ReportByBook] -> Simulación: Generando estadísticas de rotación y préstamos por libro.");
            Pause();
        }

        static void ReportOverdue()
        {
            Console.WriteLine("\n[ReportOverdue] -> Simulación: Listando préstamos cuya fecha límite ya fue superada.");
            Pause();
        }

        static void ReportSummary()
        {
            Console.WriteLine("\n[ReportSummary] -> Simulación: Mostrando KPIs generales (total libros, disponibles, prestados, usuarios activos).");
            Pause();
        }

        // =========================================================================
        // 5) GUARDAR / CARGAR DATOS (feature/persistence-menu)
        // =========================================================================
        static void ShowPersistenceMenu()
        {
            bool back = false;
            while (!back)
            {
                Console.Clear();
                Console.WriteLine("=== 5. GUARDAR / CARGAR DATOS ===");
                Console.WriteLine("1. Guardar datos");
                Console.WriteLine("2. Cargar datos");
                Console.WriteLine("3. Reiniciar datos");
                Console.WriteLine("4. Volver al menú principal");

                switch (ReadMenuOption(1, 4))
                {
                    case 1:
                        SaveData();
                        break;
                    case 2:
                        LoadData();
                        break;
                    case 3:
                        if (ConfirmResetData())
                        {
                            ResetData();
                        }
                        else
                        {
                            Console.WriteLine("\nOperación cancelada. Los datos se mantienen intactos.");
                            Pause();
                        }
                        break;
                    case 4:
                        back = true;
                        break;
                }
            }
        }

        static void SaveData()
        {
            Console.WriteLine("\n[SaveData] -> Simulación: Guardando el estado actual del sistema en almacenamiento.");
            Pause();
        }

        static void LoadData()
        {
            Console.WriteLine("\n[LoadData] -> Simulación: Cargando datos previamente guardados en el sistema.");
            Pause();
        }

        static bool ConfirmResetData()
        {
            while (true)
            {
                Console.Write("\n¿Está seguro de que desea reiniciar todos los datos? (S/N): ");
                string answer = (Console.ReadLine() ?? "").Trim().ToUpperInvariant();

                if (answer == "S")
                {
                    return true;
                }

                if (answer == "N")
                {
                    return false;
                }

                Console.WriteLine("[Error]: Respuesta inválida. Ingrese únicamente 'S' para confirmar o 'N' para cancelar.");
            }
        }

        static void ResetData()
        {
            Console.WriteLine("\n[ResetData] -> Simulación: Todos los datos del sistema han sido restablecidos a su estado inicial.");
            Pause();
        }

        // =========================================================================
        // 6) FLUJO DE SALIDA (feature/exit-flow)
        // =========================================================================
        static bool ConfirmExitAndSave()
        {
            while (true)
            {
                Console.Write("\n¿Desea guardar los cambios antes de salir? (S/N): ");
                string answer = (Console.ReadLine() ?? "").Trim().ToUpperInvariant();

                if (answer == "S")
                {
                    SaveData();
                    return true;
                }

                if (answer == "N")
                {
                    Console.WriteLine("\nSaliendo sin guardar cambios...");
                    return true;
                }

                Console.WriteLine("[Error]: Respuesta inválida. Ingrese únicamente 'S' para Sí o 'N' para No.");
            }
        }
    }
}
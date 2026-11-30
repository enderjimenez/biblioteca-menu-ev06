# Sistema de Gestión de Biblioteca - Consola C# (EV06)

Aplicación de consola desarrollada en **C# (.NET)** bajo programación estructurada (`Main` + funciones estáticas) que implementa la navegación completa entre menús, submenús anidados, validaciones de entrada y flujo de trabajo con Git Flow.

## Requisitos y ejecución

1. Tener instalado **.NET SDK 8.0** o superior.
2. Clonar el repositorio e ingresar al directorio:
   ```bash
   git clone https://github.com/enderjimenez/biblioteca-menu-ev06.git
   ```
3. Ejecutar el proyecto:
   ```bash
   dotnet run --project BibliotecaMenuEv06/BibliotecaMenuEv06.csproj
   ```

## Estructura de Git Flow aplicada

El desarrollo se gestionó a partir de las ramas base `main` y `develop`, integrando cada módulo funcional desde una rama `feature/*` independiente:

- `feature/project-bootstrap`: Inicialización de la solución y funciones base de validación numérica.
- `feature/main-menu-navigation`: Menú principal y enrutamiento hacia los módulos.
- `feature/books-menu`: Submenú de gestión de libros (registro, listados filtrados, detalle, actualización por campo y eliminación).
- `feature/users-menu`: Submenú de gestión de usuarios (registro, listado, detalle, actualización y activación/desactivación).
- `feature/loans-menu`: Submenú de préstamos (creación con lista de validaciones, listados por estado, detalle, devolución y eliminación).
- `feature/search-reports-menu`: Búsquedas de libros/usuarios y submenú de reportes del sistema.
- `feature/persistence-menu`: Guardar, cargar y reiniciar datos con confirmación estricta `S/N`.
- `feature/exit-flow`: Confirmación de guardado antes de salir (`S/N`).

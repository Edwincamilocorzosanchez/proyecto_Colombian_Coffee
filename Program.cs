

using Microsoft.EntityFrameworkCore.Internal;
using proyecto_Colombian_Coffee.Src.Modules.Catalogo.UI;
using proyecto_Colombian_Coffee.Src.Modules.Filtraciones.UI;
using proyectos_Colombian_Coffee.Src.Shared.Helpers;

var context = DbContextFactory.Create();
bool salir = false;
while (!salir)
{
    Console.WriteLine("=== Menú Principal ===");
    Console.WriteLine("1. Explorar variedades de café");
    Console.WriteLine("2. Filtrar variedades");
    Console.WriteLine("3. Panel administrativo");
    Console.WriteLine("4. Generar catálogo PDF");
    Console.WriteLine("5. Salir");
    Console.Write("Seleccione una opción: ");
    string? opcion = Console.ReadLine();

    switch (opcion)
    {
        case "1":
            // Lógica para explorar variedades de café
            break;
        case "2":
            await new MenuFiltracion(context).MostrarAsync();
            break;
        case "3":
            // Lógica para panel administrativo
            break;
        case "4":
            var menuCatalogo = new Menu(context);
            menuCatalogo.Mostrar();
            break;
        case "5":
            salir = true;
            break;
        default:
            Console.WriteLine("Opción no válida.");
            break;
    }
}

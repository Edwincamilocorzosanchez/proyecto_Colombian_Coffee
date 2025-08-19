using proyecto_Colombian_Coffee.Src.Modules.Filtraciones.Application.Services;
using proyecto_Colombian_Coffee.Src.Modules.Filtraciones.Domain.Entities;
using proyecto_Colombian_Coffee.Src.Modules.Filtraciones.Infrastructure.Repositories;
using proyecto_Colombian_Coffee.Src.Shared.Context;

namespace proyecto_Colombian_Coffee.Src.Modules.Filtraciones.UI
{
    public class MenuFiltracion
    {
        private readonly AppDbContext _context;
        readonly FiltracionService service = null!;
        readonly FiltracionRepository repo = null!;


        public MenuFiltracion(AppDbContext context)
        {
            _context = context;
            repo = new FiltracionRepository(context);
            service = new FiltracionService(repo);
        }
        public  async Task MostrarAsync()
        {
            Console.WriteLine("=== Menú de Filtración ===");
            Console.WriteLine("1. Filtrar por Tipo de Porte");
            Console.WriteLine("2. Filtrar por Tipo de Variedad");
            Console.WriteLine("3. Filtrar por Línea Genética");
            Console.WriteLine("4. Filtrar por Nombre");
            Console.WriteLine("5. Filtrar por Grupo Genético");
            Console.Write("Seleccione una opción: ");
            string? opcion = Console.ReadLine();

            switch (opcion)
            {
                case "1":
                    Console.Write("Ingrese el Tipo de Porte: ");
                    string? tipo_porte = Console.ReadLine();
                    if (string.IsNullOrEmpty(tipo_porte))
                    {
                        Console.WriteLine("El Tipo de Porte no puede estar vacío.");
                        return;
                    }
                    Filtracion? porte = await service.FiltracionTipoPorte(tipo_porte);
                    if (porte != null)
                    {
                        bool encontrado = false;
                        foreach (var variedades in await service.GetAllFiltracionesAsync())
                        {
                            if (variedades?.TipoPortes == tipo_porte)
                            {
                                Console.WriteLine($"Filtración encontrada: Nombre: {variedades.Nombre}| Tipo de Porte: {variedades.TipoPortes}| Tipo de Variedad: {variedades.TipoVariedad}| Línea Genética: {variedades.LineaGenetica}| Grupo Genético: {variedades.GrupoGenetico}");
                                encontrado = true;
                            }
                        }
                        if (!encontrado)
                        {
                            Console.WriteLine("No se encontró ninguna filtración con ese Tipo de Porte.");
                        }
                    }
                    else
                    {
                        Console.WriteLine("No se encontró ninguna filtración con ese Tipo de Porte.");
                    }
                    break;
                case "2":
                    Console.Write("Ingrese el Tipo de Variedad: ");
                    string? tipo_variedad = Console.ReadLine();
                    if (string.IsNullOrEmpty(tipo_variedad))
                    {
                        Console.WriteLine("El Tipo de Variedad no puede estar vacío.");
                        return;
                    }
                    
                    var todasVariedades = await service.GetAllFiltracionesAsync();
                    var variedadesFiltradas = todasVariedades
                        .Where(v => v?.TipoVariedad == tipo_variedad)
                        .ToList();
                    
                    if (variedadesFiltradas.Any())
                    {
                        foreach (var variedad in variedadesFiltradas)
                        {
                            Console.WriteLine(
                                $"Filtración encontrada: Nombre: {variedad?.Nombre} | " +
                                $"Tipo de Porte: {variedad?.TipoPortes} | " +
                                $"Tipo de Variedad: {variedad?.TipoVariedad} | " +
                                $"Línea Genética: {variedad?.LineaGenetica} | " +
                                $"Grupo Genético: {variedad?.GrupoGenetico}"
                            );
                        }
                    }
                    else
                    {
                        Console.WriteLine("No se encontró ninguna filtración con ese Tipo de Variedad.");
                    }
                    break;

                case "3":
                    Console.Write("Ingrese la Línea Genética: ");
                    string? linea_genetica = Console.ReadLine();
                    if (string.IsNullOrEmpty(linea_genetica))
                    {
                        Console.WriteLine("La Línea Genética no puede estar vacía.");
                        return;
                    }
                    var filtracions = await service.GetAllFiltracionesAsync();
                    var lineagenetica = filtracions
                        .Where(v => v?.LineaGenetica == linea_genetica)
                        .ToList();

                    if (lineagenetica.Any())
                    {
                        foreach (var variedad in lineagenetica)
                        {
                            Console.WriteLine(
                                $"Filtración encontrada: Nombre: {variedad?.Nombre} | " +
                                $"Tipo de Porte: {variedad?.TipoPortes} | " +
                                $"Tipo de Variedad: {variedad?.TipoVariedad} | " +
                                $"Línea Genética: {variedad?.LineaGenetica} | " +
                                $"Grupo Genético: {variedad?.GrupoGenetico}"
                            );
                        }
                    }
                    else
                    {
                        Console.WriteLine("No se encontró ninguna filtración con ese Tipo de Variedad.");
                    }
                    break;
                case "4":
                    Console.Write("Ingrese el Nombre: ");
                    string? nombre = Console.ReadLine();
                    if (string.IsNullOrEmpty(nombre))
                    {
                        Console.WriteLine("El Nombre no puede estar vacío.");
                        return;
                    }
                    Filtracion? filtracionNombre = await service.FiltracionNombre(nombre);
                    if (filtracionNombre != null)
                    {
                        Console.WriteLine($"Filtración encontrada: " +
                                        $"Nombre: {filtracionNombre.Nombre} | " +
                                        $"Tipo de Porte: {filtracionNombre.TipoPortes} | " +
                                        $"Tipo de Variedad: {filtracionNombre.TipoVariedad} | " +
                                        $"Línea Genética: {filtracionNombre.LineaGenetica} | " +
                                        $"Grupo Genético: {filtracionNombre.GrupoGenetico}");
                    }
                    else
                    {
                        Console.WriteLine("No se encontró ninguna filtración con ese Nombre.");
                    }
                    break;
                case "5":
                    Console.Write("Ingrese el Grupo Genético: ");
                    string? grupo_genetico = Console.ReadLine();
                    if (string.IsNullOrEmpty(grupo_genetico))
                    {
                        Console.WriteLine("El Grupo Genético no puede estar vacío.");
                        return;
                    }
                    var filtracion = await service.GetAllFiltracionesAsync();
                    var grupogenetico = filtracion
                        .Where(v => v?.GrupoGenetico == grupo_genetico)
                        .ToList();
                    if (grupogenetico.Any())
                    {
                        foreach (var variedad in grupogenetico)
                        {
                            Console.WriteLine(
                                $"Filtración encontrada: Nombre: {variedad?.Nombre} | " +
                                $"Tipo de Porte: {variedad?.TipoPortes} | " +
                                $"Tipo de Variedad: {variedad?.TipoVariedad} | " +
                                $"Línea Genética: {variedad?.LineaGenetica} | " +
                                $"Grupo Genético: {variedad?.GrupoGenetico}"
                            );
                        }
                    }
                    else
                    {
                        Console.WriteLine("No se encontró ninguna filtración con ese Grupo Genético.");
                    }

                    break;
                default:
                    Console.WriteLine("Opción no válida.");
                    break;
            }
        }

    }
}
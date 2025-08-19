using proyecto_Colombian_Coffee.Src.Modules.Catalog.Domain.Entities;

namespace proyectos_Colombian_Coffee.Src.Modules.Catalog.Application.Interfaces
{
    // Define la lógica de negocio para manejar variedades de café
    public interface ICatalogoRepository
    {
        Task<List<Variedad>> ObtenerVariedadesFiltradas(string? nombre, string? grupo);
        Task<Variedad?> ObtenerDatosVariedad(string nombreVariedad);
        Task GenerarPdf(Variedad variedad, string archivo);
    }
}

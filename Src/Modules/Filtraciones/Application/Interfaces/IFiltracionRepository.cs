using proyecto_Colombian_Coffee.Src.Modules.Filtraciones.Domain.Entities;

namespace proyecto_Colombian_Coffee.Src.Modules.Filtraciones.Application.Interfaces
{
    public interface IFiltracionRepository
    {
        Task<IEnumerable<Filtracion?>> GetAllFiltracionesAsync();
        Task<Filtracion?> GetFiltracionByTipoPorteAsync(string? tipo_porte);
        Task<Filtracion?> GetFiltracionByTipoVariedadAsync(string? tipo_variedad);
        Task<Filtracion?> GetFiltracionByLineaGeneticaAsync(string? linea_genetica);
        Task<Filtracion?> GetFiltracionByNombreAsync(string? nombre);
        Task<Filtracion?> GetFiltracionByGrupoGeneticoAsync(string? grupo_genetico);
    }
}
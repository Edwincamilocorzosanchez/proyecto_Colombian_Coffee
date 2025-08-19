using proyecto_Colombian_Coffee.Src.Modules.Filtraciones.Application.Interfaces;
using proyecto_Colombian_Coffee.Src.Modules.Filtraciones.Domain.Entities;

namespace proyecto_Colombian_Coffee.Src.Modules.Filtraciones.Application.Services
{
    public class FiltracionService : IFiltracionService
    {
        private readonly IFiltracionRepository _repo;

        public FiltracionService(IFiltracionRepository repo)
        {
            _repo = repo;
        }

        public async Task<Filtracion?> FiltracionTipoPorte(string? tipo_porte)
        {
            return await _repo.GetFiltracionByTipoPorteAsync(tipo_porte);
        }

        public async Task<Filtracion?> FiltracionTipoVariedad(string? tipo_variedad)
        {
            return await _repo.GetFiltracionByTipoVariedadAsync(tipo_variedad);
        }

        public async Task<Filtracion?> FiltracionLineaGenetica(string? linea_genetica)
        {
            return await _repo.GetFiltracionByLineaGeneticaAsync(linea_genetica);
        }

        public async Task<Filtracion?> FiltracionNombre(string? nombre)
        {
            return await _repo.GetFiltracionByNombreAsync(nombre);
        }

        public async Task<Filtracion?> FiltracionGrupoGenetico(string? grupo_genetico)
        {
            return await _repo.GetFiltracionByGrupoGeneticoAsync(grupo_genetico);
        }

        public async Task<IEnumerable<Filtracion?>> GetAllFiltracionesAsync()
        {
            return await _repo.GetAllFiltracionesAsync();
        }
    }
}
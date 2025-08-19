using proyecto_Colombian_Coffee.Src.Modules.Filtraciones.Application.Interfaces;
using proyecto_Colombian_Coffee.Src.Modules.Filtraciones.Domain.Entities;
using proyecto_Colombian_Coffee.Src.Shared.Context;
using Microsoft.EntityFrameworkCore;

namespace proyecto_Colombian_Coffee.Src.Modules.Filtraciones.Infrastructure.Repositories
{
    public class FiltracionRepository : IFiltracionRepository
    {
        private readonly AppDbContext _context;

        public FiltracionRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Filtracion?>> GetAllFiltracionesAsync()
        {
            return await _context.variedades.ToListAsync();
        }

        public async Task<Filtracion?> GetFiltracionByTipoPorteAsync(string? tipo_porte)
        {
            if (string.IsNullOrEmpty(tipo_porte))
                return null;
            return await _context.variedades.
            FirstOrDefaultAsync(v => v.TipoPortes != null &&
                                v.TipoPortes.ToLower() == tipo_porte.ToLower());
        }

        public async Task<Filtracion?> GetFiltracionByTipoVariedadAsync(string? tipo_variedad)
        {
                if (string.IsNullOrEmpty(tipo_variedad))
                return null;

                return await _context.variedades
                .FirstOrDefaultAsync(v => v.TipoVariedad != null && 
                                  v.TipoVariedad.ToLower() == tipo_variedad.ToLower());
        }

        public async Task<Filtracion?> GetFiltracionByLineaGeneticaAsync(string? linea_genetica)
        {
            if (string.IsNullOrEmpty(linea_genetica))
                return null;

            return await _context.variedades
            .FirstOrDefaultAsync(v => v.LineaGenetica != null &&
                            v.LineaGenetica.ToLower() == linea_genetica.ToLower());
        }

        public async Task<Filtracion?> GetFiltracionByNombreAsync(string? nombre)
        {
            if(string.IsNullOrEmpty(nombre))
                return null;
            return await _context.variedades
            .FirstOrDefaultAsync(v => v.Nombre != null &&
                                v.Nombre.ToLower() == nombre.ToLower());
        }

        public async Task<Filtracion?> GetFiltracionByGrupoGeneticoAsync(string? grupo_genetico)
        {
            if(string.IsNullOrEmpty(grupo_genetico))
                return null;
            return await _context.variedades
            .FirstOrDefaultAsync(v => v.GrupoGenetico != null &&
                                v.GrupoGenetico.ToLower() == grupo_genetico.ToLower());
        }
    }
}
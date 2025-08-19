using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using proyecto_Colombian_Coffee.Src.Modules.Filtraciones.Domain.Entities;

namespace proyecto_Colombian_Coffee.Src.Modules.Filtraciones.Application.Interfaces
{
    public interface IFiltracionService
    {
        Task<Filtracion?> FiltracionTipoPorte (string? tipo_porte);
        Task<Filtracion?> FiltracionTipoVariedad (string? tipo_variedad);
        Task<Filtracion?> FiltracionLineaGenetica (string? linea_genetica);
        Task<Filtracion?> FiltracionNombre (string? nombre);
        Task<Filtracion?> FiltracionGrupoGenetico (string? grupo_genetico);
    }
}
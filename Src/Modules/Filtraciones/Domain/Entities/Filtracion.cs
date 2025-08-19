using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace proyecto_Colombian_Coffee.Src.Modules.Filtraciones.Domain.Entities
{
    public class Filtracion
    {
    public int Id { get; set; }
    public string? Nombre { get; set; } = string.Empty;
    public string? TipoPortes { get; set; } = string.Empty;
    public string? TipoVariedad { get; set; } = string.Empty;
    public string? GrupoGenetico { get; set; } = string.Empty;
    public string? LineaGenetica { get; set; } = string.Empty;

    }
}
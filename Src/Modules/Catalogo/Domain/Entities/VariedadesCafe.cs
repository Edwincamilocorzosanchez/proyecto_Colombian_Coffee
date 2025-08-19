using System.Drawing;
using proyecto_Colombian_Coffee.Src.Modules.Catalog.Domain.Entities;


namespace proyecto_Colombian_Coffee.Src.Modules.Catalog.Domain.Entities
{



public class Variedad
{
    public int Id { get; set; }

    public int IdEspecie { get; set; }
    public string? Imagen { get; set; }
    public string? Nombre { get; set; } = string.Empty;
    public string? TipoPortes { get; set; } = string.Empty;
    public string? TipoVariedad { get; set; }= string.Empty;
    public string? GrupoGenetico { get; set; } = string.Empty;
    public string? LineaGenetica { get; set; } = string.Empty;
    public int? AnioPrimerProduccion { get; set; }
    public string? Descripcion { get; set; } = string.Empty;

    public Especie? Especie { get; set; }
    public ICollection<SinonimoVariedad>? Sinonimos { get; set; }
    public ICollection<PaisLiberacion>? PaisesLiberacion { get; set; }
    public ICollection<CaracteristicaAgronomica>? Caracteristicas { get; set; }
    public ICollection<ProduccionPorHectarea>? Producciones { get; set; }
    public ICollection<BreederVariedad>? Breeders { get; set; }
    public ICollection<AtributoSensorial>? AtributosSensoriales { get; set; }
    public ICollection<AtributoTaza>? AtributosTaza { get; set; }

    }

}














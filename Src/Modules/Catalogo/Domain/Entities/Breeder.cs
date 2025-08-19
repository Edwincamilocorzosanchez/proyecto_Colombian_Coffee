using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace proyecto_Colombian_Coffee.Src.Modules.Catalog.Domain.Entities
{
public class Breeder
{
    public int Id { get; set; }

    public string? Nombre { get; set; }
    public string? Institucion { get; set; }
    public string? Pais { get; set; }

    public ICollection<BreederVariedad>? BreedersVariedades { get; set; }
}
}
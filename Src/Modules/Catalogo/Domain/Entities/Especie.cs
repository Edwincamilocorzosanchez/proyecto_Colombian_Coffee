using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace proyecto_Colombian_Coffee.Src.Modules.Catalog.Domain.Entities
{
    public class Especie
    {
        public int Id { get; set; }

    public string? NombreCientifico { get; set; }
    public string? NombreComun { get; set; }
    public string? Descripcion { get; set; }

    // Relación con variedades
    public ICollection<Variedad>? Variedades { get; set; }
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace proyecto_Colombian_Coffee.Src.Modules.Catalog.Domain.Entities
{
    public class Pais
    {
        public int Id { get; set; }

        public string? Nombre { get; set; }
        public ICollection<PaisLiberacion>? PaisesLiberacion { get; set; }
    }
}
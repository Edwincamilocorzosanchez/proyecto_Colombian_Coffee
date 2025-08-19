using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace proyecto_Colombian_Coffee.Src.Modules.Catalog.Domain.Entities
{
    public class SinonimoVariedad
    {
        public int Id { get; set; }

        public int IdVariedad { get; set; }
        public string? NombreSinonimo { get; set; }

        public Variedad? Variedad { get; set; }
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace proyecto_Colombian_Coffee.Src.Modules.Catalog.Domain.Entities
{
public class ProduccionPorHectarea
{
    public int Id { get; set; }

    public int IdVariedad { get; set; }
    public int DensidadSiembra { get; set; }
    public decimal ProduccionArbolKg { get; set; }
    public decimal ProduccionHectareaArrobas { get; set; }
    public decimal PorcentajeGranoSupremo { get; set; }
    public decimal PorcentajeGranosVanos { get; set; }

    public Variedad? Variedad { get; set; }
}
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace proyecto_Colombian_Coffee.Src.Modules.Catalog.Domain.Entities
{
public class AtributoTaza
{
    public int Id { get; set; }

    public int IdVariedad { get; set; }
    public decimal FraganciaAroma { get; set; }
    public decimal Sabor { get; set; }
    public decimal SaborResidual { get; set; }
    public decimal Acidez { get; set; }
    public decimal Cuerpo { get; set; }
    public decimal Balance { get; set; }
    public decimal PuntajeGlobal { get; set; }
    public string? Notas { get; set; }

    public Variedad? Variedad { get; set; }
}
}
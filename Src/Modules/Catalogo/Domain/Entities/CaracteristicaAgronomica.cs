using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace proyecto_Colombian_Coffee.Src.Modules.Catalog.Domain.Entities
{
    public class CaracteristicaAgronomica
    {
        public int Id { get; set; }

        public int IdVariedad { get; set; }
        public decimal? RendimientoMinKgHa { get; set; }
        public decimal? RendimientoMaxKgHa { get; set; }
        public string? ContenidoMucilago { get; set; }
        public string? TamanoGrano { get; set; }
        public string? ResistenciaRoya { get; set; }
        public string? ResistenciaCbd { get; set; }
        public string? ResistenciaNematodo { get; set; }
        public string? ResistenciaBroca { get; set; }
        public string? ResistenciaShootHoleBorer { get; set; }
        public string? AlturaPlanta { get; set; }
        public string? RequerimientoNutricional { get; set; }
        public string? MaduracionFruto { get; set; }
        public decimal? RendimientoCerezaAVerde { get; set; }
        public int? DensidadSiembraMin { get; set; }
        public int? DensidadSiembraMax { get; set; }
        public string? ColorCogollo { get; set; }
        public string? NotasAdicionales { get; set; }

        public Variedad? Variedad { get; set; }
    }
}
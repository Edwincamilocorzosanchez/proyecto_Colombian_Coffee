using proyecto_Colombian_Coffee.Src.Modules.Catalog.Domain.Entities;
using IronPdf;

namespace proyecto_Colombian_Coffee.Src.Modules.Catalogo.Infrastructure.Pdf
{
    public class PdfGenerator
    {
        public void GenerateCatalog(List<Variedad> variedades, string outputPath)
        {
            var html = "<h1>Catálogo de Variedades</h1>";
            foreach (var v in variedades)
            {
                html += $"<h2>{v.Nombre}</h2>";
                html += $"<p>{v.Descripcion}</p>";
                html += $"<p>Especie: {v.Especie?.NombreCientifico}</p>";
                html += $"<p>Tipo de Porte: {v.TipoPortes}</p>";
                html += $"<p>Tipo de Variedad: {v.TipoVariedad}</p>";
                html += $"<p>Grupo Genético: {v.GrupoGenetico}</p>";
                html += $"<p>Línea Genética: {v.LineaGenetica}</p>";
                html += $"<p>Año de Primer Producción: {v.AnioPrimerProduccion}</p>";
            }

            var Renderer = new ChromePdfRenderer();
            var pdf = Renderer.RenderHtmlAsPdf(html);
            pdf.SaveAs(outputPath);
        }
    }
}

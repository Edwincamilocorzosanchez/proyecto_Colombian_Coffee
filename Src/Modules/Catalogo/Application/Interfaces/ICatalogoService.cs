using System.Collections.Generic;
using proyecto_Colombian_Coffee.Src.Modules.Catalog.Domain.Entities;

namespace proyecto_Colombian_Coffee.Src.Modules.Catalog.Application.Interfaces
{
    // Define el contrato para acceder a los datos de CoffeeVariety
    public interface ICatalogoService
    {
        // Obtener todas las variedades
        Task<List<Variedad>> UsarResultadosFiltrados();
        Task<List<Variedad>> SeleccionarVariedadesManual();
        Task VistaPreviaPDF();
        Task ExportarPDF();
    }
}

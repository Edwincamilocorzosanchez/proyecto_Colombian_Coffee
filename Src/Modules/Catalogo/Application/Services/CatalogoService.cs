using proyecto_Colombian_Coffee.Src.Modules.Catalogo.Infrastructure.Repositories;
using proyecto_Colombian_Coffee.Src.Modules.Catalogo.Infrastructure.Pdf;
using proyecto_Colombian_Coffee.Src.Modules.Catalog.Domain.Entities;


namespace proyecto_Colombian_Coffee.Src.Modules.Catalogo.Application.Services
{
    public class VariedadService
    {
        private readonly VariedadRepository _repository;
        private readonly PdfGenerator _pdfGenerator;

        public VariedadService(VariedadRepository repository, PdfGenerator pdfGenerator)
        {
            _repository = repository;
            _pdfGenerator = pdfGenerator;
        }

        public List<Variedad> ObtenerVariedades()
        {
            return _repository.GetAll();
        }

        public void GenerarCatalogo(string rutaSalida)
        {
            var variedades = ObtenerVariedades();
            _pdfGenerator.GenerateCatalog(variedades, rutaSalida);
        }
    }
}

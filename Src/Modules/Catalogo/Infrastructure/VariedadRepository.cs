using proyecto_Colombian_Coffee.Src.Modules.Catalog.Domain.Entities;
using MySqlConnector;

namespace proyecto_Colombian_Coffee.Src.Modules.Catalogo.Infrastructure.Repositories
{
    public class VariedadRepository
    {
        private readonly string _connectionString;

        public VariedadRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public List<Variedad> GetAll()
        {
            var variedades = new List<Variedad>();

            using var connection = new MySqlConnection(_connectionString);
            connection.Open();
            var query = "SELECT Id, Nombre, Descripcion, Imagen FROM Variedades";
            using var command = new MySqlCommand(query, connection);
            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                variedades.Add(new Variedad
                {
                    Nombre = reader.GetString("Nombre"),
                    Descripcion = reader.GetString("Descripcion"),
                    Id = reader.GetInt32("IdVariedad"),
                    IdEspecie = reader.GetInt32("IdEspecie"),
                    TipoPortes = reader.GetString("TipoPortes"),
                    TipoVariedad = reader.GetString("TipoVariedad"),
                    GrupoGenetico = reader.GetString("GrupoGenetico"),
                    LineaGenetica = reader.GetString("LineaGenetica"),
                    AnioPrimerProduccion = reader.GetInt32("AnioPrimerProduccion"),
                });
            }

            return variedades;
        }
    }
}

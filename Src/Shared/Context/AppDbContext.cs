using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using proyecto_Colombian_Coffee.Src.Modules.Catalog.Domain.Entities;
using proyecto_Colombian_Coffee.Src.Modules.Filtraciones.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace proyecto_Colombian_Coffee.Src.Shared.Context
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Especie> Especies { get; set; }
        public DbSet<Variedad> Variedades { get; set; }
        public DbSet<SinonimoVariedad> Sinonimos { get; set; }
        public DbSet<Pais> Paises { get; set; }
        public DbSet<PaisLiberacion> PaisesLiberacion { get; set; }
        public DbSet<CaracteristicaAgronomica> Caracteristicas { get; set; }
        public DbSet<ProduccionPorHectarea> Producciones { get; set; }
        public DbSet<Breeder> Breeders { get; set; }
        public DbSet<BreederVariedad> BreedersVariedades { get; set; }
        public DbSet<AtributoSensorial> AtributosSensoriales { get; set; }
        public DbSet<AtributoTaza> AtributosTaza { get; set; }
        public DbSet<Filtracion> variedades { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        }
    }
}


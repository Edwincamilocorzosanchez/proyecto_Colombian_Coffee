using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using proyecto_Colombian_Coffee.Src.Modules.Filtraciones.Domain.Entities;

namespace proyecto_Colombian_Coffee.Src.Shared.Configuration
{
    public class FiltracionConfiguration : IEntityTypeConfiguration<Filtracion>
    {
        public void Configure(EntityTypeBuilder<Filtracion> builder)
        {
            builder.ToTable("variedades");
            builder.HasKey(v => v.Id);
            builder.Property(v => v.Nombre)
                   .IsRequired()
                   .HasMaxLength(500);
            builder.Property(v => v.TipoPortes)
                   .HasColumnName("tipo_portes")
                   .IsRequired(false)
                   .HasMaxLength(100);
            builder.Property(v => v.TipoVariedad)
                   .HasColumnName("tipo_variedad")
                   .IsRequired(false)
                   .HasMaxLength(100);
            builder.Property(v => v.GrupoGenetico)
                   .HasColumnName("grupo_genetico")
                   .IsRequired(false)
                   .HasMaxLength(100);
            builder.Property(v => v.LineaGenetica)
                   .HasColumnName("linea_genetica")
                   .IsRequired(false)
                   .HasMaxLength(100);

            // Puedes agregar más configuraciones aquí
        }
    }
}
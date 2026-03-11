using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PlataformaDigital.Domain.Entities;
using PlataformaDigital.Domain.Enum;

namespace PlataformaDigital.Infra.Data.Configuration;

public class AssinanteConfiguration : IEntityTypeConfiguration<Assinante>
{
    public void Configure(EntityTypeBuilder<Assinante> builder)
    {
        builder.ToTable("Assinantes");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.NomeCompleto).IsRequired().HasMaxLength(200);
        builder.Property(x => x.Email).IsRequired().HasMaxLength(200);
        builder.Property(x => x.DataInicioAssinatura).IsRequired();
        builder.Property(x => x.Plano).IsRequired().HasConversion<int>();
        builder.Property(x => x.ValorMensal).IsRequired().HasPrecision(18, 2);
        builder.Property(x => x.Status).IsRequired().HasConversion<int>();
        builder.HasIndex(x => x.Email).IsUnique();
    }
}

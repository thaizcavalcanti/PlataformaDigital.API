using Microsoft.EntityFrameworkCore;
using PlataformaDigital.Domain.Entities;

namespace PlataformaDigital.Infra.Data.Contexts;

public class PlataformaDigitalContext : DbContext
{
    public PlataformaDigitalContext(DbContextOptions<PlataformaDigitalContext> options)
        : base(options)
    {
    }

    public DbSet<Assinante> Assinantes => Set<Assinante>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(PlataformaDigitalContext).Assembly);
    }
}

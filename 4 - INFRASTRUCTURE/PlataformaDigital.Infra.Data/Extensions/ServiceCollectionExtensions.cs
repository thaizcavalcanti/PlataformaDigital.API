using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PlataformaDigital.Domain.Interfaces.Repositories;
using PlataformaDigital.Infra.Data.Contexts;
using PlataformaDigital.Infra.Data.Repositories;

namespace PlataformaDigital.Infra.Data.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AdicionarInfraestrutura(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<PlataformaDigitalContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));
        services.AddScoped<IRepositorioAssinante, RepositorioAssinante>();
        return services;
    }
}

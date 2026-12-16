using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SGA.Application.Interfaces;
using SGA.Infrastructure.Data;
using SGA.Infrastructure.Repositories;

namespace SGA.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<SgaDbContext>(options =>
            options.UseSqlite(
                configuration.GetConnectionString("Sga"),
                sqlite => sqlite.MigrationsAssembly("SGA.Infrastructure")));

        services.AddScoped<IProjetoRepository, ProjetoRepository>();
        services.AddScoped<ITarefaRepository, TarefaRepository>();

        return services;
    }
}
using Microsoft.Extensions.DependencyInjection;
using SGA.Application.Services;

namespace SGA.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<ProjetoService>();
        services.AddScoped<TarefaService>();
        services.AddScoped<LixeiraService>();

        return services;
    }
}
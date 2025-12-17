using App.Infra.EfCore.Repositories;
using App.Services.Contracts.ArtInterfaces;
using Microsoft.Extensions.DependencyInjection;

namespace App.Infra.EfCore;

public static class EFCoreRegistry
{
    public static IServiceCollection AddRepository(this IServiceCollection services)
    {
        services.AddScoped<IArtRepository, ArtRepository>();
        return services;
    }
}

using App.Services.Contracts.Art;
using App.Services.Contracts.Message;
using App.Services.Services;
using Microsoft.Extensions.DependencyInjection;

namespace App.Services;

public static class AppServiceRegistry
{
    public static IServiceCollection AddAppServices(this IServiceCollection services)
    {
        services.AddScoped<IArtService, ArtService>();
        services.AddScoped<IMessageService, MessageService>();
        return services;
    }
}

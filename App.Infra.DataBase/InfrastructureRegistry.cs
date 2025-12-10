using App.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace App.Infra.DataBase;

public static class InfrastructureRegistry
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, SiteSettings siteSettings)
    {
        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(siteSettings.SqlConfigurations.ConnectionString)); // not working
        return services;
    }
}

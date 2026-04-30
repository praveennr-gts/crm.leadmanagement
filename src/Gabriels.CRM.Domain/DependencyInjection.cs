using Mapster;
using MapsterMapper;
using Microsoft.Extensions.DependencyInjection;

namespace Gabriels.CRM.Domain;

public static class DependencyInjection
{
    public static IServiceCollection AddDomain(this IServiceCollection services)
    {
        // Mapster — replaces AutoMapper 10 + Slapper.AutoMapper
        var config = TypeAdapterConfig.GlobalSettings;
        config.Scan(typeof(DependencyInjection).Assembly);
        services.AddSingleton(config);
        services.AddScoped<IMapper, ServiceMapper>();

        return services;
    }
}

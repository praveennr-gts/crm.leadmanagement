using Gabriels.CRM.Shared.Options;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Gabriels.CRM.Infrastructure.Messaging;

public static class DependencyInjection
{
    public static IServiceCollection AddMessaging(
        this IServiceCollection services,
        IConfiguration config)
    {
        var kafkaOpts = config.GetSection(KafkaOptions.SectionName).Get<KafkaOptions>() ?? new();

        services.AddSingleton<KafkaSink>(sp => new KafkaSink(kafkaOpts));

        return services;
    }
}

using Gabriels.CRM.Shared.ContextProviders;
using Gabriels.CRM.Shared.Options;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Gabriels.CRM.Shared;

public static class DependencyInjection
{
    public static IServiceCollection AddShared(this IServiceCollection services, IConfiguration config)
    {
        // Options — replaces all ConfigurationManager.AppSettings[] access
        services.Configure<CrmOptions>(config.GetSection(CrmOptions.SectionName));
        services.Configure<ElasticsearchOptions>(config.GetSection(ElasticsearchOptions.SectionName));
        services.Configure<KafkaOptions>(config.GetSection(KafkaOptions.SectionName));
        services.Configure<RedisOptions>(config.GetSection(RedisOptions.SectionName));
        services.Configure<JwtOptions>(config.GetSection(JwtOptions.SectionName));
        services.Configure<SamlOptions>(config.GetSection(SamlOptions.SectionName));
        services.Configure<StripeOptions>(config.GetSection(StripeOptions.SectionName));
        services.Configure<MicrosoftGraphOptions>(config.GetSection(MicrosoftGraphOptions.SectionName));
        services.Configure<SmtpOptions>(config.GetSection(SmtpOptions.SectionName));
        services.Configure<MonitorOptions>(config.GetSection(MonitorOptions.SectionName));
        services.Configure<ListingOptions>(config.GetSection(ListingOptions.SectionName));
        services.Configure<DatabaseOptions>(config.GetSection(DatabaseOptions.SectionName));
        services.Configure<AuthorizeNetOptions>(config.GetSection(AuthorizeNetOptions.SectionName));
        services.Configure<AdminApiOptions>(config.GetSection(AdminApiOptions.SectionName));

        // IMemoryCache — replaces HttpRuntime.Cache
        services.AddMemoryCache(o => o.SizeLimit = 10_000);

        // HTTP context accessor — replaces HttpContext.Current
        services.AddHttpContextAccessor();

        // Context providers — replace DynamicDataProviderFactory
        services.AddScoped<ICacheContextProvider, CacheContextProvider>();
        services.AddScoped<ICurrentUserProvider, CurrentUserProvider>();

        return services;
    }
}

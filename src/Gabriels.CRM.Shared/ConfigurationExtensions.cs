using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;

namespace Gabriels.CRM.Shared;

public static class ConfigurationExtensions
{
    /// <summary>
    /// Loads appsettings.Shared.json — the single file containing all shared infrastructure
    /// settings (Redis, Elasticsearch, Kafka, database connections).
    /// Loaded with lower priority than appsettings.json and environment variables,
    /// so per-project or environment overrides always win.
    /// Priority (highest → lowest): env vars → appsettings.{Env}.json → appsettings.json → appsettings.Shared.json
    /// </summary>
    public static IHostApplicationBuilder AddSharedConfiguration(
        this IHostApplicationBuilder builder)
    {
        builder.Configuration.AddJsonFile(
            "appsettings.Shared.json",
            optional: true,
            reloadOnChange: true);

        return builder;
    }
}

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using OpenTelemetry.Exporter;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using Serilog;
using Serilog.Events;
using Serilog.Formatting.Json;
using Serilog.Sinks.Elasticsearch;

namespace Gabriels.CRM.Shared.Logging;

public static class LoggingExtensions
{
    /// <summary>
    /// Configures Serilog replacing log4net from the legacy project.
    /// Sinks: Console (JSON), rolling File, Elasticsearch.
    /// Kafka sink is wired separately in Infrastructure.Messaging via Confluent.Kafka.
    /// </summary>
    public static IHostBuilder UseGabrielsSerilog(
        this IHostBuilder builder,
        string serviceName,
        string environment,
        string? elasticsearchUri = null)
    {
        return builder.UseSerilog((ctx, services, config) =>
        {
            config
                .MinimumLevel.Information()
                .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
                .MinimumLevel.Override("Microsoft.Hosting.Lifetime", LogEventLevel.Information)
                .MinimumLevel.Override("System", LogEventLevel.Warning)
                .Enrich.FromLogContext()
                .Enrich.WithMachineName()
                .Enrich.WithThreadId()
                .Enrich.WithProperty("Service", serviceName)
                .Enrich.WithProperty("Environment", environment)
                .WriteTo.Console(new JsonFormatter())
                .WriteTo.File(
                    new JsonFormatter(),
                    path: $"logs/{serviceName}-.log",
                    rollingInterval: RollingInterval.Day,
                    fileSizeLimitBytes: 50_000_000,
                    retainedFileCountLimit: 14);

            if (!string.IsNullOrEmpty(elasticsearchUri))
            {
                config.WriteTo.Elasticsearch(new ElasticsearchSinkOptions(new Uri(elasticsearchUri))
                {
                    AutoRegisterTemplate = true,
                    IndexFormat = $"crm-logs-{environment.ToLower()}-{{0:yyyy.MM.dd}}",
                    NumberOfReplicas = 1,
                    NumberOfShards = 5
                });
            }
        });
    }

    /// <summary>Configures OpenTelemetry tracing and metrics replacing the legacy manual instrumentation.</summary>
    public static IServiceCollection AddGabrielsOpenTelemetry(
        this IServiceCollection services,
        string serviceName,
        string? otlpEndpoint = null)
    {
        services.AddOpenTelemetry()
            .ConfigureResource(r => r.AddService(serviceName))
            .WithTracing(tracing =>
            {
                tracing
                    .AddAspNetCoreInstrumentation(o => o.RecordException = true)
                    .AddHttpClientInstrumentation();

                if (!string.IsNullOrEmpty(otlpEndpoint))
                    tracing.AddOtlpExporter(o => o.Endpoint = new Uri(otlpEndpoint));
                else
                    tracing.AddConsoleExporter();
            })
            .WithMetrics(metrics =>
            {
                metrics
                    .AddAspNetCoreInstrumentation()
                    .AddRuntimeInstrumentation()
                    .AddHttpClientInstrumentation();

                if (!string.IsNullOrEmpty(otlpEndpoint))
                    metrics.AddOtlpExporter(o => o.Endpoint = new Uri(otlpEndpoint));
                else
                    metrics.AddConsoleExporter();
            });

        return services;
    }
}

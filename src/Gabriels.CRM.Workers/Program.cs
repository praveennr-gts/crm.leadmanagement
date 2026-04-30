using Azure.Identity;
using Gabriels.CRM.Application;
using Gabriels.CRM.Domain;
using Gabriels.CRM.Infrastructure;
using Gabriels.CRM.Shared;
using Gabriels.CRM.Shared.Logging;
using Gabriels.CRM.Shared.Options;
using Gabriels.CRM.Workers.Workers;
using Microsoft.Extensions.Options;
using Microsoft.Graph;

var builder = Host.CreateApplicationBuilder(args);

// Shared infrastructure config (Redis, ES, Kafka, DB) — single source of truth
builder.AddSharedConfiguration();

builder.Services
    .AddShared(builder.Configuration)
    .AddDomain()
    .AddApplication()
    .AddInfrastructure(builder.Configuration);

// OpenTelemetry
builder.Services.AddGabrielsOpenTelemetry("Gabriels.CRM.Workers",
    builder.Configuration["OpenTelemetry:OtlpEndpoint"]);

// Microsoft Graph client (replaces EWS SDK)
builder.Services.AddSingleton(sp =>
{
    var opts = sp.GetRequiredService<IOptions<MicrosoftGraphOptions>>().Value;
    var credential = new ClientSecretCredential(
        opts.TenantId,
        opts.ClientId,
        opts.ClientSecret);
    return new GraphServiceClient(credential);
});

// Typed options
builder.Services.Configure<GoogleOptions>(builder.Configuration.GetSection(GoogleOptions.SectionName));

// Worker Services — replaces Topshelf Windows Service + Console App
builder.Services.AddHostedService<ContactMonitorWorker>();
builder.Services.AddHostedService<ExchangeSyncWorker>();
builder.Services.AddHostedService<GoogleSyncWorker>();

// Windows Service + systemd support
builder.Services.AddWindowsService(o => o.ServiceName = "Gabriels.CRM.Monitor");
builder.Services.AddSystemd();

var host = builder.Build();
await host.RunAsync();

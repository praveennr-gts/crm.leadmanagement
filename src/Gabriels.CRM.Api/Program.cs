using Asp.Versioning;
using Gabriels.CRM.Api.Hubs;
using Gabriels.CRM.Api.Middleware;
using Gabriels.CRM.Application;
using Gabriels.CRM.Domain;
using Gabriels.CRM.Infrastructure;
using Gabriels.CRM.Shared;
using Gabriels.CRM.Shared.Logging;
using Gabriels.CRM.Shared.Options;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.IdentityModel.Tokens;
using Scalar.AspNetCore;
using System.Text;
using System.Threading.RateLimiting;

var builder = WebApplication.CreateBuilder(args);

// Shared infrastructure config (Redis, ES, Kafka, DB) — single source of truth
builder.AddSharedConfiguration();

// Serilog — replaces log4net + Kafka/ES appenders
builder.Host.UseGabrielsSerilog(
    serviceName: "Gabriels.CRM.Api",
    environment: builder.Environment.EnvironmentName,
    elasticsearchUri: builder.Configuration["Elasticsearch:Uri"]);

// Options pattern — replaces all ConfigurationManager.AppSettings[] access
builder.Services
    .AddShared(builder.Configuration)
    .AddDomain()
    .AddApplication()
    .AddInfrastructure(builder.Configuration);

// OpenTelemetry — new observability capability
builder.Services.AddGabrielsOpenTelemetry(
    "Gabriels.CRM.Api",
    builder.Configuration["OpenTelemetry:OtlpEndpoint"]);

// Controllers
builder.Services.AddControllers();

// API Versioning
builder.Services.AddApiVersioning(o =>
{
    o.DefaultApiVersion = new ApiVersion(1, 0);
    o.AssumeDefaultVersionWhenUnspecified = true;
    o.ReportApiVersions = true;
}).AddApiExplorer(o =>
{
    o.GroupNameFormat = "'v'VVV";
    o.SubstituteApiVersionInUrl = true;
});

// OpenAPI + Scalar (replaces no docs in legacy)
builder.Services.AddOpenApi();

// Authentication (replaces Forms Auth + custom JWT + SAML handlers)
builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(o =>
    {
        o.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Secret"] ?? string.Empty))
        };
    });

builder.Services.AddAuthorization();

// Rate Limiting — replaces custom ThrottleAttribute (2s per user).
// NOTE: This is an in-process counter. In a load-balanced multi-instance deployment,
// each instance tracks its own count — a user hitting N instances can exceed the limit N×.
// For strict cluster-wide enforcement, replace with a Redis-backed counter
// (e.g. StackExchange.Redis INCR/EXPIRE or a library like FireLimiter).
builder.Services.AddRateLimiter(o =>
{
    o.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    o.AddSlidingWindowLimiter("per-user", opts =>
    {
        opts.PermitLimit = 1;
        opts.Window = TimeSpan.FromSeconds(2);
        opts.SegmentsPerWindow = 2;
        opts.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
        opts.QueueLimit = 5;
    });
});

// Output Caching — policies defined for public/anonymous endpoints (e.g. listing widgets, public search).
// Authenticated CRM endpoints do NOT use [OutputCache] — HybridCache in the MediatR pipeline
// handles server-side caching there, with proper per-user key isolation and tag-based invalidation.
builder.Services.AddOutputCache(o =>
{
    o.AddPolicy("contacts", p => p.Expire(TimeSpan.FromMinutes(2)).Tag("contacts"));
    o.AddPolicy("listings", p => p.Expire(TimeSpan.FromMinutes(5)).Tag("listings"));
});

// SignalR with Redis backplane — required for multi-server deployments.
// Without this, group messages (BroadcastToContext) only reach clients on the same server.
builder.Services.AddSignalR()
    .AddStackExchangeRedis(builder.Configuration["Redis:Configuration"] ?? "localhost:6379");

// Health Checks — new capability
builder.Services.AddHealthChecks()
    .AddSqlServer(
        builder.Configuration.GetConnectionString("CRM") ?? string.Empty,
        name: "sql-crm")
    .AddRedis(
        builder.Configuration["Redis:Configuration"] ?? "localhost:6379",
        name: "redis")
    .AddElasticsearch(
        builder.Configuration["Elasticsearch:Uri"] ?? "http://localhost:9200",
        name: "elasticsearch");

// CORS — replaces web.config Access-Control-Allow-* headers
builder.Services.AddCors(o =>
{
    o.AddPolicy("CrmPolicy", p => p
        .WithOrigins(builder.Configuration.GetSection("Cors:Origins").Get<string[]>() ?? [])
        .AllowAnyHeader()
        .AllowAnyMethod()
        .AllowCredentials());
});

// Global exception handler — replaces ApplicationServiceExceptionFilter
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

var app = builder.Build();

app.UseExceptionHandler();
app.UseHttpsRedirection();
app.UseCors("CrmPolicy");
app.UseRateLimiter();
app.UseOutputCache();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

// SignalR hub — same endpoint as legacy, updated package
app.MapHub<NotificationsHub>("/hubs/notifications");

// OpenAPI + Scalar interactive UI
app.MapOpenApi();
app.MapScalarApiReference(o =>
{
    o.Title = "Gabriels CRM API";
    o.Theme = ScalarTheme.Purple;
});

// Health checks endpoint
app.MapHealthChecks("/health");

app.Run();

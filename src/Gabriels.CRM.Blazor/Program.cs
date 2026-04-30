using Gabriels.CRM.Application;
using Gabriels.CRM.Blazor.Components;
using Gabriels.CRM.Infrastructure;
using Gabriels.CRM.Shared;
using Gabriels.CRM.Shared.Logging;
using Microsoft.AspNetCore.Authentication.Cookies;
using MudBlazor.Services;

var builder = WebApplication.CreateBuilder(args);

// Shared infrastructure config (Redis, ES, Kafka, DB) — single source of truth
builder.AddSharedConfiguration();

// Serilog replacing log4net
builder.Host.UseGabrielsSerilog(
    serviceName: "crm-blazor",
    environment: builder.Environment.EnvironmentName,
    elasticsearchUri: builder.Configuration["Elasticsearch:Uri"]);

// Shared kernel — options, ICurrentUserProvider, IHttpContextAccessor
builder.Services.AddShared(builder.Configuration);

// Application — MediatR, pipeline behaviors, FluentValidation
builder.Services.AddApplication();

// Infrastructure — Dapper repos, Redis, ES, Graph, Stripe
builder.Services.AddInfrastructure(builder.Configuration);

// Authentication — Cookie (replaces Web Forms FormsAuth) + SAML (Dotloop/XpressDocs)
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(o =>
    {
        o.LoginPath = "/login";
        o.LogoutPath = "/logout";
        o.ExpireTimeSpan = TimeSpan.FromMinutes(120);
        o.SlidingExpiration = true;
        o.Cookie.HttpOnly = true;
        o.Cookie.IsEssential = true;
    });

builder.Services.AddAuthorization();

// Redis-backed distributed session — AddInfrastructure() already registered
// AddStackExchangeRedisCache; do NOT add AddDistributedMemoryCache() here as it
// would override the Redis registration and silently fall back to in-memory storage.
builder.Services.AddSession(o =>
{
    o.IdleTimeout = TimeSpan.FromMinutes(120);
    o.Cookie.HttpOnly = true;
    o.Cookie.IsEssential = true;
});

// SignalR with Redis backplane — required for multi-server deployments.
// Without this, group messages (BroadcastToContext) only reach clients on the same server.
builder.Services.AddSignalR()
    .AddStackExchangeRedis(builder.Configuration["Redis:Configuration"] ?? "localhost:6379");

// MudBlazor UI components (replaces Web Forms DevExpress/Telerik)
builder.Services.AddMudServices();

// Blazor Server with interactive server rendering
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Health checks
builder.Services.AddHealthChecks()
    .AddSqlServer(builder.Configuration.GetConnectionString("CRM") ?? string.Empty, name: "sqlserver")
    .AddRedis(builder.Configuration["Redis:Configuration"] ?? "localhost:6379", name: "redis");

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();
app.UseSession();
app.UseAuthentication();
app.UseAuthorization();
app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.MapHealthChecks("/health");

app.Run();

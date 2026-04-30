using Elastic.Clients.Elasticsearch;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Infrastructure.Data;
using Gabriels.CRM.Infrastructure.Data.Repositories;
using Gabriels.CRM.Infrastructure.Elasticsearch;
using Gabriels.CRM.Infrastructure.Services;
using Gabriels.CRM.Shared.Options;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Gabriels.CRM.Infrastructure;

public static class DependencyInjection
{
    /// <summary>
    /// Replaces Autofac ModuleContainer (Gabriels.CRM.ModuleContainer) — all DAL registrations.
    /// Uses Microsoft.Extensions.DependencyInjection instead of Autofac modules.
    /// </summary>
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration config)
    {
        // Database connection factory — replaces SqlConnection in every DAL class
        services.AddScoped<IDbConnectionFactory, SqlConnectionFactory>();

        // IDbTransactionScope for TransactionBehavior
        services.AddScoped<IDbTransactionScope, SqlTransactionScope>();

        // Repositories — replaces all DAL interface implementations
        services.AddScoped<IContactRepository, ContactRepository>();
        services.AddScoped<ILeadRepository, LeadRepository>();
        services.AddScoped<IListingRepository, ListingRepository>();
        services.AddScoped<ICalendarRepository, CalendarRepository>();
        services.AddScoped<ITaskRepository, TaskRepository>();
        services.AddScoped<IDealsRepository, DealsRepository>();
        services.AddScoped<IWorkflowRepository, WorkflowRepository>();
        services.AddScoped<INotificationRepository, NotificationRepository>();
        services.AddScoped<IFilesRepository, FilesRepository>();
        services.AddScoped<IAuthRepository, AuthRepository>();
        services.AddScoped<IEmailRepository, EmailRepository>();
        services.AddScoped<ISearchRepository, SearchRepository>();
        services.AddScoped<IMarketingAutomationRepository, MarketingAutomationRepository>();
        services.AddScoped<IBrokerMiscRepository, BrokerMiscRepository>();
        services.AddScoped<IBrokerUserRepository, BrokerUserRepository>();
        services.AddScoped<IBrokerAgentRepository, BrokerAgentRepository>();
        services.AddScoped<IBrokerWebsiteSettingsRepository, BrokerWebsiteSettingsRepository>();
        services.AddScoped<IBrokerWebsiteRepository, BrokerWebsiteRepository>();
        services.AddScoped<IBrokerMlsRepository, BrokerMlsRepository>();
        services.AddScoped<ISupportRepository, SupportRepository>();
        services.AddScoped<IStatsRepository, StatsRepository>();
        services.AddScoped<IPaymentsRepository, PaymentsRepository>();
        services.AddScoped<ITemplatesRepository, TemplatesRepository>();
        services.AddScoped<ICampaignRepository, CampaignRepository>();
        services.AddScoped<IConfigurationRepository, ConfigurationRepository>();
        services.AddScoped<IUsersRepository, UsersRepository>();
        services.AddScoped<IWidgetsRepository, WidgetsRepository>();
        services.AddScoped<IPrintOrdersRepository, PrintOrdersRepository>();
        services.AddScoped<IMobileRepository, MobileRepository>();
        services.AddScoped<ICustomerServiceRepository, CustomerServiceRepository>();
        services.AddScoped<IUnsubscribeRepository, UnsubscribeRepository>();
        services.AddScoped<IAgentWebsiteRepository, AgentWebsiteRepository>();
        services.AddScoped<IServiceProvidersRepository, ServiceProvidersRepository>();
        services.AddScoped<IReportsRepository, ReportsRepository>();
        services.AddScoped<ISiteSettingsRepository, SiteSettingsRepository>();
        services.AddScoped<IListingDocumentsRepository, ListingDocumentsRepository>();
        services.AddScoped<IProjectsRepository, ProjectsRepository>();
        services.AddScoped<IUtilityRepository, UtilityRepository>();
        services.AddScoped<IMediaCarouselRepository, MediaCarouselRepository>();
        services.AddScoped<INavigationRepository, NavigationRepository>();
        services.AddScoped<IContentManagementRepository, ContentManagementRepository>();
        services.AddScoped<IStyleManagementRepository, StyleManagementRepository>();
        services.AddScoped<ISyncRepository, SyncRepository>();
        services.AddScoped<ISyncTokenRepository, SyncTokenRepository>();

        // Elasticsearch 8.x client (replaces NEST 7.x ElasticSearchClientProvider)
        services.AddSingleton(sp =>
        {
            var opts = sp.GetRequiredService<Microsoft.Extensions.Options.IOptions<ElasticsearchOptions>>().Value;
            return ElasticSearchClientFactory.Create(opts);
        });

        // ES repositories
        services.AddScoped(typeof(IElasticSearchRepository<>), typeof(GenericElasticSearchRepository<>));

        // Redis caching (replaces HttpRuntime.Cache + SQL Server sessions)
        var redisOpts = config.GetSection(RedisOptions.SectionName).Get<RedisOptions>() ?? new();
        services.AddStackExchangeRedisCache(o =>
        {
            o.Configuration = redisOpts.Configuration;
            o.InstanceName = redisOpts.InstanceName;
        });

        // HybridCache — .NET 9 built-in L1+L2 cache
        services.AddHybridCache();

        // HTTP clients with Polly resilience (replaces RestSharp)
        services.AddHttpClient("default")
            .AddStandardResilienceHandler();

        // Microsoft Graph (replaces EWS SDK)
        services.AddScoped<IGraphService, GraphService>();

        // Payment processors
        services.AddScoped<IStripeService, StripeService>();
        services.AddScoped<IAuthorizeNetService, AuthorizeNetService>();

        return services;
    }
}

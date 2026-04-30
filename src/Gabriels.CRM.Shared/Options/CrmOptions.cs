namespace Gabriels.CRM.Shared.Options;

public sealed class CrmOptions
{
    public const string SectionName = "Crm";
    public int SqlTimeout { get; init; } = 30;
    public int SqlApiTimeout { get; init; } = 120;
    public int LogsPerPage { get; init; } = 50;
}

public sealed class ElasticsearchOptions
{
    public const string SectionName = "Elasticsearch";
    public string Uri { get; init; } = "http://localhost:9200";
    public string IndexPrefix { get; init; } = "crm";
    public string DefaultAlias { get; init; } = string.Empty;
    public string? Username { get; init; }
    public string? Password { get; init; }
}

public sealed class KafkaOptions
{
    public const string SectionName = "Kafka";
    public string BootstrapServers { get; init; } = "localhost:9092";
    public string Topic { get; init; } = "velocity_app_topic";
}

public sealed class RedisOptions
{
    public const string SectionName = "Redis";
    public string Configuration { get; init; } = "localhost:6379";
    public string InstanceName { get; init; } = "crm:";
}

public sealed class JwtOptions
{
    public const string SectionName = "Jwt";
    public string Issuer { get; init; } = string.Empty;
    public string Audience { get; init; } = string.Empty;
    public string Secret { get; init; } = string.Empty;
    public int ExpiryMinutes { get; init; } = 60;
}

public sealed class SamlOptions
{
    public const string SectionName = "Saml";
    public string IdpMetadataUrl { get; init; } = string.Empty;
    public string EntityId { get; init; } = string.Empty;
}

public sealed class StripeOptions
{
    public const string SectionName = "Stripe";
    public string ApiKey { get; init; } = string.Empty;
    public string WebhookSecret { get; init; } = string.Empty;
}

public sealed class MicrosoftGraphOptions
{
    public const string SectionName = "MicrosoftGraph";
    public string TenantId { get; init; } = string.Empty;
    public string ClientId { get; init; } = string.Empty;
    public string ClientSecret { get; init; } = string.Empty;
    public int DefaultWebsiteId { get; init; } = 1;
    public int DefaultContextId { get; init; } = 1;
    public int SyncIntervalSeconds { get; init; } = 300;
}

public sealed class GoogleOptions
{
    public const string SectionName = "Google";
    public string ClientId { get; init; } = string.Empty;
    public string ClientSecret { get; init; } = string.Empty;
    // Gmail, Calendar, People API combined scope list
    public string[] Scopes { get; init; } =
    [
        "https://www.googleapis.com/auth/calendar",
        "https://www.googleapis.com/auth/contacts",
        "https://mail.google.com/"
    ];
    public int SyncIntervalSeconds { get; init; } = 300;
    public int DefaultWebsiteId { get; init; } = 1;
    public int DefaultContextId { get; init; } = 1;
}

public sealed class SmtpOptions
{
    public const string SectionName = "Smtp";
    public string Host { get; init; } = string.Empty;
    public int Port { get; init; } = 587;
    public string From { get; init; } = string.Empty;
    public string? Username { get; init; }
    public string? Password { get; init; }
    public bool UseSsl { get; init; } = true;
}

public sealed class MonitorOptions
{
    public const string SectionName = "Monitor";
    public string ServiceId { get; init; } = "crm-monitor";
    public int ActionBlockBoundedCapacity { get; init; } = 100;
    public int ProcessPendingContactsIntervalSeconds { get; init; } = 30;
}

public sealed class ListingOptions
{
    public const string SectionName = "Listing";
    public int BWSwebsiteIdStartsFrom { get; init; } = 0;
    public int GtsWebsiteIdBWS { get; init; } = 0;
}

public sealed class DatabaseOptions
{
    public const string SectionName = "Database";
    public string CrmConnectionString { get; init; } = string.Empty;
    public string ListingsConnectionString { get; init; } = string.Empty;
    public string ListingAlertConnectionString { get; init; } = string.Empty;
}

public sealed class AuthorizeNetOptions
{
    public const string SectionName = "AuthorizeNet";
    public string ApiLoginId { get; init; } = string.Empty;
    public string TransactionKey { get; init; } = string.Empty;
    public bool UseSandbox { get; init; } = true;
}

public sealed class AdminApiOptions
{
    public const string SectionName = "AdminApi";
    public string BaseUrl { get; init; } = string.Empty;
}

using Gabriels.CRM.Domain.Entities.Account;

namespace Gabriels.CRM.Domain.Interfaces;

public interface IBrokerWebsiteSettingsRepository
{
    Task<string?> GetSeoAsync(int idWebsite, CancellationToken ct = default);
    Task SetSeoAsync(int idWebsite, string seoJson, CancellationToken ct = default);
    Task<string?> GetGoogleAnalyticsAsync(int idWebsite, CancellationToken ct = default);
    Task SetGoogleAnalyticsAsync(int idWebsite, string? googleAnalyticsTagId, CancellationToken ct = default);
    Task<string?> GetGoogleTagManagerAsync(int idWebsite, CancellationToken ct = default);
    Task SetGoogleTagManagerAsync(int idWebsite, string? googleTagManagerId, CancellationToken ct = default);
    Task<string?> GetGoogleMapsAsync(int idWebsite, CancellationToken ct = default);
    Task SetGoogleMapsAsync(int idWebsite, string? googleMapsApiKey, CancellationToken ct = default);
    Task<BrokerDomainStatus?> GetDomainNameAsync(int idWebsite, CancellationToken ct = default);
    Task SetDomainNameAsync(int idWebsite, string domainName, CancellationToken ct = default);
    Task<BrokerDomainStatus?> GetDomainStatusAsync(int idWebsite, CancellationToken ct = default);
    Task<BrokerSslStatus?> GetSslStatusAsync(int idWebsite, CancellationToken ct = default);
    Task SetSslCertificateAsync(int idWebsite, bool isSslAdded, CancellationToken ct = default);
    Task<BrokerSslStatus?> GetSslTicketStatusAsync(int idWebsite, CancellationToken ct = default);
}

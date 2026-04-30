namespace Gabriels.CRM.Domain.Interfaces;

public interface IAgentWebsiteRepository
{
    Task<bool> IsPublishButtonEnabledAsync(int idAppUser, int idWebsite, CancellationToken ct = default);
    Task<bool> IsPurchaseButtonEnabledAsync(int idAppUser, int idWebsite, CancellationToken ct = default);
    Task PublishAsync(int idAppUser, int idWebsite, CancellationToken ct = default);
    Task<DateTime?> GetLastPublishDateAsync(int idAppUser, int idWebsite, CancellationToken ct = default);
}

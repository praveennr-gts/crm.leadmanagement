using Gabriels.CRM.Domain.Entities.Dashboard;

namespace Gabriels.CRM.Domain.Interfaces;

public interface IMarketingAutomationRepository
{
    Task<MarketingAutomationSettings?> GetSettingsAsync(int idAppUser, CancellationToken ct = default);
    Task SaveSettingsAsync(int idAppUser, string settingsJson, CancellationToken ct = default);
}

namespace Gabriels.CRM.Domain.Interfaces;

public interface ISiteSettingsRepository
{
    Task<string?> GetAsync(int idAppUser, int idWebsite, CancellationToken ct = default);
    Task UpdateAsync(int idAppUser, int idWebsite, string settingsJson, CancellationToken ct = default);
    Task<string?> GetContextSettingsAsync(int idAppUser, int idWebsite, int idContext, CancellationToken ct = default);
    Task UpdateContextSettingsAsync(int idAppUser, int idWebsite, int idContext, string settingsJson, CancellationToken ct = default);
    Task<string?> GetNotificationPreferencesAsync(int idAppUser, int idWebsite, CancellationToken ct = default);
    Task UpdateNotificationPreferencesAsync(int idAppUser, int idWebsite, string preferencesJson, CancellationToken ct = default);
    Task<string?> GetQuickLinksAsync(int idAppUser, int idWebsite, CancellationToken ct = default);
    Task UpdateQuickLinksAsync(int idAppUser, int idWebsite, string quickLinksJson, CancellationToken ct = default);
    Task<string?> GetUserConfigurationAsync(int idAppUser, int idWebsite, CancellationToken ct = default);
    Task<string?> GetDefaultConfigurationAsync(int idWebsite, CancellationToken ct = default);
}

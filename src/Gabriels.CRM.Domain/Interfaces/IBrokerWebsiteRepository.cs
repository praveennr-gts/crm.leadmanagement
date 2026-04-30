using Gabriels.CRM.Domain.Entities.Account;
using Gabriels.CRM.Domain.Entities.AgentWebsite;

namespace Gabriels.CRM.Domain.Interfaces;

public interface IBrokerWebsiteRepository
{
    Task<bool> IsPublishButtonEnabledAsync(int idWebsite, CancellationToken ct = default);
    Task<bool> IsPurchaseButtonEnabledAsync(int idWebsite, CancellationToken ct = default);
    Task<bool> IsLaunchButtonEnabledAsync(int idWebsite, CancellationToken ct = default);
    Task PublishAsync(int idWebsite, CancellationToken ct = default);
    Task LaunchAsync(int idWebsite, CancellationToken ct = default);
    Task<DateTime?> GetLastPublishDateAsync(int idWebsite, CancellationToken ct = default);
    Task<BrokerLaunchInfo?> GetLaunchInfoAsync(int idWebsite, CancellationToken ct = default);
    Task<BrokerTrialPeriod?> GetTrialPeriodAsync(int idWebsite, CancellationToken ct = default);
    Task SaveTrialPeriodAsync(int idWebsite, int trialDays, DateOnly? trialEndDate, CancellationToken ct = default);
    Task<string?> GetFooterTextAsync(int idWebsite, CancellationToken ct = default);
    Task SetFooterTextAsync(int idWebsite, string footerText, CancellationToken ct = default);
    Task<IReadOnlyList<HomePageTemplate>> GetHomePageTemplatesAsync(int idWebsite, int? idCategory, CancellationToken ct = default);
    Task<HomePageTemplate?> GetHomePageTemplateByIdAsync(int idWebsite, int idTemplate, CancellationToken ct = default);
    Task<int> SaveHomePageTemplateAsync(int idWebsite, string templateJson, CancellationToken ct = default);
    Task SetActiveHomePageTemplateAsync(int idWebsite, int idTemplate, CancellationToken ct = default);
    Task RemoveHomePageTemplateAsync(int idWebsite, int idTemplate, CancellationToken ct = default);
    Task<string?> GetStyleGuideAsync(int idWebsite, CancellationToken ct = default);
    Task SetStyleGuideAsync(int idWebsite, string styleGuideJson, CancellationToken ct = default);
    Task<string?> GetStyleSectionAsync(int idWebsite, CancellationToken ct = default);
    Task SetStyleSectionAsync(int idWebsite, string styleSectionJson, CancellationToken ct = default);
    Task<bool> IsSetupCompletedAsync(int idWebsite, CancellationToken ct = default);
    Task MarkSetupCompletedAsync(int idWebsite, CancellationToken ct = default);
    Task SaveAddressAsync(int idWebsite, string address, string city, string state, string zipcode, CancellationToken ct = default);
}

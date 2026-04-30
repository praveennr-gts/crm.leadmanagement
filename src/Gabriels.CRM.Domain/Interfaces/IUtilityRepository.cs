using Gabriels.CRM.Domain.Entities.Utility;

namespace Gabriels.CRM.Domain.Interfaces;

public interface IUtilityRepository
{
    Task<string?> PreviewEmailTemplateAsync(int? idTemplate, int? idContact, string? html, int idWebsite, CancellationToken ct = default);
    Task<string?> PreviewGeneratedTemplateAsync(int? idTemplate, int? idContact, string? html, int idWebsite, CancellationToken ct = default);
    Task<CampaignEmailPreview?> GetCampaignEmailByIdAsync(int idCampaignEmail, int idWebsite, CancellationToken ct = default);
    Task<string?> GenerateTemplateAsync(int idTemplate, int? idContact, string? dataJson, int idWebsite, CancellationToken ct = default);
    Task ProcessPdfBrochureAsync(int idListing, string? optionsJson, int idWebsite, CancellationToken ct = default);
    Task EmailPdfBrochureAsync(int idListing, string? optionsJson, int idWebsite, int idAppUser, CancellationToken ct = default);
    Task SharePdfBrochureAsync(int idListing, string? optionsJson, int idWebsite, CancellationToken ct = default);
    Task TempStorePdfBrochureAsync(int idListing, string? optionsJson, int idWebsite, CancellationToken ct = default);
    Task<string?> ConvertToImageAsync(string html, string? optionsJson, int idWebsite, CancellationToken ct = default);
    Task SendTestEmailAsync(string toEmail, int idTemplate, int? idContact, int idAppUser, int idWebsite, CancellationToken ct = default);
    Task<IReadOnlyList<DomainCheckResult>> CheckDomainNamesAsync(string[] domainNames, int idWebsite, CancellationToken ct = default);
    Task<SocialCounts?> GetCampaignSocialCountsAsync(int idCampaign, int idWebsite, CancellationToken ct = default);
    Task<string?> PreviewListingAlertResultsAsync(string filtersJson, int idWebsite, CancellationToken ct = default);
    Task SubmitMarketingRequestAsync(string requestJson, int idAppUser, int idWebsite, CancellationToken ct = default);
    Task CompleteBetaSiteCmsSetupAsync(int idWebsite, string? optionsJson, CancellationToken ct = default);
    Task CompleteBetaSiteSetupAsync(int idWebsite, string? optionsJson, CancellationToken ct = default);
    Task ConfigureAdminSetupAsync(int idWebsite, string? optionsJson, CancellationToken ct = default);
    Task<int> GenerateIdWebsiteAsync(int idWebsite, string? optionsJson, CancellationToken ct = default);
}

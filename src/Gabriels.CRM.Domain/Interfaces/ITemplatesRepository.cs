using Gabriels.CRM.Domain.Entities.Templates;

namespace Gabriels.CRM.Domain.Interfaces;

public interface ITemplatesRepository
{
    Task<IReadOnlyList<EmailTemplate>> GetEmailTemplatesAsync(string? tag, int idWebsite, CancellationToken ct = default);
    Task<EmailTemplate?> GetEmailTemplateByIdAsync(int idTemplate, CancellationToken ct = default);
    Task<int> AddEmailTemplateAsync(string templateJson, int idWebsite, CancellationToken ct = default);
    Task UpdateEmailTemplateAsync(int idTemplate, string templateJson, CancellationToken ct = default);
    Task DeleteEmailTemplateAsync(int idTemplate, CancellationToken ct = default);
    Task<IReadOnlyList<EmailTemplateGroup>> GetEmailTemplateGroupsAsync(int idWebsite, CancellationToken ct = default);
    Task MoveEmailTemplateGroupAsync(int idTemplate, int idGroup, CancellationToken ct = default);
    Task<string?> GetEmailTemplateListingSectionAsync(int idWebsite, CancellationToken ct = default);
    Task<IReadOnlyList<string>> GetEmailSubjectInvalidTermsAsync(CancellationToken ct = default);
    Task<string?> GetTemplateFooterHtmlAsync(int idWebsite, CancellationToken ct = default);
    Task<IReadOnlyList<EmailTemplate>> GetFavoriteTemplatesAsync(int idWebsite, CancellationToken ct = default);
    Task SetFavoriteEmailTemplateAsync(int idTemplate, bool isFavorite, int idWebsite, CancellationToken ct = default);
    Task<IReadOnlyList<Template>> GetTemplatesAsync(string? type, int idWebsite, CancellationToken ct = default);
    Task<Template?> GetTemplateByIdAsync(int idTemplate, CancellationToken ct = default);
    Task<int> AddTemplateAsync(string templateJson, int idWebsite, CancellationToken ct = default);
    Task UpdateTemplateAsync(int idTemplate, string templateJson, CancellationToken ct = default);
    Task DeleteTemplateAsync(int idTemplate, CancellationToken ct = default);
    Task<IReadOnlyList<TemplateTag>> GetTemplatesTagsAsync(int idWebsite, CancellationToken ct = default);
    Task<IReadOnlyList<ThemeItem>> GetThemesAsync(CancellationToken ct = default);
    Task<IReadOnlyList<TemplateDraft>> GetDraftsAsync(int idWebsite, CancellationToken ct = default);
    Task<int> SaveDraftAsync(string draftJson, int idWebsite, CancellationToken ct = default);
    Task DeleteDraftsAsync(int[] idDrafts, CancellationToken ct = default);
    Task<TemplateShareOption?> GetShareOptionAsync(int idTemplate, CancellationToken ct = default);
    Task SetShareOptionAsync(int idTemplate, int shareOption, int[]? idTargets, CancellationToken ct = default);
    Task<IReadOnlyList<CrossMarketingTemplate>> GetCrossMarketingWebsiteTemplatesAsync(int idWebsite, CancellationToken ct = default);
    Task EnableCrossMarketingTemplatesAsync(int[] idTemplates, bool enabled, int idWebsite, CancellationToken ct = default);
}

using Gabriels.CRM.Domain.Entities.Configuration;
using Gabriels.CRM.Domain.Entities.Contacts;
using Gabriels.CRM.Domain.Entities.Leads;

namespace Gabriels.CRM.Domain.Interfaces;

public interface IConfigurationRepository
{
    Task<string?> GetValidatorConfigurationAsync(int idWebsite, CancellationToken ct = default);
    Task<string?> GetDocuSignConfigurationAsync(int idWebsite, CancellationToken ct = default);
    Task<IReadOnlyList<ConfigurationItem>> GetMenuLinksAsync(int idWebsite, CancellationToken ct = default);
    Task<string?> GetCampaignEmailLimitsAsync(int idWebsite, CancellationToken ct = default);
    Task<string?> GetListingEnhancementConfigurationAsync(int idWebsite, CancellationToken ct = default);
    Task<string?> GetDashboardWidgetsConfigurationAsync(int idWebsite, CancellationToken ct = default);
    Task<string?> GetLeadSummaryConfigurationAsync(int idWebsite, CancellationToken ct = default);
    Task<string?> GetWidgetsStatsConfigurationAsync(int idWebsite, CancellationToken ct = default);
    Task<string?> GetDuplicatedContactsWidgetConfigurationAsync(int idWebsite, CancellationToken ct = default);
    Task<string?> GetDuplicatedContactsNotificationWidgetConfigurationAsync(int idWebsite, CancellationToken ct = default);
    Task<string?> GetRecentInquiriesWidgetConfigurationAsync(int idWebsite, CancellationToken ct = default);
    Task<string?> GetSalesPipelineWidgetConfigurationAsync(int idWebsite, CancellationToken ct = default);
    Task<string?> GetCalendarEventsWidgetConfigurationAsync(int idWebsite, CancellationToken ct = default);
    Task<string?> GetNewListingsWidgetConfigurationAsync(int idWebsite, CancellationToken ct = default);
    Task<string?> GetMarketPulseWidgetConfigurationAsync(int idWebsite, CancellationToken ct = default);
    Task<string?> GetNewsWidgetConfigurationAsync(int idWebsite, CancellationToken ct = default);
    Task<IReadOnlyList<ContactManagerColumn>> GetContactManagerColumnsConfigurationAsync(int idWebsite, CancellationToken ct = default);
    Task<IReadOnlyList<Lookup>> GetPropertyTypesAsync(CancellationToken ct = default);
    Task<IReadOnlyList<Lookup>> GetLifeStylesAsync(CancellationToken ct = default);
    Task<IReadOnlyList<Lookup>> GetChannelsAsync(CancellationToken ct = default);
    Task<IReadOnlyList<Lookup>> GetClientCustomerTypesAsync(CancellationToken ct = default);
    Task<IReadOnlyList<Lookup>> GetPropertyDescriptionTypesAsync(CancellationToken ct = default);
    Task<string?> GetContactSecondaryOwnerConfigurationAsync(int idWebsite, CancellationToken ct = default);
    Task<string?> GetFollowUpLeadConfigurationAsync(int idWebsite, CancellationToken ct = default);
    Task<IReadOnlyList<ContactStatus>> GetContactStatusesAsync(CancellationToken ct = default);
    Task<IReadOnlyList<Lookup>> GetPropertyPurposesAsync(CancellationToken ct = default);
    Task<IReadOnlyList<Lookup>> GetContactTitlesAsync(CancellationToken ct = default);
    Task<IReadOnlyList<Lookup>> GetUserStatusesAsync(CancellationToken ct = default);
    Task<IReadOnlyList<Lookup>> GetBuyerTypesAsync(CancellationToken ct = default);
    Task<IReadOnlyList<Lookup>> GetListingEntryTypesAsync(CancellationToken ct = default);
    Task<IReadOnlyList<Lookup>> GetAlertTypesAsync(CancellationToken ct = default);
    Task<IReadOnlyList<LevelOfInterest>> GetLevelOfInterestAsync(CancellationToken ct = default);
    Task<IReadOnlyList<LeadType>> GetLeadTypeByContextAsync(int idWebsite, int contextId, CancellationToken ct = default);
    Task<IReadOnlyList<Lookup>> GetPhoneTypesAsync(CancellationToken ct = default);
    Task<IReadOnlyList<Lookup>> GetSSLTicketStatusTypesAsync(CancellationToken ct = default);
    Task<IReadOnlyList<Lookup>> GetHomePageTemplateCategoriesAsync(CancellationToken ct = default);
    Task<IReadOnlyList<Lookup>> GetRegisterUserCitiesAsync(CancellationToken ct = default);
    Task<IReadOnlyList<Lookup>> GetPaymentTypesAsync(CancellationToken ct = default);
    Task UpdateConfigurationAsync(string key, string value, CancellationToken ct = default);
}

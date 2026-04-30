using Dapper;
using Gabriels.CRM.Domain.Entities.Configuration;
using Gabriels.CRM.Domain.Entities.Contacts;
using Gabriels.CRM.Domain.Entities.Leads;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Options;
using Microsoft.Extensions.Options;

namespace Gabriels.CRM.Infrastructure.Data.Repositories;

public sealed class ConfigurationRepository(
    IDbConnectionFactory connectionFactory,
    IOptions<CrmOptions> opts) : IConfigurationRepository
{
    private readonly int _timeout = opts.Value.SqlTimeout;

    public async Task<string?> GetValidatorConfigurationAsync(int idWebsite, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        return await conn.ExecuteScalarAsync<string>("usp_CRM_GetValidatorConfiguration", new { IdWebsite = idWebsite }, commandType: System.Data.CommandType.StoredProcedure, commandTimeout: _timeout);
    }

    public async Task<string?> GetDocuSignConfigurationAsync(int idWebsite, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        return await conn.ExecuteScalarAsync<string>("usp_CRM_GetDocuSignConfiguration", new { IdWebsite = idWebsite }, commandType: System.Data.CommandType.StoredProcedure, commandTimeout: _timeout);
    }

    public async Task<IReadOnlyList<ConfigurationItem>> GetMenuLinksAsync(int idWebsite, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        var results = await conn.QueryAsync<ConfigurationItem>("usp_CRM_GetMenuLinks", new { IdWebsite = idWebsite }, commandType: System.Data.CommandType.StoredProcedure, commandTimeout: _timeout);
        return results.ToList().AsReadOnly();
    }

    public async Task<string?> GetCampaignEmailLimitsAsync(int idWebsite, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        return await conn.ExecuteScalarAsync<string>("usp_CRM_GetCampaignEmailLimits", new { IdWebsite = idWebsite }, commandType: System.Data.CommandType.StoredProcedure, commandTimeout: _timeout);
    }

    public async Task<string?> GetListingEnhancementConfigurationAsync(int idWebsite, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        return await conn.ExecuteScalarAsync<string>("usp_CRM_GetListingEnhancementConfiguration", new { IdWebsite = idWebsite }, commandType: System.Data.CommandType.StoredProcedure, commandTimeout: _timeout);
    }

    public async Task<string?> GetDashboardWidgetsConfigurationAsync(int idWebsite, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        return await conn.ExecuteScalarAsync<string>("usp_CRM_GetDashboardWidgetsConfiguration", new { IdWebsite = idWebsite }, commandType: System.Data.CommandType.StoredProcedure, commandTimeout: _timeout);
    }

    public async Task<string?> GetLeadSummaryConfigurationAsync(int idWebsite, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        return await conn.ExecuteScalarAsync<string>("usp_CRM_GetLeadSummaryConfiguration", new { IdWebsite = idWebsite }, commandType: System.Data.CommandType.StoredProcedure, commandTimeout: _timeout);
    }

    public async Task<string?> GetWidgetsStatsConfigurationAsync(int idWebsite, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        return await conn.ExecuteScalarAsync<string>("usp_CRM_GetWidgetsStatsConfiguration", new { IdWebsite = idWebsite }, commandType: System.Data.CommandType.StoredProcedure, commandTimeout: _timeout);
    }

    public async Task<string?> GetDuplicatedContactsWidgetConfigurationAsync(int idWebsite, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        return await conn.ExecuteScalarAsync<string>("usp_CRM_GetDuplicatedContactsWidgetConfiguration", new { IdWebsite = idWebsite }, commandType: System.Data.CommandType.StoredProcedure, commandTimeout: _timeout);
    }

    public async Task<string?> GetDuplicatedContactsNotificationWidgetConfigurationAsync(int idWebsite, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        return await conn.ExecuteScalarAsync<string>("usp_CRM_GetDuplicatedContactsNotificationWidgetConfiguration", new { IdWebsite = idWebsite }, commandType: System.Data.CommandType.StoredProcedure, commandTimeout: _timeout);
    }

    public async Task<string?> GetRecentInquiriesWidgetConfigurationAsync(int idWebsite, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        return await conn.ExecuteScalarAsync<string>("usp_CRM_GetRecentInquiriesWidgetConfiguration", new { IdWebsite = idWebsite }, commandType: System.Data.CommandType.StoredProcedure, commandTimeout: _timeout);
    }

    public async Task<string?> GetSalesPipelineWidgetConfigurationAsync(int idWebsite, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        return await conn.ExecuteScalarAsync<string>("usp_CRM_GetSalesPipelineWidgetConfiguration", new { IdWebsite = idWebsite }, commandType: System.Data.CommandType.StoredProcedure, commandTimeout: _timeout);
    }

    public async Task<string?> GetCalendarEventsWidgetConfigurationAsync(int idWebsite, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        return await conn.ExecuteScalarAsync<string>("usp_CRM_GetCalendarEventsWidgetConfiguration", new { IdWebsite = idWebsite }, commandType: System.Data.CommandType.StoredProcedure, commandTimeout: _timeout);
    }

    public async Task<string?> GetNewListingsWidgetConfigurationAsync(int idWebsite, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        return await conn.ExecuteScalarAsync<string>("usp_CRM_GetNewListingsWidgetConfiguration", new { IdWebsite = idWebsite }, commandType: System.Data.CommandType.StoredProcedure, commandTimeout: _timeout);
    }

    public async Task<string?> GetMarketPulseWidgetConfigurationAsync(int idWebsite, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        return await conn.ExecuteScalarAsync<string>("usp_CRM_GetMarketPulseWidgetConfiguration", new { IdWebsite = idWebsite }, commandType: System.Data.CommandType.StoredProcedure, commandTimeout: _timeout);
    }

    public async Task<string?> GetNewsWidgetConfigurationAsync(int idWebsite, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        return await conn.ExecuteScalarAsync<string>("usp_CRM_GetNewsWidgetConfiguration", new { IdWebsite = idWebsite }, commandType: System.Data.CommandType.StoredProcedure, commandTimeout: _timeout);
    }

    public async Task<IReadOnlyList<ContactManagerColumn>> GetContactManagerColumnsConfigurationAsync(int idWebsite, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        var results = await conn.QueryAsync<ContactManagerColumn>("usp_CRM_GetContactManagerColumnsConfiguration", new { IdWebsite = idWebsite }, commandType: System.Data.CommandType.StoredProcedure, commandTimeout: _timeout);
        return results.ToList().AsReadOnly();
    }

    public async Task<IReadOnlyList<Lookup>> GetPropertyTypesAsync(CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        var results = await conn.QueryAsync<Lookup>("usp_CRM_GetPropertyTypes", commandType: System.Data.CommandType.StoredProcedure, commandTimeout: _timeout);
        return results.ToList().AsReadOnly();
    }

    public async Task<IReadOnlyList<Lookup>> GetLifeStylesAsync(CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        var results = await conn.QueryAsync<Lookup>("usp_CRM_GetLifeStyles", commandType: System.Data.CommandType.StoredProcedure, commandTimeout: _timeout);
        return results.ToList().AsReadOnly();
    }

    public async Task<IReadOnlyList<Lookup>> GetChannelsAsync(CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        var results = await conn.QueryAsync<Lookup>("usp_CRM_GetChannels", commandType: System.Data.CommandType.StoredProcedure, commandTimeout: _timeout);
        return results.ToList().AsReadOnly();
    }

    public async Task<IReadOnlyList<Lookup>> GetClientCustomerTypesAsync(CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        var results = await conn.QueryAsync<Lookup>("usp_CRM_GetClientCustomerTypes", commandType: System.Data.CommandType.StoredProcedure, commandTimeout: _timeout);
        return results.ToList().AsReadOnly();
    }

    public async Task<IReadOnlyList<Lookup>> GetPropertyDescriptionTypesAsync(CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        var results = await conn.QueryAsync<Lookup>("usp_CRM_GetPropertyDescriptionTypes", commandType: System.Data.CommandType.StoredProcedure, commandTimeout: _timeout);
        return results.ToList().AsReadOnly();
    }

    public async Task<string?> GetContactSecondaryOwnerConfigurationAsync(int idWebsite, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        return await conn.ExecuteScalarAsync<string>("usp_CRM_GetContactSecondaryOwnerConfiguration", new { IdWebsite = idWebsite }, commandType: System.Data.CommandType.StoredProcedure, commandTimeout: _timeout);
    }

    public async Task<string?> GetFollowUpLeadConfigurationAsync(int idWebsite, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        return await conn.ExecuteScalarAsync<string>("usp_CRM_GetFollowUpLeadConfiguration", new { IdWebsite = idWebsite }, commandType: System.Data.CommandType.StoredProcedure, commandTimeout: _timeout);
    }

    public async Task<IReadOnlyList<ContactStatus>> GetContactStatusesAsync(CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        var results = await conn.QueryAsync<ContactStatus>("usp_CRM_GetContactStatuses", commandType: System.Data.CommandType.StoredProcedure, commandTimeout: _timeout);
        return results.ToList().AsReadOnly();
    }

    public async Task<IReadOnlyList<Lookup>> GetPropertyPurposesAsync(CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        var results = await conn.QueryAsync<Lookup>("usp_CRM_GetPropertyPurposes", commandType: System.Data.CommandType.StoredProcedure, commandTimeout: _timeout);
        return results.ToList().AsReadOnly();
    }

    public async Task<IReadOnlyList<Lookup>> GetContactTitlesAsync(CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        var results = await conn.QueryAsync<Lookup>("usp_CRM_GetContactTitles", commandType: System.Data.CommandType.StoredProcedure, commandTimeout: _timeout);
        return results.ToList().AsReadOnly();
    }

    public async Task<IReadOnlyList<Lookup>> GetUserStatusesAsync(CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        var results = await conn.QueryAsync<Lookup>("usp_CRM_GetUserStatuses", commandType: System.Data.CommandType.StoredProcedure, commandTimeout: _timeout);
        return results.ToList().AsReadOnly();
    }

    public async Task<IReadOnlyList<Lookup>> GetBuyerTypesAsync(CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        var results = await conn.QueryAsync<Lookup>("usp_CRM_GetBuyerTypes", commandType: System.Data.CommandType.StoredProcedure, commandTimeout: _timeout);
        return results.ToList().AsReadOnly();
    }

    public async Task<IReadOnlyList<Lookup>> GetListingEntryTypesAsync(CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        var results = await conn.QueryAsync<Lookup>("usp_CRM_GetListingEntryTypes", commandType: System.Data.CommandType.StoredProcedure, commandTimeout: _timeout);
        return results.ToList().AsReadOnly();
    }

    public async Task<IReadOnlyList<Lookup>> GetAlertTypesAsync(CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        var results = await conn.QueryAsync<Lookup>("usp_CRM_GetAlertTypes", commandType: System.Data.CommandType.StoredProcedure, commandTimeout: _timeout);
        return results.ToList().AsReadOnly();
    }

    public async Task<IReadOnlyList<LevelOfInterest>> GetLevelOfInterestAsync(CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        var results = await conn.QueryAsync<LevelOfInterest>("usp_CRM_GetLevelOfInterest", commandType: System.Data.CommandType.StoredProcedure, commandTimeout: _timeout);
        return results.ToList().AsReadOnly();
    }

    public async Task<IReadOnlyList<LeadType>> GetLeadTypeByContextAsync(int idWebsite, int contextId, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        var results = await conn.QueryAsync<LeadType>("usp_CRM_GetLeadTypeByContext", new { IdWebsite = idWebsite, ContextId = contextId }, commandType: System.Data.CommandType.StoredProcedure, commandTimeout: _timeout);
        return results.ToList().AsReadOnly();
    }

    public async Task<IReadOnlyList<Lookup>> GetPhoneTypesAsync(CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        var results = await conn.QueryAsync<Lookup>("usp_CRM_GetPhoneTypes", commandType: System.Data.CommandType.StoredProcedure, commandTimeout: _timeout);
        return results.ToList().AsReadOnly();
    }

    public async Task<IReadOnlyList<Lookup>> GetSSLTicketStatusTypesAsync(CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        var results = await conn.QueryAsync<Lookup>("usp_CRM_GetSSLTicketStatusTypes", commandType: System.Data.CommandType.StoredProcedure, commandTimeout: _timeout);
        return results.ToList().AsReadOnly();
    }

    public async Task<IReadOnlyList<Lookup>> GetHomePageTemplateCategoriesAsync(CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        var results = await conn.QueryAsync<Lookup>("usp_CRM_GetHomePageTemplateCategories", commandType: System.Data.CommandType.StoredProcedure, commandTimeout: _timeout);
        return results.ToList().AsReadOnly();
    }

    public async Task<IReadOnlyList<Lookup>> GetRegisterUserCitiesAsync(CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        var results = await conn.QueryAsync<Lookup>("usp_CRM_GetRegisterUserCities", commandType: System.Data.CommandType.StoredProcedure, commandTimeout: _timeout);
        return results.ToList().AsReadOnly();
    }

    public async Task<IReadOnlyList<Lookup>> GetPaymentTypesAsync(CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        var results = await conn.QueryAsync<Lookup>("usp_CRM_GetPaymentTypes", commandType: System.Data.CommandType.StoredProcedure, commandTimeout: _timeout);
        return results.ToList().AsReadOnly();
    }

    public async Task UpdateConfigurationAsync(string key, string value, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_UpdateConfiguration",
            new { Key = key, Value = value },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }
}

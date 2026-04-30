using Dapper;
using Gabriels.CRM.Domain.Entities.Account;
using Gabriels.CRM.Domain.Entities.AgentWebsite;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Options;
using Microsoft.Extensions.Options;

namespace Gabriels.CRM.Infrastructure.Data.Repositories;

public sealed class BrokerWebsiteRepository(
    IDbConnectionFactory connectionFactory,
    IOptions<CrmOptions> opts) : IBrokerWebsiteRepository
{
    private readonly int _timeout = opts.Value.SqlTimeout;

    public async Task<bool> IsPublishButtonEnabledAsync(int idWebsite, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        return await conn.ExecuteScalarAsync<bool>(new CommandDefinition(
            "usp_CRM_IsBrokerPublishButtonEnabled",
            new { IdWebsite = idWebsite },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task<bool> IsPurchaseButtonEnabledAsync(int idWebsite, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        return await conn.ExecuteScalarAsync<bool>(new CommandDefinition(
            "usp_CRM_IsBrokerPurchaseButtonEnabled",
            new { IdWebsite = idWebsite },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task<bool> IsLaunchButtonEnabledAsync(int idWebsite, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        return await conn.ExecuteScalarAsync<bool>(new CommandDefinition(
            "usp_CRM_IsBrokerLaunchButtonEnabled",
            new { IdWebsite = idWebsite },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task PublishAsync(int idWebsite, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_PublishBrokerWebsite",
            new { IdWebsite = idWebsite },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task LaunchAsync(int idWebsite, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_LaunchBrokerWebsite",
            new { IdWebsite = idWebsite },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task<DateTime?> GetLastPublishDateAsync(int idWebsite, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        return await conn.ExecuteScalarAsync<DateTime?>(new CommandDefinition(
            "usp_CRM_GetBrokerLastPublishDate",
            new { IdWebsite = idWebsite },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task<BrokerLaunchInfo?> GetLaunchInfoAsync(int idWebsite, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        return await conn.QueryFirstOrDefaultAsync<BrokerLaunchInfo>(new CommandDefinition(
            "usp_CRM_GetBrokerLaunchInfo",
            new { IdWebsite = idWebsite },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task<BrokerTrialPeriod?> GetTrialPeriodAsync(int idWebsite, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        return await conn.QueryFirstOrDefaultAsync<BrokerTrialPeriod>(new CommandDefinition(
            "usp_CRM_GetBrokerTrialPeriod",
            new { IdWebsite = idWebsite },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task SaveTrialPeriodAsync(int idWebsite, int trialDays, DateOnly? trialEndDate, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_SaveBrokerTrialPeriod",
            new
            {
                IdWebsite = idWebsite,
                TrialDays = trialDays,
                TrialEndDate = trialEndDate?.ToString("yyyy-MM-dd")
            },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task<string?> GetFooterTextAsync(int idWebsite, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        return await conn.ExecuteScalarAsync<string>(new CommandDefinition(
            "usp_CRM_GetBrokerFooterText",
            new { IdWebsite = idWebsite },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task SetFooterTextAsync(int idWebsite, string footerText, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_SetBrokerFooterText",
            new { IdWebsite = idWebsite, FooterText = footerText },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task<IReadOnlyList<HomePageTemplate>> GetHomePageTemplatesAsync(int idWebsite, int? idCategory, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        var results = await conn.QueryAsync<HomePageTemplate>(new CommandDefinition(
            "usp_CRM_GetBrokerHomePageTemplates",
            new { IdWebsite = idWebsite, IdCategory = idCategory },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
        return results.ToList().AsReadOnly();
    }

    public async Task<HomePageTemplate?> GetHomePageTemplateByIdAsync(int idWebsite, int idTemplate, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        return await conn.QueryFirstOrDefaultAsync<HomePageTemplate>(new CommandDefinition(
            "usp_CRM_GetBrokerHomePageTemplateById",
            new { IdWebsite = idWebsite, IdTemplate = idTemplate },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task<int> SaveHomePageTemplateAsync(int idWebsite, string templateJson, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        return await conn.ExecuteScalarAsync<int>(new CommandDefinition(
            "usp_CRM_SaveBrokerHomePageTemplate",
            new { IdWebsite = idWebsite, TemplateJson = templateJson },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task SetActiveHomePageTemplateAsync(int idWebsite, int idTemplate, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_SetActiveBrokerHomePageTemplate",
            new { IdWebsite = idWebsite, IdTemplate = idTemplate },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task RemoveHomePageTemplateAsync(int idWebsite, int idTemplate, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_RemoveBrokerHomePageTemplate",
            new { IdWebsite = idWebsite, IdTemplate = idTemplate },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task<string?> GetStyleGuideAsync(int idWebsite, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        return await conn.ExecuteScalarAsync<string>(new CommandDefinition(
            "usp_CRM_GetBrokerStyleGuide",
            new { IdWebsite = idWebsite },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task SetStyleGuideAsync(int idWebsite, string styleGuideJson, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_SetBrokerStyleGuide",
            new { IdWebsite = idWebsite, StyleGuideJson = styleGuideJson },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task<string?> GetStyleSectionAsync(int idWebsite, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        return await conn.ExecuteScalarAsync<string>(new CommandDefinition(
            "usp_CRM_GetBrokerStyleSection",
            new { IdWebsite = idWebsite },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task SetStyleSectionAsync(int idWebsite, string styleSectionJson, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_SetBrokerStyleSection",
            new { IdWebsite = idWebsite, StyleSectionJson = styleSectionJson },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task<bool> IsSetupCompletedAsync(int idWebsite, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        return await conn.ExecuteScalarAsync<bool>(new CommandDefinition(
            "usp_CRM_IsBrokerSetupCompleted",
            new { IdWebsite = idWebsite },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task MarkSetupCompletedAsync(int idWebsite, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_MarkBrokerSetupCompleted",
            new { IdWebsite = idWebsite },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task SaveAddressAsync(int idWebsite, string address, string city, string state, string zipcode, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_SaveBrokerAddress",
            new
            {
                IdWebsite = idWebsite,
                Address = address,
                City = city,
                State = state,
                Zipcode = zipcode
            },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }
}

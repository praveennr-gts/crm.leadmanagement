using Dapper;
using Gabriels.CRM.Domain.Entities.Campaigns;
using Gabriels.CRM.Domain.Entities.Contacts;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Options;
using Microsoft.Extensions.Options;

namespace Gabriels.CRM.Infrastructure.Data.Repositories;

public sealed class CampaignRepository(
    IDbConnectionFactory connectionFactory,
    IOptions<CrmOptions> opts) : ICampaignRepository
{
    private readonly int _timeout = opts.Value.SqlTimeout;

    public async Task<IReadOnlyList<Campaign>> GetCampaignsAsync(string? type, int idWebsite, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        var results = await conn.QueryAsync<Campaign>(new CommandDefinition(
            "usp_CRM_GetCampaigns",
            new { Type = type, IdWebsite = idWebsite },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
        return results.ToList().AsReadOnly();
    }

    public async Task<Campaign?> GetCampaignByIdAsync(int idCampaign, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        return await conn.QueryFirstOrDefaultAsync<Campaign>(new CommandDefinition(
            "usp_CRM_GetCampaignById",
            new { IdCampaign = idCampaign },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task<IReadOnlyList<CampaignEmail>> GetCampaignEmailsAsync(int idCampaign, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        var results = await conn.QueryAsync<CampaignEmail>(new CommandDefinition(
            "usp_CRM_GetCampaignEmails",
            new { IdCampaign = idCampaign },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
        return results.ToList().AsReadOnly();
    }

    public async Task<IReadOnlyList<Contact>> GetCampaignContactsAsync(int idCampaign, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        var results = await conn.QueryAsync<Contact>(new CommandDefinition(
            "usp_CRM_GetCampaignContacts",
            new { IdCampaign = idCampaign },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
        return results.ToList().AsReadOnly();
    }

    public async Task<int> GetCampaignEmailCountSentTodayAsync(int idWebsite, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        return await conn.ExecuteScalarAsync<int>(new CommandDefinition(
            "usp_CRM_GetCampaignEmailCountSentToday",
            new { IdWebsite = idWebsite },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task<int> AddLeadCampaignAsync(int idContact, string searchFiltersJson, string? campaignName, int idWebsite, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        return await conn.ExecuteScalarAsync<int>(new CommandDefinition(
            "usp_CRM_AddLeadCampaign",
            new
            {
                IdContact = idContact,
                SearchFiltersJson = searchFiltersJson,
                CampaignName = campaignName,
                IdWebsite = idWebsite
            },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task UpdateListingSearchCampaignAsync(int idCampaign, string requestJson, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_UpdateListingSearchCampaign",
            new { IdCampaign = idCampaign, RequestJson = requestJson },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task UpdateListingSearchStatusAsync(int idCampaign, int status, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_UpdateListingSearchStatus",
            new { IdCampaign = idCampaign, Status = status },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task UpdateListingSearchFiltersAsync(int idCampaign, string filtersJson, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_UpdateListingSearchFilters",
            new { IdCampaign = idCampaign, FiltersJson = filtersJson },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task ResetListingSearchAsync(int idCampaign, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_ResetListingSearch",
            new { IdCampaign = idCampaign },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task DeleteListingSearchCampaignAsync(int idCampaign, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_DeleteListingSearchCampaign",
            new { IdCampaign = idCampaign },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task<IReadOnlyList<ListingSearchTemplate>> GetListingSearchTemplatesAsync(int idWebsite, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        var results = await conn.QueryAsync<ListingSearchTemplate>(new CommandDefinition(
            "usp_CRM_GetListingSearchTemplates",
            new { IdWebsite = idWebsite },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
        return results.ToList().AsReadOnly();
    }

    public async Task<IReadOnlyList<Campaign>> GetListingSearchCampaignsByContactAsync(int idContact, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        var results = await conn.QueryAsync<Campaign>(new CommandDefinition(
            "usp_CRM_GetListingSearchCampaignsByContact",
            new { IdContact = idContact },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
        return results.ToList().AsReadOnly();
    }

    public async Task<IReadOnlyList<string>> GetMassEmailRecipientGroupsAsync(int idWebsite, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        var results = await conn.QueryAsync<string>(new CommandDefinition(
            "usp_CRM_GetMassEmailRecipientGroups",
            new { IdWebsite = idWebsite },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
        return results.ToList().AsReadOnly();
    }

    public async Task<int> AddDripCampaignAsync(string campaignJson, int idWebsite, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        return await conn.ExecuteScalarAsync<int>(new CommandDefinition(
            "usp_CRM_AddDripCampaign",
            new { CampaignJson = campaignJson, IdWebsite = idWebsite },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task UpdateDripCampaignAsync(int idCampaign, string campaignJson, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_UpdateDripCampaign",
            new { IdCampaign = idCampaign, CampaignJson = campaignJson },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task AddDripCampaignRecipientsAsync(int idCampaign, string recipientsJson, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_AddDripCampaignRecipients",
            new { IdCampaign = idCampaign, RecipientsJson = recipientsJson },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task<IReadOnlyList<DripCampaign>> GetPendingDripEmailsAsync(int idWebsite, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        var results = await conn.QueryAsync<DripCampaign>(new CommandDefinition(
            "usp_CRM_GetPendingDripEmails",
            new { IdWebsite = idWebsite },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
        return results.ToList().AsReadOnly();
    }

    public async Task UpdateCampaignStatusAsync(int idCampaign, int status, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_UpdateCampaignStatus",
            new { IdCampaign = idCampaign, Status = status },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task UpdateCampaignScheduledTimeAsync(int idCampaign, DateTimeOffset scheduledDateTime, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_UpdateCampaignScheduledTime",
            new { IdCampaign = idCampaign, ScheduledDateTime = scheduledDateTime.UtcDateTime },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task UpdateDripEmailStatusAsync(int idCampaign, int status, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_UpdateDripEmailStatus",
            new { IdCampaign = idCampaign, Status = status },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }
}

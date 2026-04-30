using Dapper;
using Gabriels.CRM.Domain.Entities.Contacts;
using Gabriels.CRM.Domain.Entities.Leads;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Options;
using Microsoft.Extensions.Options;

namespace Gabriels.CRM.Infrastructure.Data.Repositories;

public sealed class StatsRepository(
    IDbConnectionFactory connectionFactory,
    IOptions<CrmOptions> opts) : IStatsRepository
{
    private readonly int _timeout = opts.Value.SqlTimeout;

    public async Task<LatestLeadMessage?> GetLatestLeadMessageAsync(int idWebsite, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        return await conn.QueryFirstOrDefaultAsync<LatestLeadMessage>(new CommandDefinition(
            "usp_CRM_GetLatestLeadMessage",
            new { IdWebsite = idWebsite },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task<IReadOnlyList<LatestLeadCount>> GetLatestLeadCountAsync(int idWebsite, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        var results = await conn.QueryAsync<LatestLeadCount>(new CommandDefinition(
            "usp_CRM_GetLatestLeadCount",
            new { IdWebsite = idWebsite },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
        return results.ToList().AsReadOnly();
    }

    public async Task<IReadOnlyList<ContactStatus>> GetContactStatusCountAsync(int idWebsite, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        var results = await conn.QueryAsync<ContactStatus>(new CommandDefinition(
            "usp_CRM_GetContactStatusCount",
            new { IdWebsite = idWebsite },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
        return results.ToList().AsReadOnly();
    }

    public async Task<IReadOnlyList<TagCount>> GetTagCountAsync(int idWebsite, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        var results = await conn.QueryAsync<TagCount>(new CommandDefinition(
            "usp_CRM_GetTagCount",
            new { IdWebsite = idWebsite },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
        return results.ToList().AsReadOnly();
    }

    public async Task<IReadOnlyList<TagCount>> GetPredefinedTagValuesAsync(int idWebsite, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        var results = await conn.QueryAsync<TagCount>(new CommandDefinition(
            "usp_CRM_GetPredefinedTagValues",
            new { IdWebsite = idWebsite },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
        return results.ToList().AsReadOnly();
    }

    public async Task<IReadOnlyList<ActivityType>> GetActivityTypesAsync(int idWebsite, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        var results = await conn.QueryAsync<ActivityType>(new CommandDefinition(
            "usp_CRM_GetActivityTypes",
            new { IdWebsite = idWebsite },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
        return results.ToList().AsReadOnly();
    }

    public async Task<IReadOnlyList<ActivitySummary>> GetAgentActivitySummaryAsync(int idWebsite, DateOnly? from, DateOnly? to, string groupBy, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        var results = await conn.QueryAsync<ActivitySummary>(new CommandDefinition(
            "usp_CRM_GetAgentActivitySummary",
            new
            {
                IdWebsite = idWebsite,
                From = from?.ToString("yyyy-MM-dd"),
                To = to?.ToString("yyyy-MM-dd"),
                GroupBy = groupBy
            },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
        return results.ToList().AsReadOnly();
    }

    public async Task<IReadOnlyList<ActivityTicker>> GetActivityTickerCountsAsync(int idWebsite, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        var results = await conn.QueryAsync<ActivityTicker>(new CommandDefinition(
            "usp_CRM_GetActivityTickerCounts",
            new { IdWebsite = idWebsite },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
        return results.ToList().AsReadOnly();
    }

    public async Task<MassEmailStats?> GetMassEmailStatsAsync(int idCampaign, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        return await conn.QueryFirstOrDefaultAsync<MassEmailStats>(new CommandDefinition(
            "usp_CRM_GetMassEmailStats",
            new { IdCampaign = idCampaign },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task<IReadOnlyList<MassEmailClickStats>> GetMassEmailClickThroughStatsAsync(int idCampaign, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        var results = await conn.QueryAsync<MassEmailClickStats>(new CommandDefinition(
            "usp_CRM_GetMassEmailClickThroughStats",
            new { IdCampaign = idCampaign },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
        return results.ToList().AsReadOnly();
    }

    public async Task<IReadOnlyList<MassEmailContactStats>> GetMassEmailContactStatsAsync(int idCampaign, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        var results = await conn.QueryAsync<MassEmailContactStats>(new CommandDefinition(
            "usp_CRM_GetMassEmailContactStats",
            new { IdCampaign = idCampaign },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
        return results.ToList().AsReadOnly();
    }

    public async Task<IReadOnlyList<Gabriels.CRM.Domain.Entities.Leads.LaunchStatus>> GetLaunchAllStatusAsync(int idWebsite, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        var results = await conn.QueryAsync<Gabriels.CRM.Domain.Entities.Leads.LaunchStatus>(new CommandDefinition(
            "usp_CRM_GetLaunchAllStatus",
            new { IdWebsite = idWebsite },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
        return results.ToList().AsReadOnly();
    }

    public async Task<Gabriels.CRM.Domain.Entities.Leads.LaunchStatus?> GetLaunchStatusByIdAsync(int idStatus, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        return await conn.QueryFirstOrDefaultAsync<Gabriels.CRM.Domain.Entities.Leads.LaunchStatus>(new CommandDefinition(
            "usp_CRM_GetLaunchStatusById",
            new { IdStatus = idStatus },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task UpdateLaunchStatusAsync(int idStatus, int status, string? notes, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_UpdateLaunchStatus",
            new { IdStatus = idStatus, Status = status, Notes = notes },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task<AeProjectConfig?> GetAeProjectConfigAsync(int idWebsite, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        return await conn.QueryFirstOrDefaultAsync<AeProjectConfig>(new CommandDefinition(
            "usp_CRM_GetAEProjectConfig",
            new { IdWebsite = idWebsite },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task AppendAeProjectLogAsync(int idProject, string logEntry, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_AppendAEProjectLog",
            new { IdProject = idProject, LogEntry = logEntry },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task<IReadOnlyList<LocationSuggestItem>> GetLocationSuggestAsync(string term, int idWebsite, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        var results = await conn.QueryAsync<LocationSuggestItem>(new CommandDefinition(
            "usp_CRM_GetLocationSuggest",
            new { Term = term, IdWebsite = idWebsite },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
        return results.ToList().AsReadOnly();
    }

    public async Task<IReadOnlyList<RegionWithCount>> GetRegionsByNameWithCountAsync(string? term, int idWebsite, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        var results = await conn.QueryAsync<RegionWithCount>(new CommandDefinition(
            "usp_CRM_GetRegionsByNameWithCount",
            new { Term = term, IdWebsite = idWebsite },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
        return results.ToList().AsReadOnly();
    }
}


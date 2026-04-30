using Dapper;
using Gabriels.CRM.Domain.Entities.Account;
using Gabriels.CRM.Domain.Entities.AgentWebsite;
using Gabriels.CRM.Domain.Entities.Contacts;
using Gabriels.CRM.Domain.Entities.Listings;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Options;
using Gabriels.CRM.Shared.Results;
using Microsoft.Extensions.Options;

namespace Gabriels.CRM.Infrastructure.Data.Repositories;

public sealed class BrokerAgentRepository(
    IDbConnectionFactory connectionFactory,
    IOptions<CrmOptions> opts) : IBrokerAgentRepository
{
    private readonly int _timeout = opts.Value.SqlTimeout;

    public async Task<PagedResult<Agent>> GetAgentsAsync(BrokerAgentsFilter filter, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        using var multi = await conn.QueryMultipleAsync(new CommandDefinition(
            "usp_CRM_GetBrokerAgents",
            new
            {
                filter.IdWebsite,
                filter.Search,
                filter.IdOffice,
                filter.IsActive,
                filter.Page,
                filter.PageSize
            },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));

        var items = (await multi.ReadAsync<Agent>()).ToList();
        var totalCount = await multi.ReadFirstOrDefaultAsync<int>();
        return new PagedResult<Agent> { Items = items.AsReadOnly(), TotalCount = totalCount };
    }

    public async Task<Agent?> GetAgentByIdAsync(int idAgent, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        return await conn.QueryFirstOrDefaultAsync<Agent>(new CommandDefinition(
            "usp_CRM_GetBrokerAgentById",
            new { IdAgent = idAgent },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task<int> AddAgentAsync(Agent agent, string email, bool createWebsite, bool sendWelcomeEmail, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        return await conn.ExecuteScalarAsync<int>(new CommandDefinition(
            "usp_CRM_AddBrokerAgent",
            new
            {
                FirstName = agent.FirstName ?? agent.AgentNameFirst,
                LastName = agent.LastName ?? agent.AgentNameLast,
                Email = email,
                Phone = agent.Phone ?? agent.AgentPhonePrimary,
                agent.LicenseNumber,
                agent.IdOffice,
                agent.IdWebsite,
                CreateWebsite = createWebsite,
                SendWelcomeEmail = sendWelcomeEmail
            },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task UpdateAgentAsync(Agent agent, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_UpdateBrokerAgent",
            new
            {
                IdAgent = agent.IdAgent,
                FirstName = agent.FirstName ?? agent.AgentNameFirst,
                LastName = agent.LastName ?? agent.AgentNameLast,
                Email = agent.Email ?? agent.AgentEmail,
                Phone = agent.Phone ?? agent.AgentPhonePrimary,
                agent.LicenseNumber,
                Bio = agent.Bio ?? agent.AgentProfile,
                agent.IdOffice
            },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task RemoveAgentAsync(int idAgent, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_RemoveBrokerAgent",
            new { IdAgent = idAgent },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task<AgentStats?> GetAgentStatsAsync(int idAgent, DateOnly? from, DateOnly? to, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        return await conn.QueryFirstOrDefaultAsync<AgentStats>(new CommandDefinition(
            "usp_CRM_GetAgentStats",
            new
            {
                IdAgent = idAgent,
                From = from?.ToString("yyyy-MM-dd"),
                To = to?.ToString("yyyy-MM-dd")
            },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task<PagedResult<Listing>> GetAgentListingsAsync(int idAgent, int page, int pageSize, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        using var multi = await conn.QueryMultipleAsync(new CommandDefinition(
            "usp_CRM_GetAgentListings",
            new { IdAgent = idAgent, Page = page, PageSize = pageSize },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));

        var items = (await multi.ReadAsync<Listing>()).ToList();
        var totalCount = await multi.ReadFirstOrDefaultAsync<int>();
        return new PagedResult<Listing> { Items = items.AsReadOnly(), TotalCount = totalCount };
    }

    public async Task<PagedResult<Contact>> GetAgentContactsAsync(int idAgent, int page, int pageSize, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        using var multi = await conn.QueryMultipleAsync(new CommandDefinition(
            "usp_CRM_GetAgentContacts",
            new { IdAgent = idAgent, Page = page, PageSize = pageSize },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));

        var items = (await multi.ReadAsync<Contact>()).ToList();
        var totalCount = await multi.ReadFirstOrDefaultAsync<int>();
        return new PagedResult<Contact> { Items = items.AsReadOnly(), TotalCount = totalCount };
    }

    public async Task UpdateAgentTerritoryAsync(int idAgent, string[] zipCodes, string[]? counties, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_UpdateAgentTerritory",
            new
            {
                IdAgent = idAgent,
                ZipCodes = string.Join(",", zipCodes),
                Counties = counties != null ? string.Join(",", counties) : null
            },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task ReassignAgentOfficeAsync(int idAgent, int idOffice, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_ReassignAgentOffice",
            new { IdAgent = idAgent, IdOffice = idOffice },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task<int> BulkImportAgentsAsync(
        IEnumerable<(string FirstName, string LastName, string Email, string? LicenseNumber, string? OfficeName)> agents,
        int idWebsite,
        CancellationToken ct = default)
    {
        var agentList = agents.Select(a => new
        {
            a.FirstName,
            a.LastName,
            a.Email,
            a.LicenseNumber,
            a.OfficeName
        });

        using var conn = connectionFactory.CreateCrmConnection();
        return await conn.ExecuteScalarAsync<int>(new CommandDefinition(
            "usp_CRM_BulkImportAgents",
            new
            {
                IdWebsite = idWebsite,
                AgentsJson = System.Text.Json.JsonSerializer.Serialize(agentList)
            },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task<string?> GetAgentWebsiteDefaultPayloadAsync(int idWebsite, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        return await conn.ExecuteScalarAsync<string>(new CommandDefinition(
            "usp_CRM_GetAgentWebsiteDefaultPayload",
            new { IdWebsite = idWebsite },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task ActivateAgentWebsiteAsync(int idAgent, bool isTeam, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_ActivateAgentWebsite",
            new { IdAgent = idAgent, IsTeam = isTeam },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task DeactivateAgentWebsiteAsync(int idAgent, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_DeactivateAgentWebsite",
            new { IdAgent = idAgent },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task<string?> GetAgentWebsitePlanAsync(int idAgent, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        return await conn.ExecuteScalarAsync<string>(new CommandDefinition(
            "usp_CRM_GetAgentWebsitePlan",
            new { IdAgent = idAgent },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task<IReadOnlyList<HomePageTemplate>> GetAgentHomePageTemplatesAsync(int idAgent, int? idCategory, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        var results = await conn.QueryAsync<HomePageTemplate>(new CommandDefinition(
            "usp_CRM_GetAgentHomePageTemplates",
            new { IdAgent = idAgent, IdCategory = idCategory },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
        return results.ToList().AsReadOnly();
    }

    public async Task<HomePageTemplate?> GetAgentHomePageTemplateByIdAsync(int idAgent, int idTemplate, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        return await conn.QueryFirstOrDefaultAsync<HomePageTemplate>(new CommandDefinition(
            "usp_CRM_GetAgentHomePageTemplateById",
            new { IdAgent = idAgent, IdTemplate = idTemplate },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task<int> SaveAgentHomePageTemplateAsync(int idAgent, string templateJson, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        return await conn.ExecuteScalarAsync<int>(new CommandDefinition(
            "usp_CRM_SaveAgentHomePageTemplate",
            new { IdAgent = idAgent, TemplateJson = templateJson },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task SetActiveAgentHomePageTemplateAsync(int idAgent, int idTemplate, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_SetActiveAgentHomePageTemplate",
            new { IdAgent = idAgent, IdTemplate = idTemplate },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task RemoveAgentHomePageTemplateAsync(int idAgent, int idTemplate, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_RemoveAgentHomePageTemplate",
            new { IdAgent = idAgent, IdTemplate = idTemplate },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task<HomePageTemplate?> GetActiveAgentHomePageTemplateAsync(int idAgent, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        return await conn.QueryFirstOrDefaultAsync<HomePageTemplate>(new CommandDefinition(
            "usp_CRM_GetActiveAgentHomePageTemplate",
            new { IdAgent = idAgent },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }
}

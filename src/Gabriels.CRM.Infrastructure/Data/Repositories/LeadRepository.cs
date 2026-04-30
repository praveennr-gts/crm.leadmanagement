using Dapper;
using Gabriels.CRM.Domain.Entities.Contacts;
using Gabriels.CRM.Domain.Entities.Leads;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Options;
using Gabriels.CRM.Shared.Results;
using MapsterMapper;
using Microsoft.Extensions.Options;

namespace Gabriels.CRM.Infrastructure.Data.Repositories;

public sealed class LeadRepository(
    IDbConnectionFactory connectionFactory,
    IOptions<CrmOptions> opts,
    IMapper mapper) : ILeadRepository
{
    private readonly int _timeout = opts.Value.SqlTimeout;

    // ── Core CRUD ──────────────────────────────────────────────────────────

    public async Task<Lead?> GetByIdAsync(int idLead, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        var result = await conn.QueryFirstOrDefaultAsync<dynamic>(new CommandDefinition(
            "usp_CRM_GetLeadById",
            new { IdLead = idLead },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
        return result is null ? null : mapper.Map<Lead>((object)result);
    }

    public async Task<PagedResult<Lead>> SearchAsync(LeadSearchFilter filter, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        var multi = await conn.QueryMultipleAsync(new CommandDefinition(
            "usp_CRM_SearchLeads",
            new
            {
                filter.IdContext,
                filter.Query,
                filter.IdAgent,
                filter.Status,
                filter.Type,
                filter.Source,
                filter.IncludeDeleted,
                filter.Page,
                filter.PageSize
            },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));

        var leads = (await multi.ReadAsync<dynamic>()).Select(r => mapper.Map<Lead>((object)r)).ToList();
        var totalCount = await multi.ReadFirstAsync<int>();
        return PagedResult<Lead>.Create(leads, totalCount, filter.Page, filter.PageSize);
    }

    public async Task<int> CreateAsync(Lead lead, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        return await conn.ExecuteScalarAsync<int>(new CommandDefinition(
            "usp_CRM_CreateLead",
            new
            {
                lead.IdWebsite,
                lead.IdContext,
                lead.IdContact,
                lead.IdAgent,
                lead.FirstName,
                lead.LastName,
                lead.Email,
                lead.Phone,
                lead.Source,
                lead.Status,
                lead.Type,
                lead.Notes,
                lead.Budget,
                lead.PropertyType,
                lead.SearchArea
            },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task UpdateAsync(Lead lead, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_UpdateLead",
            new
            {
                lead.IdLead,
                lead.IdContact,
                lead.IdAgent,
                lead.Status,
                lead.Type,
                lead.Notes,
                lead.Budget,
                lead.PropertyType,
                lead.SearchArea
            },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task DeleteAsync(int idLead, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_DeleteLead",
            new { IdLead = idLead },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    // ── Assignment / status ────────────────────────────────────────────────

    public async Task ReassignAsync(int idLead, int idAgent, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_ReassignLead",
            new { IdLead = idLead, IdAgent = idAgent },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task UpdateStatusAsync(int idLead, int idStatus, string? note, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_UpdateLeadStatus",
            new { IdLead = idLead, IdStatus = idStatus, Note = note },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task<LeadStatusInfo?> GetStatusTypeFlagAsync(int idLead, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        return await conn.QueryFirstOrDefaultAsync<LeadStatusInfo>(new CommandDefinition(
            "usp_CRM_GetLeadStatusTypeFlag",
            new { IdLead = idLead },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    // ── Customer info ──────────────────────────────────────────────────────

    public async Task<Customer?> GetCustomerInfoAsync(int idLead, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        return await conn.QueryFirstOrDefaultAsync<Customer>(new CommandDefinition(
            "usp_CRM_GetLeadCustomerInfo",
            new { IdLead = idLead },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task UpdateCustomerInfoAsync(Customer customer, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_UpdateLeadCustomerInfo",
            new
            {
                customer.IdLead,
                customer.IdAgentSales,
                customer.IdAgentSim,
                customer.IdAgentCsm,
                customer.IdContractTerm,
                customer.ImplementationCycle,
                customer.BetaSiteUrl,
                customer.ProductionLaunchUrl,
                customer.IdAccountGroup,
                customer.AdminSiteUrl,
                customer.SiteName,
                customer.BetaSiteStatus,
                customer.ImplementationType,
                customer.CustomerTier,
                customer.EstimatedLaunchDate
            },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    // ── Lead update requests ───────────────────────────────────────────────

    public async Task RequestUpdateAsync(int idLead, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_RequestLeadUpdate",
            new { IdLead = idLead },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task ReplyToUpdateRequestAsync(int idLead, string reply, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_ReplyToLeadUpdateRequest",
            new { IdLead = idLead, Reply = reply },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task ForwardAsync(int idLead, int idAgent, string? message, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_ForwardLead",
            new { IdLead = idLead, IdAgent = idAgent, Message = message },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    // ── Referrals ──────────────────────────────────────────────────────────

    public async Task<IReadOnlyList<LeadReferral>> GetReferralsAsync(int idLead, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        var results = await conn.QueryAsync<LeadReferral>(new CommandDefinition(
            "usp_CRM_GetLeadReferrals",
            new { IdLead = idLead },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
        return results.ToList().AsReadOnly();
    }

    public async Task<(IReadOnlyList<LeadReferral> Items, int TotalCount)> GetAllReferralsAsync(
        LeadReferralFilter filter, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        var multi = await conn.QueryMultipleAsync(new CommandDefinition(
            "usp_CRM_GetAllLeadReferrals",
            new
            {
                filter.IdAgent,
                filter.Status,
                filter.From,
                filter.To,
                filter.OrderBy,
                filter.Ascending,
                filter.SearchTerm
            },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));

        var items = (await multi.ReadAsync<LeadReferral>()).ToList().AsReadOnly();
        var total = await multi.ReadFirstAsync<int>();
        return (items, total);
    }

    public async Task<IReadOnlyList<LeadReferralSources>> GetReferralSourcesAsync(CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        var results = await conn.QueryAsync<LeadReferralSources>(new CommandDefinition(
            "usp_CRM_GetLeadReferralSources",
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
        return results.ToList().AsReadOnly();
    }

    public async Task AddReferralAsync(LeadReferral referral, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_AddLeadReferral",
            new
            {
                referral.IdLead,
                referral.ReferralSource,
                referral.ReferringAgent,
                referral.ClientName,
                referral.ClientPhoneNo,
                referral.Service,
                referral.Category,
                referral.AgentFee,
                referral.Notes,
                referral.Status,
                referral.ReferralType,
                referral.IdAgent
            },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task DeleteReferralAsync(int idReferral, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_DeleteLeadReferral",
            new { IdReferral = idReferral },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    // ── Associations ───────────────────────────────────────────────────────

    public async Task DeleteRecordAssociationAsync(int idLead, int idRecord, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_DeleteLeadRecordAssociation",
            new { IdLead = idLead, IdRecord = idRecord },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task AddListingAssociationAsync(int idLead, int idListing, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_AddLeadListingAssociation",
            new { IdLead = idLead, IdListing = idListing },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    // ── Child contacts ─────────────────────────────────────────────────────

    public async Task<IReadOnlyList<Contact>> GetChildContactsAsync(int idLead, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        var results = await conn.QueryAsync<dynamic>(new CommandDefinition(
            "usp_CRM_GetLeadChildContacts",
            new { IdLead = idLead },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
        return results.Select(r => mapper.Map<Contact>((object)r)).ToList().AsReadOnly();
    }

    // ── Agent ranking ──────────────────────────────────────────────────────

    public async Task<IReadOnlyList<AgentRank>> GetAgentsRankedAsync(int idLead, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        var results = await conn.QueryAsync<AgentRank>(new CommandDefinition(
            "usp_CRM_GetAgentsRankedForLead",
            new { IdLead = idLead },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
        return results.ToList().AsReadOnly();
    }

    // ── Routing ────────────────────────────────────────────────────────────

    public async Task StartRoutingAsync(int idLead, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_StartLeadRouting",
            new { IdLead = idLead },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task<LeadRouting?> GetRoutingAsync(int idLead, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        return await conn.QueryFirstOrDefaultAsync<LeadRouting>(new CommandDefinition(
            "usp_CRM_GetLeadRouting",
            new { IdLead = idLead },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task UpdateRoutingAsync(int idLead, LeadRouting routing, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_UpdateLeadRouting",
            new
            {
                IdLead = idLead,
                RoutingAgentList = string.Join(",", routing.RoutingAgentList),
                routing.Active,
                routing.RoutingMode
            },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task<IReadOnlyList<AgentRank>> GetAgentsOnDutyAsync(CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        var results = await conn.QueryAsync<AgentRank>(new CommandDefinition(
            "usp_CRM_GetAgentsOnDuty",
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
        return results.ToList().AsReadOnly();
    }

    public async Task RequestFloorDutyAsync(
        int idAgent, DateTimeOffset startTime, DateTimeOffset endTime, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_RequestFloorDuty",
            new { IdAgent = idAgent, StartTime = startTime.UtcDateTime, EndTime = endTime.UtcDateTime },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task<IReadOnlyList<FloorDuty>> GetFloorDutyScheduleAsync(CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        var results = await conn.QueryAsync<FloorDuty>(new CommandDefinition(
            "usp_CRM_GetFloorDutySchedule",
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
        return results.ToList().AsReadOnly();
    }

    // ── Wizard context ─────────────────────────────────────────────────────

    public async Task<LeadWizardContext?> GetWizardContextAsync(int idLead, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        var multi = await conn.QueryMultipleAsync(new CommandDefinition(
            "usp_CRM_GetLeadWizardContext",
            new { IdLead = idLead },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));

        var leadRow = await multi.ReadFirstOrDefaultAsync<dynamic>();
        if (leadRow is null) return null;

        var lead = mapper.Map<Lead>((object)leadRow);
        var customerRow = await multi.ReadFirstOrDefaultAsync<Customer>();
        var routingRow = await multi.ReadFirstOrDefaultAsync<LeadRouting>();

        return new LeadWizardContext { Lead = lead, CustomerInfo = customerRow, Routing = routingRow };
    }
}

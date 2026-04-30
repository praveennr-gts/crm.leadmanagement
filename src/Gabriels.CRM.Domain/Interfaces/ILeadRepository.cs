using Gabriels.CRM.Domain.Entities.Contacts;
using Gabriels.CRM.Domain.Entities.Leads;
using Gabriels.CRM.Shared.Results;

namespace Gabriels.CRM.Domain.Interfaces;

public interface ILeadRepository
{
    // ── Core CRUD ──────────────────────────────────────────────────────────
    Task<Lead?> GetByIdAsync(int idLead, CancellationToken ct = default);
    Task<PagedResult<Lead>> SearchAsync(LeadSearchFilter filter, CancellationToken ct = default);
    Task<int> CreateAsync(Lead lead, CancellationToken ct = default);
    Task UpdateAsync(Lead lead, CancellationToken ct = default);
    Task DeleteAsync(int idLead, CancellationToken ct = default);

    // ── Assignment / status ────────────────────────────────────────────────
    Task ReassignAsync(int idLead, int idAgent, CancellationToken ct = default);
    Task UpdateStatusAsync(int idLead, int idStatus, string? note, CancellationToken ct = default);
    Task<LeadStatusInfo?> GetStatusTypeFlagAsync(int idLead, CancellationToken ct = default);

    // ── Customer info ──────────────────────────────────────────────────────
    Task<Customer?> GetCustomerInfoAsync(int idLead, CancellationToken ct = default);
    Task UpdateCustomerInfoAsync(Customer customer, CancellationToken ct = default);

    // ── Lead update requests ───────────────────────────────────────────────
    Task RequestUpdateAsync(int idLead, CancellationToken ct = default);
    Task ReplyToUpdateRequestAsync(int idLead, string reply, CancellationToken ct = default);
    Task ForwardAsync(int idLead, int idAgent, string? message, CancellationToken ct = default);

    // ── Referrals ──────────────────────────────────────────────────────────
    Task<IReadOnlyList<LeadReferral>> GetReferralsAsync(int idLead, CancellationToken ct = default);
    Task<(IReadOnlyList<LeadReferral> Items, int TotalCount)> GetAllReferralsAsync(LeadReferralFilter filter, CancellationToken ct = default);
    Task<IReadOnlyList<LeadReferralSources>> GetReferralSourcesAsync(CancellationToken ct = default);
    Task AddReferralAsync(LeadReferral referral, CancellationToken ct = default);
    Task DeleteReferralAsync(int idReferral, CancellationToken ct = default);

    // ── Associations ───────────────────────────────────────────────────────
    Task DeleteRecordAssociationAsync(int idLead, int idRecord, CancellationToken ct = default);
    Task AddListingAssociationAsync(int idLead, int idListing, CancellationToken ct = default);

    // ── Child contacts ─────────────────────────────────────────────────────
    Task<IReadOnlyList<Contact>> GetChildContactsAsync(int idLead, CancellationToken ct = default);

    // ── Agent ranking ──────────────────────────────────────────────────────
    Task<IReadOnlyList<AgentRank>> GetAgentsRankedAsync(int idLead, CancellationToken ct = default);

    // ── Routing ────────────────────────────────────────────────────────────
    Task StartRoutingAsync(int idLead, CancellationToken ct = default);
    Task<LeadRouting?> GetRoutingAsync(int idLead, CancellationToken ct = default);
    Task UpdateRoutingAsync(int idLead, LeadRouting routing, CancellationToken ct = default);
    Task<IReadOnlyList<AgentRank>> GetAgentsOnDutyAsync(CancellationToken ct = default);
    Task RequestFloorDutyAsync(int idAgent, DateTimeOffset startTime, DateTimeOffset endTime, CancellationToken ct = default);
    Task<IReadOnlyList<FloorDuty>> GetFloorDutyScheduleAsync(CancellationToken ct = default);

    // ── Wizard context ─────────────────────────────────────────────────────
    Task<LeadWizardContext?> GetWizardContextAsync(int idLead, CancellationToken ct = default);
}

// ── Filter / result models ─────────────────────────────────────────────────

public sealed class LeadSearchFilter
{
    public int IdContext { get; init; }
    public string? Query { get; init; }
    public int? IdAgent { get; init; }
    public string? Status { get; init; }
    public string? Type { get; init; }
    public string? Source { get; init; }
    public bool IncludeDeleted { get; init; }
    public int Page { get; init; } = 1;
    public int PageSize { get; init; } = 50;
}

public sealed class LeadReferralFilter
{
    public int? IdAgent { get; init; }
    public string? Status { get; init; }
    public int From { get; init; }
    public int To { get; init; } = 20;
    public string OrderBy { get; init; } = "date";
    public bool Ascending { get; init; }
    public string? SearchTerm { get; init; }
}

public sealed class LeadStatusInfo
{
    public string? Status { get; init; }
    public string? Type { get; init; }
    public string? Flag { get; init; }
    public int? IdContactStatus { get; init; }
}

public sealed class LeadWizardContext
{
    public Lead? Lead { get; init; }
    public Customer? CustomerInfo { get; init; }
    public LeadRouting? Routing { get; init; }
}

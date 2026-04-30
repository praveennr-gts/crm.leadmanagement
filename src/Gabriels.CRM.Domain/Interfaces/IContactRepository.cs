using Gabriels.CRM.Domain.Entities.Contacts;
using Gabriels.CRM.Shared.Results;

namespace Gabriels.CRM.Domain.Interfaces;

/// <summary>
/// Replaces IContactDAL from the legacy DataAccessLayerContracts project.
/// Implementations live in Gabriels.CRM.Infrastructure.
/// </summary>
public interface IContactRepository
{
    // ── Core CRUD ──────────────────────────────────────────────────────────
    Task<Contact?> GetByIdAsync(int idContact, CancellationToken ct = default);
    Task<PagedResult<Contact>> SearchAsync(ContactSearchFilter filter, CancellationToken ct = default);
    Task<IReadOnlyList<Contact>> GetByAgentAsync(int idAgent, int idContext, CancellationToken ct = default);
    Task<int> CreateAsync(Contact contact, CancellationToken ct = default);
    Task UpdateAsync(Contact contact, CancellationToken ct = default);
    Task DeleteAsync(int idContact, CancellationToken ct = default);
    Task<IReadOnlyList<Contact>> GetDeletedAsync(int idContext, CancellationToken ct = default);
    Task RestoreAsync(int idContact, CancellationToken ct = default);
    Task BulkDeleteAsync(int[] idContacts, bool markAsSpam, CancellationToken ct = default);
    Task ConvertToLeadAsync(int idContact, int[] contactTypeIds, CancellationToken ct = default);

    // ── Change log (used by ContactMonitorWorker) ──────────────────────────
    Task<IReadOnlyList<ContactChangeLog>> GetUnprocessedChangeLogsAsync(CancellationToken ct = default);
    Task UpdateChangeLogStatusAsync(int idContactChangeLog, string status, CancellationToken ct = default);
    Task<Contact?> GetByExternalSyncIdAsync(string externalSyncId, CancellationToken ct = default);

    // ── Notes ──────────────────────────────────────────────────────────────
    Task<(IReadOnlyList<ContactNote> Items, int TotalCount)> GetNotesAsync(int idContact, int from = 0, int? to = null, CancellationToken ct = default);
    Task AddNoteAsync(ContactNote note, CancellationToken ct = default);
    Task UpdateNoteAsync(ContactNote note, CancellationToken ct = default);
    Task DeleteNoteAsync(int idContactNote, CancellationToken ct = default);

    // ── Tags ───────────────────────────────────────────────────────────────
    Task<IReadOnlyList<ContactTag>> GetTagsAsync(bool includePredefined, bool includeCompany, bool includeCompanySendOnly, bool includeCreatedByInfo, CancellationToken ct = default);
    Task<IReadOnlyList<ContactTag>> GetTagsForDripAsync(int[]? idAgents, CancellationToken ct = default);
    Task<IReadOnlyList<ContactTag>> GetCompanySendOnlyTagsAsync(CancellationToken ct = default);
    Task<ContactTag> AddTagAsync(ContactTag tag, CancellationToken ct = default);
    Task UpdateTagAsync(ContactTag tag, CancellationToken ct = default);
    Task TagContactsAsync(int[] idTags, int[] idContacts, CancellationToken ct = default);
    Task FlagContactsAsync(string[] flags, int[] idContacts, CancellationToken ct = default);
    Task RemoveTagsAsync(int[] idTags, CancellationToken ct = default);
    Task RemoveTagFromAllContactsAsync(int idTag, CancellationToken ct = default);

    // ── Lookups ────────────────────────────────────────────────────────────
    Task<IReadOnlyList<ContactType>> GetTypesAsync(int? idWebsite, CancellationToken ct = default);
    Task<IReadOnlyList<ContactType>> GetTypesByContactAsync(int idContact, CancellationToken ct = default);
    Task<IReadOnlyList<ContactPhoneType>> GetPhoneTypesAsync(CancellationToken ct = default);
    Task<IReadOnlyList<ContactRelationshipType>> GetRelationshipTypesAsync(CancellationToken ct = default);
    Task<IReadOnlyList<ContactCompany>> GetCompaniesBySearchTermAsync(string term, int count, CancellationToken ct = default);
    Task<IReadOnlyList<ETeamMember>> GetETeamMembersAsync(CancellationToken ct = default);
    Task<IReadOnlyList<ContactConsultant>> GetGtsConsultantsAsync(CancellationToken ct = default);

    // ── Family members ─────────────────────────────────────────────────────
    Task<IReadOnlyList<ContactFamilyMember>> GetFamilyMembersAsync(int idContact, CancellationToken ct = default);
    Task ConvertFamilyMemberToContactAsync(int idContactFamilyMember, int idContact, string firstName, string lastName, string email, int[] contactTypeIds, CancellationToken ct = default);

    // ── Activity ───────────────────────────────────────────────────────────
    Task<IReadOnlyList<ActivityQuestion>> GetActivityQuestionsAsync(int activityType, CancellationToken ct = default);
    Task AddActivityAsync(int idContact, int idLead, int activityType, string? comments, string? idRecord, string? idAgent, CancellationToken ct = default);

    // ── Bulk operations ────────────────────────────────────────────────────
    Task BulkUpdateStatusAsync(int[] idContacts, int idContactStatus, CancellationToken ct = default);
    Task BulkUpdateTypesAsync(int[] idContacts, int[] idContactTypes, CancellationToken ct = default);
    Task BulkUpdateAgentAsync(int[] idContacts, string idAgent, CancellationToken ct = default);
    Task BulkUpdateSharedAgentAsync(int[] idContacts, int[] idAppUsers, CancellationToken ct = default);
    Task BulkSyncAsync(int[] idContacts, CancellationToken ct = default);

    // ── Preferences ────────────────────────────────────────────────────────
    Task UpsertPreferenceAsync(int idContact, ListingPreference preference, string preferenceType, CancellationToken ct = default);
    Task DeletePreferenceAsync(int idListingPreference, string preferenceType, CancellationToken ct = default);

    // ── Follow-up / assignments / stats ────────────────────────────────────
    Task<(IReadOnlyList<ContactFollowUp> Items, int TotalCount)> GetFollowUpAsync(ContactFollowUpFilter filter, CancellationToken ct = default);
    Task<WidgetsStats?> GetWidgetsStatsAsync(int idAppUser, CancellationToken ct = default);
    Task<(IReadOnlyList<ContactAssignment> Items, int TotalCount)> GetAssignmentInfoAsync(ContactAssignmentFilter filter, CancellationToken ct = default);

    // ── Matching ───────────────────────────────────────────────────────────
    Task<(IReadOnlyList<ContactListing> Items, int TotalCount)> GetMatchedListingsAsync(ContactMatchedListingsFilter filter, CancellationToken ct = default);
    Task<IReadOnlyList<Contact>> GetMatchingBuyersAsync(int idContact, CancellationToken ct = default);
    Task<IReadOnlyList<Contact>> GetMatchingRentersAsync(int idContact, CancellationToken ct = default);
    Task<IReadOnlyList<AgentMatchingResidentialBuyers>> GetCrossAgentMatchingBuyersAsync(int? idListing, CancellationToken ct = default);

    // ── Spam ───────────────────────────────────────────────────────────────
    Task<(IReadOnlyList<SpamEmail> Items, int TotalCount)> GetSpamEmailsAsync(SpamEmailFilter filter, CancellationToken ct = default);
    Task<bool> CheckIsSpamAsync(int idContact, CancellationToken ct = default);
    Task MarkEmailsAsSpamAsync(string[] emails, bool isSpam, CancellationToken ct = default);
}

// ── Filter / pagination models ──────────────────────────────────────────────

public sealed class ContactSearchFilter
{
    public int IdContext { get; init; }
    public string? Query { get; init; }
    public int? IdAgent { get; init; }
    public string? Status { get; init; }
    public string? Type { get; init; }
    public string? Source { get; init; }
    public bool IncludeDeleted { get; init; }
    public DateTime? CreatedAfter { get; init; }
    public int Page { get; init; } = 1;
    public int PageSize { get; init; } = 50;
}

public sealed class ContactFollowUpFilter
{
    public string? Status { get; init; }
    public bool FollowUpToday { get; init; } = true;
    public int From { get; init; }
    public int? To { get; init; }
    public string OrderBy { get; init; } = "dateassigned";
    public bool Ascending { get; init; }
}

public sealed class ContactAssignmentFilter
{
    public string? IdAgent { get; init; }
    public int? IdAppUserConsultant { get; init; }
    public DateTime StartDate { get; init; } = DateTime.UtcNow.AddDays(-30);
    public DateTime EndDate { get; init; } = DateTime.UtcNow;
    public int From { get; init; }
    public int? To { get; init; }
    public string OrderBy { get; init; } = "dateassigned";
    public bool Ascending { get; init; }
    public string? SearchTerm { get; init; }
}

public sealed class ContactMatchedListingsFilter
{
    public int? IdContact { get; init; }
    public decimal? MinPrice { get; init; }
    public decimal? MaxPrice { get; init; }
    public int? Bedrooms { get; init; }
    public int? Bathrooms { get; init; }
    public string[]? Locations { get; init; }
    public string[]? PropertyTypes { get; init; }
    public string[]? Channels { get; init; }
    public int From { get; init; }
    public int To { get; init; } = 15;
}

public sealed class SpamEmailFilter
{
    public int From { get; init; }
    public int To { get; init; } = 10;
    public string OrderBy { get; init; } = "email";
    public bool Ascending { get; init; } = true;
    public string? SearchTerm { get; init; }
}

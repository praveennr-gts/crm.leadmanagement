using Dapper;
using Gabriels.CRM.Domain.Entities.Contacts;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Options;
using Gabriels.CRM.Shared.Results;
using MapsterMapper;
using Microsoft.Extensions.Options;

namespace Gabriels.CRM.Infrastructure.Data.Repositories;

/// <summary>
/// Replaces ContactDAL from the legacy DataAccessLayer.
/// Dapper queries and stored procedure calls preserved exactly.
/// SqlConnection management replaced with IDbConnectionFactory.
/// SQL timeouts from IOptions&lt;CrmOptions&gt; replacing ConfigurationManager.AppSettings.
/// </summary>
public sealed class ContactRepository(
    IDbConnectionFactory connectionFactory,
    IOptions<CrmOptions> opts,
    IMapper mapper) : IContactRepository
{
    private readonly int _timeout = opts.Value.SqlTimeout;

    // ── Core CRUD ──────────────────────────────────────────────────────────

    public async Task<Contact?> GetByIdAsync(int idContact, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        var result = await conn.QueryFirstOrDefaultAsync<dynamic>(new CommandDefinition(
            "usp_CRM_GetContactById",
            new { IdContact = idContact },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));

        return result is null ? null : mapper.Map<Contact>(result);
    }

    public async Task<PagedResult<Contact>> SearchAsync(ContactSearchFilter filter, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        var multi = await conn.QueryMultipleAsync(new CommandDefinition(
            "usp_CRM_SearchContacts",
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

        var contacts = (await multi.ReadAsync<dynamic>()).Select(r => mapper.Map<Contact>((object)r)).ToList();
        var totalCount = await multi.ReadFirstAsync<int>();

        return PagedResult<Contact>.Create(contacts, totalCount, filter.Page, filter.PageSize);
    }

    public async Task<IReadOnlyList<Contact>> GetByAgentAsync(int idAgent, int idContext, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        var results = await conn.QueryAsync<dynamic>(new CommandDefinition(
            "usp_CRM_GetContactsByAgent",
            new { IdAgent = idAgent, IdContext = idContext },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));

        return results.Select(r => mapper.Map<Contact>((object)r)).ToList().AsReadOnly();
    }

    public async Task<int> CreateAsync(Contact contact, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        return await conn.ExecuteScalarAsync<int>(new CommandDefinition(
            "usp_CRM_CreateContact",
            new
            {
                contact.IdWebsite,
                contact.IdContext,
                contact.FirstName,
                contact.LastName,
                contact.Email,
                contact.Phone,
                contact.MobilePhone,
                contact.Address,
                contact.City,
                contact.State,
                contact.Zip,
                contact.IdAgent,
                contact.Source,
                contact.Status,
                contact.Type
            },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task UpdateAsync(Contact contact, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_UpdateContact",
            new
            {
                contact.IdContact,
                contact.FirstName,
                contact.LastName,
                contact.Email,
                contact.Phone,
                contact.MobilePhone,
                contact.Address,
                contact.City,
                contact.State,
                contact.Zip,
                contact.IdAgent,
                contact.Status,
                contact.Type,
                contact.Notes
            },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task DeleteAsync(int idContact, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_DeleteContact",
            new { IdContact = idContact },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task<IReadOnlyList<Contact>> GetDeletedAsync(int idContext, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        var results = await conn.QueryAsync<dynamic>(new CommandDefinition(
            "usp_CRM_GetDeletedContacts",
            new { IdContext = idContext },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));

        return results.Select(r => mapper.Map<Contact>((object)r)).ToList().AsReadOnly();
    }

    public async Task RestoreAsync(int idContact, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_RestoreContact",
            new { IdContact = idContact },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task BulkDeleteAsync(int[] idContacts, bool markAsSpam, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_BulkDeleteContacts",
            new { IdContacts = string.Join(",", idContacts), MarkAsSpam = markAsSpam },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task ConvertToLeadAsync(int idContact, int[] contactTypeIds, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_ConvertContactToLead",
            new { IdContact = idContact, ContactTypeIds = string.Join(",", contactTypeIds) },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    // ── Change log ─────────────────────────────────────────────────────────

    public async Task<IReadOnlyList<ContactChangeLog>> GetUnprocessedChangeLogsAsync(CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        var results = await conn.QueryAsync<ContactChangeLog>(new CommandDefinition(
            "usp_CRM_GetUnprocessedContactChangeLogs",
            commandTimeout: _timeout,
            cancellationToken: ct));
        return results.ToList().AsReadOnly();
    }

    public async Task UpdateChangeLogStatusAsync(int idContactChangeLog, string status, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_UpdateContactChangeLogStatus",
            new { IdContactChangeLog = idContactChangeLog, Status = status },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task<Contact?> GetByExternalSyncIdAsync(string externalSyncId, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        var result = await conn.QueryFirstOrDefaultAsync<dynamic>(new CommandDefinition(
            "usp_CRM_GetContactByExternalSyncId",
            new { ExternalSyncId = externalSyncId },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));

        return result is null ? null : mapper.Map<Contact>(result);
    }

    // ── Notes ──────────────────────────────────────────────────────────────

    public async Task<(IReadOnlyList<ContactNote> Items, int TotalCount)> GetNotesAsync(
        int idContact, int from = 0, int? to = null, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        var multi = await conn.QueryMultipleAsync(new CommandDefinition(
            "usp_CRM_GetContactNotes",
            new { IdContact = idContact, From = from, To = to },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));

        var items = (await multi.ReadAsync<ContactNote>()).ToList().AsReadOnly();
        var total = await multi.ReadFirstAsync<int>();
        return (items, total);
    }

    public async Task AddNoteAsync(ContactNote note, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_AddContactNote",
            new { note.IdContact, note.Note, CreatedAt = note.CreatedAt == default ? DateTime.UtcNow : note.CreatedAt },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task UpdateNoteAsync(ContactNote note, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_UpdateContactNote",
            new { note.IdContactNote, note.Note },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task DeleteNoteAsync(int idContactNote, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_DeleteContactNote",
            new { IdContactNote = idContactNote },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    // ── Tags ───────────────────────────────────────────────────────────────

    public async Task<IReadOnlyList<ContactTag>> GetTagsAsync(
        bool includePredefined, bool includeCompany, bool includeCompanySendOnly,
        bool includeCreatedByInfo, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        var results = await conn.QueryAsync<ContactTag>(new CommandDefinition(
            "usp_CRM_GetContactTags",
            new
            {
                IncludePredefined = includePredefined,
                IncludeCompany = includeCompany,
                IncludeCompanySendOnly = includeCompanySendOnly,
                IncludeCreatedByInfo = includeCreatedByInfo
            },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
        return results.ToList().AsReadOnly();
    }

    public async Task<IReadOnlyList<ContactTag>> GetTagsForDripAsync(int[]? idAgents, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        var results = await conn.QueryAsync<ContactTag>(new CommandDefinition(
            "usp_CRM_GetContactTagsForDrip",
            new { IdAgents = idAgents is null ? null : string.Join(",", idAgents) },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
        return results.ToList().AsReadOnly();
    }

    public async Task<IReadOnlyList<ContactTag>> GetCompanySendOnlyTagsAsync(CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        var results = await conn.QueryAsync<ContactTag>(new CommandDefinition(
            "usp_CRM_GetCompanySendOnlyContactTags",
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
        return results.ToList().AsReadOnly();
    }

    public async Task<ContactTag> AddTagAsync(ContactTag tag, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        var idTag = await conn.ExecuteScalarAsync<int>(new CommandDefinition(
            "usp_CRM_AddContactTag",
            new { tag.Name, tag.Color, tag.IdTagType },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
        tag.IdTag = idTag;
        return tag;
    }

    public async Task UpdateTagAsync(ContactTag tag, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_UpdateContactTag",
            new { tag.IdTag, tag.Name, tag.Color, tag.IdTagType },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task TagContactsAsync(int[] idTags, int[] idContacts, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_TagContacts",
            new { IdTags = string.Join(",", idTags), IdContacts = string.Join(",", idContacts) },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task FlagContactsAsync(string[] flags, int[] idContacts, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_FlagContacts",
            new { Flags = string.Join(",", flags), IdContacts = string.Join(",", idContacts) },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task RemoveTagsAsync(int[] idTags, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_RemoveContactTags",
            new { IdTags = string.Join(",", idTags) },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task RemoveTagFromAllContactsAsync(int idTag, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_RemoveContactTagFromAllContacts",
            new { IdTag = idTag },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    // ── Lookups ────────────────────────────────────────────────────────────

    public async Task<IReadOnlyList<ContactType>> GetTypesAsync(int? idWebsite, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        var results = await conn.QueryAsync<ContactType>(new CommandDefinition(
            "usp_CRM_GetContactTypes",
            new { IdWebsite = idWebsite },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
        return results.ToList().AsReadOnly();
    }

    public async Task<IReadOnlyList<ContactType>> GetTypesByContactAsync(int idContact, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        var results = await conn.QueryAsync<ContactType>(new CommandDefinition(
            "usp_CRM_GetContactTypesByIdContact",
            new { IdContact = idContact },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
        return results.ToList().AsReadOnly();
    }

    public async Task<IReadOnlyList<ContactPhoneType>> GetPhoneTypesAsync(CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        var results = await conn.QueryAsync<ContactPhoneType>(new CommandDefinition(
            "usp_CRM_GetContactPhoneTypes",
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
        return results.ToList().AsReadOnly();
    }

    public async Task<IReadOnlyList<ContactRelationshipType>> GetRelationshipTypesAsync(CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        var results = await conn.QueryAsync<ContactRelationshipType>(new CommandDefinition(
            "usp_CRM_GetContactRelationshipTypes",
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
        return results.ToList().AsReadOnly();
    }

    public async Task<IReadOnlyList<ContactCompany>> GetCompaniesBySearchTermAsync(
        string term, int count, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        var results = await conn.QueryAsync<ContactCompany>(new CommandDefinition(
            "usp_CRM_GetContactCompaniesBySearchTerm",
            new { Term = term, Count = count },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
        return results.ToList().AsReadOnly();
    }

    public async Task<IReadOnlyList<ETeamMember>> GetETeamMembersAsync(CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        var results = await conn.QueryAsync<ETeamMember>(new CommandDefinition(
            "usp_CRM_GetETeamMembers",
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
        return results.ToList().AsReadOnly();
    }

    public async Task<IReadOnlyList<ContactConsultant>> GetGtsConsultantsAsync(CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        var results = await conn.QueryAsync<ContactConsultant>(new CommandDefinition(
            "usp_CRM_GetGtsConsultants",
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
        return results.ToList().AsReadOnly();
    }

    // ── Family members ─────────────────────────────────────────────────────

    public async Task<IReadOnlyList<ContactFamilyMember>> GetFamilyMembersAsync(
        int idContact, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        var results = await conn.QueryAsync<ContactFamilyMember>(new CommandDefinition(
            "usp_CRM_GetContactFamilyMembers",
            new { IdContact = idContact },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
        return results.ToList().AsReadOnly();
    }

    public async Task ConvertFamilyMemberToContactAsync(
        int idContactFamilyMember, int idContact, string firstName, string lastName,
        string email, int[] contactTypeIds, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_ConvertFamilyMemberToContact",
            new
            {
                IdContactFamilyMember = idContactFamilyMember,
                IdContact = idContact,
                FirstName = firstName,
                LastName = lastName,
                Email = email,
                ContactTypeIds = string.Join(",", contactTypeIds)
            },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    // ── Activity ───────────────────────────────────────────────────────────

    public async Task<IReadOnlyList<ActivityQuestion>> GetActivityQuestionsAsync(
        int activityType, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        var results = await conn.QueryAsync<ActivityQuestion>(new CommandDefinition(
            "usp_CRM_GetActivityQuestions",
            new { ActivityType = activityType },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
        return results.ToList().AsReadOnly();
    }

    public async Task AddActivityAsync(
        int idContact, int idLead, int activityType, string? comments,
        string? idRecord, string? idAgent, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_AddContactActivity",
            new
            {
                IdContact = idContact,
                IdLead = idLead,
                ActivityType = activityType,
                Comments = comments,
                IdRecord = idRecord,
                IdAgent = idAgent
            },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    // ── Bulk operations ────────────────────────────────────────────────────

    public async Task BulkUpdateStatusAsync(int[] idContacts, int idContactStatus, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_BulkUpdateContactStatus",
            new { IdContacts = string.Join(",", idContacts), IdContactStatus = idContactStatus },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task BulkUpdateTypesAsync(int[] idContacts, int[] idContactTypes, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_BulkUpdateContactTypes",
            new
            {
                IdContacts = string.Join(",", idContacts),
                IdContactTypes = string.Join(",", idContactTypes)
            },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task BulkUpdateAgentAsync(int[] idContacts, string idAgent, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_BulkUpdateContactAgent",
            new { IdContacts = string.Join(",", idContacts), IdAgent = idAgent },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task BulkUpdateSharedAgentAsync(int[] idContacts, int[] idAppUsers, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_BulkUpdateContactSharedAgent",
            new
            {
                IdContacts = string.Join(",", idContacts),
                IdAppUsers = string.Join(",", idAppUsers)
            },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task BulkSyncAsync(int[] idContacts, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_BulkSyncContacts",
            new { IdContacts = string.Join(",", idContacts) },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    // ── Preferences ────────────────────────────────────────────────────────

    public async Task UpsertPreferenceAsync(
        int idContact, ListingPreference preference, string preferenceType, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_UpsertContactPreference",
            new
            {
                IdContact = idContact,
                PreferenceType = preferenceType,
                preference.IdListingPreference,
                preference.MinPrice,
                preference.MaxPrice,
                preference.Bedrooms,
                preference.Bathrooms,
                preference.City,
                preference.State,
                preference.Zip,
                preference.CityRegionId,
                preference.Active
            },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task DeletePreferenceAsync(int idListingPreference, string preferenceType, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_DeleteContactPreference",
            new { IdListingPreference = idListingPreference, PreferenceType = preferenceType },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    // ── Follow-up / assignments / stats ────────────────────────────────────

    public async Task<(IReadOnlyList<ContactFollowUp> Items, int TotalCount)> GetFollowUpAsync(
        ContactFollowUpFilter filter, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        var multi = await conn.QueryMultipleAsync(new CommandDefinition(
            "usp_CRM_GetFollowUpContacts",
            new
            {
                filter.Status,
                filter.FollowUpToday,
                filter.From,
                filter.To,
                filter.OrderBy,
                filter.Ascending
            },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));

        var items = (await multi.ReadAsync<ContactFollowUp>()).ToList().AsReadOnly();
        var total = await multi.ReadFirstAsync<int>();
        return (items, total);
    }

    public async Task<WidgetsStats?> GetWidgetsStatsAsync(int idAppUser, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        var result = await conn.QueryFirstOrDefaultAsync<WidgetsStats>(new CommandDefinition(
            "usp_CRM_GetWidgetsStats",
            new { IdAppUser = idAppUser },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
        return result;
    }

    public async Task<(IReadOnlyList<ContactAssignment> Items, int TotalCount)> GetAssignmentInfoAsync(
        ContactAssignmentFilter filter, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        var multi = await conn.QueryMultipleAsync(new CommandDefinition(
            "usp_CRM_GetContactAssignmentInfo",
            new
            {
                filter.IdAgent,
                filter.IdAppUserConsultant,
                filter.StartDate,
                filter.EndDate,
                filter.From,
                filter.To,
                filter.OrderBy,
                filter.Ascending,
                filter.SearchTerm
            },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));

        var items = (await multi.ReadAsync<ContactAssignment>()).ToList().AsReadOnly();
        var total = await multi.ReadFirstAsync<int>();
        return (items, total);
    }

    // ── Matching ───────────────────────────────────────────────────────────

    public async Task<(IReadOnlyList<ContactListing> Items, int TotalCount)> GetMatchedListingsAsync(
        ContactMatchedListingsFilter filter, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        var multi = await conn.QueryMultipleAsync(new CommandDefinition(
            "usp_CRM_GetContactMatchedListings",
            new
            {
                filter.IdContact,
                filter.MinPrice,
                filter.MaxPrice,
                filter.Bedrooms,
                filter.Bathrooms,
                Locations = filter.Locations is null ? null : string.Join(",", filter.Locations),
                PropertyTypes = filter.PropertyTypes is null ? null : string.Join(",", filter.PropertyTypes),
                Channels = filter.Channels is null ? null : string.Join(",", filter.Channels),
                filter.From,
                filter.To
            },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));

        var items = (await multi.ReadAsync<ContactListing>()).ToList().AsReadOnly();
        var total = await multi.ReadFirstAsync<int>();
        return (items, total);
    }

    // ── Spam ───────────────────────────────────────────────────────────────

    public async Task<(IReadOnlyList<SpamEmail> Items, int TotalCount)> GetSpamEmailsAsync(
        SpamEmailFilter filter, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        var multi = await conn.QueryMultipleAsync(new CommandDefinition(
            "usp_CRM_GetSpamEmails",
            new
            {
                filter.From,
                filter.To,
                filter.OrderBy,
                filter.Ascending,
                filter.SearchTerm
            },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));

        var items = (await multi.ReadAsync<SpamEmail>()).ToList().AsReadOnly();
        var total = await multi.ReadFirstAsync<int>();
        return (items, total);
    }

    public async Task<bool> CheckIsSpamAsync(int idContact, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        return await conn.ExecuteScalarAsync<bool>(new CommandDefinition(
            "usp_CRM_CheckContactIsSpam",
            new { IdContact = idContact },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task MarkEmailsAsSpamAsync(string[] emails, bool isSpam, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_MarkEmailsAsSpam",
            new { Emails = string.Join(",", emails), IsSpam = isSpam },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task<IReadOnlyList<Contact>> GetMatchingBuyersAsync(int idContact, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        var results = await conn.QueryAsync<dynamic>(new CommandDefinition(
            "usp_CRM_GetMatchingBuyersByContact",
            new { IdContact = idContact },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
        return results.Select<dynamic, Contact>(r => mapper.Map<Contact>(r)).ToList().AsReadOnly();
    }

    public async Task<IReadOnlyList<Contact>> GetMatchingRentersAsync(int idContact, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        var results = await conn.QueryAsync<dynamic>(new CommandDefinition(
            "usp_CRM_GetMatchingRentersByContact",
            new { IdContact = idContact },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
        return results.Select<dynamic, Contact>(r => mapper.Map<Contact>(r)).ToList().AsReadOnly();
    }

    public async Task<IReadOnlyList<AgentMatchingResidentialBuyers>> GetCrossAgentMatchingBuyersAsync(int? idListing, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        var results = await conn.QueryAsync<AgentMatchingResidentialBuyers>(new CommandDefinition(
            "usp_CRM_GetCrossAgentMatchingBuyers",
            new { IdListing = idListing },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
        return results.ToList();
    }
}

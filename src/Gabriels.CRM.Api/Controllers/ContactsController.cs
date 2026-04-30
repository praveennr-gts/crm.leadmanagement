using Gabriels.CRM.Application.Commands.Contacts;
using Gabriels.CRM.Application.Queries.Contacts;
using Gabriels.CRM.Application.Queries.Listings;
using Gabriels.CRM.Domain.Entities.Contacts;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.ContextProviders;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Gabriels.CRM.Api.Controllers;

/// <summary>
/// Replaces ContactsHandler.ashx — full contact management surface.
/// ~60 legacy actions mapped to RESTful endpoints.
/// </summary>
[ApiController]
[Route("api/v{version:apiVersion}/contacts")]
[Authorize]
[EnableRateLimiting("per-user")]
public sealed class ContactsController(
    IMediator mediator,
    ICurrentUserProvider currentUser) : ControllerBase
{

    // ── Core CRUD ──────────────────────────────────────────────────────────

    [HttpGet("{idContact:int}")]
    public async Task<IActionResult> GetById(int idContact, CancellationToken ct)
    {
        var result = await mediator.Send(new GetContactQuery(idContact), ct);
        return result.IsSuccess ? Ok(result.Value) : NotFound(result.Error);
    }

    [HttpGet]
    public async Task<IActionResult> Search([FromQuery] ContactSearchFilter filter, CancellationToken ct)
    {
        var result = await mediator.Send(new SearchContactsQuery { Filter = filter }, ct);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Error);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateContactCommand command, CancellationToken ct)
    {
        var result = await mediator.Send(command, ct);
        return result.IsSuccess
            ? CreatedAtAction(nameof(GetById), new { idContact = result.Value }, result.Value)
            : BadRequest(result.Error);
    }

    [HttpPut("{idContact:int}")]
    public async Task<IActionResult> Update(int idContact, [FromBody] UpdateContactRequest request, CancellationToken ct)
    {
        var result = await mediator.Send(new UpdateContactCommand
        {
            IdContact = idContact,
            FirstName = request.FirstName ?? string.Empty,
            LastName = request.LastName ?? string.Empty,
            Email = request.Email,
            Phone = request.Phone,
            MobilePhone = request.MobilePhone,
            Address = request.Address,
            City = request.City,
            State = request.State,
            Zip = request.Zip,
            IdAgent = request.IdAgent,
            Status = request.Status,
            Type = request.Type,
            Notes = request.Notes
        }, ct);
        return result.IsSuccess ? NoContent() : BadRequest(result.Error);
    }

    [HttpDelete("{idContact:int}")]
    public async Task<IActionResult> Delete(int idContact, CancellationToken ct)
    {
        var result = await mediator.Send(new DeleteContactCommand(idContact), ct);
        return result.IsSuccess ? NoContent() : NotFound(result.Error);
    }

    [HttpDelete]
    public async Task<IActionResult> BulkDelete([FromBody] BulkDeleteContactsRequest request, CancellationToken ct)
    {
        var result = await mediator.Send(new BulkDeleteContactsCommand(request.IdContacts, request.MarkAsSpam), ct);
        return result.IsSuccess ? NoContent() : BadRequest(result.Error);
    }

    [HttpPost("{idContact:int}/index")]
    [Authorize(Roles = "Admin,SyncManager")]
    public async Task<IActionResult> Index(int idContact, CancellationToken ct)
    {
        var result = await mediator.Send(new IndexContactCommand(idContact), ct);
        return result.IsSuccess ? Ok() : BadRequest(result.Error);
    }

    // ── Convert / assign ───────────────────────────────────────────────────

    [HttpPost("{idContact:int}/convert-to-lead")]
    public async Task<IActionResult> ConvertToLead(int idContact, [FromBody] ConvertToLeadRequest request, CancellationToken ct)
    {
        var result = await mediator.Send(new ConvertContactToLeadCommand(idContact, request.ContactTypeIds), ct);
        return result.IsSuccess ? Ok() : BadRequest(result.Error);
    }

    // ── Bulk operations ────────────────────────────────────────────────────

    [HttpPut("bulk/status")]
    public async Task<IActionResult> BulkUpdateStatus([FromBody] BulkUpdateStatusRequest request, CancellationToken ct)
    {
        var result = await mediator.Send(new BulkUpdateContactStatusCommand(request.IdContacts, request.IdContactStatus), ct);
        return result.IsSuccess ? NoContent() : BadRequest(result.Error);
    }

    [HttpPut("bulk/types")]
    public async Task<IActionResult> BulkUpdateTypes([FromBody] BulkUpdateTypesRequest request, CancellationToken ct)
    {
        var result = await mediator.Send(new BulkUpdateContactTypesCommand(request.IdContacts, request.IdContactTypes), ct);
        return result.IsSuccess ? NoContent() : BadRequest(result.Error);
    }

    [HttpPut("bulk/agent")]
    public async Task<IActionResult> BulkUpdateAgent([FromBody] BulkUpdateAgentRequest request, CancellationToken ct)
    {
        var result = await mediator.Send(new BulkUpdateContactAgentCommand(request.IdContacts, request.IdAgent), ct);
        return result.IsSuccess ? NoContent() : BadRequest(result.Error);
    }

    [HttpPut("bulk/shared-agent")]
    public async Task<IActionResult> BulkUpdateSharedAgent([FromBody] BulkUpdateSharedAgentRequest request, CancellationToken ct)
    {
        var result = await mediator.Send(new BulkUpdateContactSharedAgentCommand(request.IdContacts, request.IdAppUsers), ct);
        return result.IsSuccess ? NoContent() : BadRequest(result.Error);
    }

    [HttpPost("bulk/sync")]
    public async Task<IActionResult> BulkSync([FromBody] BulkSyncRequest request, CancellationToken ct)
    {
        var result = await mediator.Send(new BulkSyncContactsCommand(request.IdContacts), ct);
        return result.IsSuccess ? Accepted() : BadRequest(result.Error);
    }

    // ── Tags ───────────────────────────────────────────────────────────────

    [HttpGet("tags")]
    public async Task<IActionResult> GetTags(
        [FromQuery] bool includePredefined = true,
        [FromQuery] bool includeCompany = true,
        [FromQuery] bool includeCreatedByInfo = false,
        CancellationToken ct = default)
    {
        var result = await mediator.Send(
            new GetContactTagsQuery(includePredefined, includeCompany, false, includeCreatedByInfo), ct);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Error);
    }

    [HttpGet("tags/drip")]
    public async Task<IActionResult> GetTagsForDrip([FromQuery] int[]? idAgents, CancellationToken ct)
    {
        var result = await mediator.Send(new GetContactTagsForDripQuery(idAgents), ct);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Error);
    }

    [HttpGet("tags/send-only")]
    public async Task<IActionResult> GetSendOnlyTags(CancellationToken ct)
    {
        var result = await mediator.Send(new GetCompanySendOnlyTagsQuery(), ct);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Error);
    }

    [HttpPost("tags")]
    public async Task<IActionResult> AddTag([FromBody] ContactTagRequest request, CancellationToken ct)
    {
        var result = await mediator.Send(new AddContactTagCommand(request.Name, request.Color, request.IdTagType), ct);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Error);
    }

    [HttpPut("tags/{idTag:int}")]
    public async Task<IActionResult> UpdateTag(int idTag, [FromBody] ContactTagRequest request, CancellationToken ct)
    {
        var result = await mediator.Send(new UpdateContactTagCommand(idTag, request.Name, request.Color, request.IdTagType), ct);
        return result.IsSuccess ? NoContent() : BadRequest(result.Error);
    }

    [HttpPost("tag")]
    public async Task<IActionResult> TagContacts([FromBody] TagContactsRequest request, CancellationToken ct)
    {
        var result = await mediator.Send(new TagContactsCommand(request.IdTags, request.IdContacts), ct);
        return result.IsSuccess ? NoContent() : BadRequest(result.Error);
    }

    [HttpPost("flag")]
    public async Task<IActionResult> FlagContacts([FromBody] FlagContactsRequest request, CancellationToken ct)
    {
        var result = await mediator.Send(new FlagContactsCommand(request.IdContacts, request.Flags), ct);
        return result.IsSuccess ? NoContent() : BadRequest(result.Error);
    }

    [HttpDelete("tags")]
    public async Task<IActionResult> RemoveTags([FromBody] RemoveTagsRequest request, CancellationToken ct)
    {
        var result = await mediator.Send(new RemoveTagsCommand(request.IdTags), ct);
        return result.IsSuccess ? NoContent() : BadRequest(result.Error);
    }

    [HttpDelete("tags/{idTag:int}/all")]
    public async Task<IActionResult> RemoveTagFromAll(int idTag, CancellationToken ct)
    {
        var result = await mediator.Send(new RemoveTagFromAllContactsCommand(idTag), ct);
        return result.IsSuccess ? NoContent() : BadRequest(result.Error);
    }

    // ── Activities ─────────────────────────────────────────────────────────

    [HttpGet("activity-questions")]
    public async Task<IActionResult> GetActivityQuestions([FromQuery] int activityType, CancellationToken ct)
    {
        var result = await mediator.Send(new GetActivityQuestionsQuery(activityType), ct);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Error);
    }

    [HttpPost("{idContact:int}/activities")]
    public async Task<IActionResult> AddActivity(int idContact, [FromBody] AddActivityRequest request, CancellationToken ct)
    {
        var result = await mediator.Send(new AddContactActivityCommand(
            idContact, request.IdLead, request.IdActivityType,
            request.Comments, request.IdRecord, request.IdAgent), ct);
        return result.IsSuccess ? Ok() : BadRequest(result.Error);
    }

    // ── Notes ──────────────────────────────────────────────────────────────

    [HttpGet("{idContact:int}/notes")]
    public async Task<IActionResult> GetNotes(int idContact, [FromQuery] int from = 0, [FromQuery] int? to = null, CancellationToken ct = default)
    {
        var result = await mediator.Send(new GetContactNotesQuery(idContact, from, to), ct);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Error);
    }

    [HttpPost("{idContact:int}/notes")]
    public async Task<IActionResult> AddNote(int idContact, [FromBody] ContactNoteRequest request, CancellationToken ct)
    {
        var result = await mediator.Send(new AddContactNoteCommand(idContact, request.Note), ct);
        return result.IsSuccess ? Ok() : BadRequest(result.Error);
    }

    [HttpPut("{idContact:int}/notes/{idNote:int}")]
    public async Task<IActionResult> UpdateNote(int idContact, int idNote, [FromBody] ContactNoteRequest request, CancellationToken ct)
    {
        var result = await mediator.Send(new UpdateContactNoteCommand(idNote, idContact, request.Note), ct);
        return result.IsSuccess ? NoContent() : BadRequest(result.Error);
    }

    [HttpDelete("{idContact:int}/notes/{idNote:int}")]
    public async Task<IActionResult> DeleteNote(int idContact, int idNote, CancellationToken ct)
    {
        var result = await mediator.Send(new DeleteContactNoteCommand(idNote, idContact), ct);
        return result.IsSuccess ? NoContent() : NotFound(result.Error);
    }

    // ── Family members ─────────────────────────────────────────────────────

    [HttpGet("{idContact:int}/family-members")]
    public async Task<IActionResult> GetFamilyMembers(int idContact, CancellationToken ct)
    {
        var result = await mediator.Send(new GetContactFamilyMembersQuery(idContact), ct);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Error);
    }

    [HttpPost("{idContact:int}/family-members/{idMember:int}/convert")]
    public async Task<IActionResult> ConvertFamilyMember(
        int idContact, int idMember, [FromBody] ConvertFamilyMemberRequest request, CancellationToken ct)
    {
        var result = await mediator.Send(new ConvertFamilyMemberToContactCommand(
            idMember, idContact, request.FirstName, request.LastName, request.Email, request.ContactTypeIds), ct);
        return result.IsSuccess ? Ok() : BadRequest(result.Error);
    }

    // ── Property preferences ───────────────────────────────────────────────

    [HttpPut("{idContact:int}/preferences/buyer")]
    public async Task<IActionResult> UpsertBuyerPreference(int idContact, [FromBody] ListingPreferenceRequest request, CancellationToken ct)
    {
        var result = await mediator.Send(new UpsertContactPreferenceCommand(idContact, "buyer", request.ToEntity()), ct);
        return result.IsSuccess ? NoContent() : BadRequest(result.Error);
    }

    [HttpPut("{idContact:int}/preferences/renter")]
    public async Task<IActionResult> UpsertRenterPreference(int idContact, [FromBody] ListingPreferenceRequest request, CancellationToken ct)
    {
        var result = await mediator.Send(new UpsertContactPreferenceCommand(idContact, "renter", request.ToEntity()), ct);
        return result.IsSuccess ? NoContent() : BadRequest(result.Error);
    }

    [HttpPut("{idContact:int}/preferences/seller")]
    public async Task<IActionResult> UpsertSellerPreference(int idContact, [FromBody] ListingPreferenceRequest request, CancellationToken ct)
    {
        var result = await mediator.Send(new UpsertContactPreferenceCommand(idContact, "seller", request.ToEntity()), ct);
        return result.IsSuccess ? NoContent() : BadRequest(result.Error);
    }

    [HttpPut("{idContact:int}/preferences/landlord")]
    public async Task<IActionResult> UpsertLandlordPreference(int idContact, [FromBody] ListingPreferenceRequest request, CancellationToken ct)
    {
        var result = await mediator.Send(new UpsertContactPreferenceCommand(idContact, "landlord", request.ToEntity()), ct);
        return result.IsSuccess ? NoContent() : BadRequest(result.Error);
    }

    [HttpDelete("{idContact:int}/preferences/{idPreference:int}/{type}")]
    public async Task<IActionResult> DeletePreference(int idContact, int idPreference, string type, CancellationToken ct)
    {
        var result = await mediator.Send(new DeleteContactPreferenceCommand(idPreference, idContact, type), ct);
        return result.IsSuccess ? NoContent() : NotFound(result.Error);
    }

    // ── Matched listings ───────────────────────────────────────────────────

    [HttpGet("{idContact:int}/matched-listings")]
    public async Task<IActionResult> GetMatchedListings(int idContact, [FromQuery] ContactMatchedListingsFilter filter, CancellationToken ct)
    {
        var filterWithContact = new ContactMatchedListingsFilter
        {
            IdContact = idContact,
            MinPrice = filter.MinPrice,
            MaxPrice = filter.MaxPrice,
            Bedrooms = filter.Bedrooms,
            Bathrooms = filter.Bathrooms,
            Locations = filter.Locations,
            PropertyTypes = filter.PropertyTypes,
            Channels = filter.Channels,
            From = filter.From,
            To = filter.To
        };
        var result = await mediator.Send(new GetContactMatchedListingsQuery(filterWithContact), ct);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Error);
    }

    [HttpGet("{idContact:int}/matching-buyers")]
    public async Task<IActionResult> GetMatchingBuyers(int idContact, CancellationToken ct)
    {
        var result = await mediator.Send(new GetMatchingBuyersQuery(idContact), ct);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Error);
    }

    [HttpGet("{idContact:int}/matching-renters")]
    public async Task<IActionResult> GetMatchingRenters(int idContact, CancellationToken ct)
    {
        var result = await mediator.Send(new GetMatchingRentersQuery(idContact), ct);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Error);
    }

    [HttpGet("matching-buyers/cross-agent")]
    public async Task<IActionResult> GetCrossAgentMatchingBuyers([FromQuery] int? idListing, CancellationToken ct = default)
    {
        var result = await mediator.Send(new GetCrossAgentMatchingBuyersQuery(idListing), ct);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Error);
    }

    [HttpPost("{idContact:int}/contact-agent")]
    public async Task<IActionResult> ContactLeadAgent(int idContact, [FromBody] ContactAgentRequest request, CancellationToken ct)
    {
        var result = await mediator.Send(new Gabriels.CRM.Application.Commands.Notifications.NotifyContactAgentCommand(idContact, request.IdAgent, request.Message), ct);
        return result.IsSuccess ? Ok() : BadRequest(result.Error);
    }

    // ── Lookup / assignment info ───────────────────────────────────────────

    [HttpGet("assignment-info")]
    public async Task<IActionResult> GetAssignmentInfo([FromQuery] ContactAssignmentFilter filter, CancellationToken ct)
    {
        var result = await mediator.Send(new GetContactAssignmentInfoQuery(filter), ct);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Error);
    }

    [HttpGet("follow-up")]
    public async Task<IActionResult> GetFollowUp([FromQuery] ContactFollowUpFilter filter, CancellationToken ct)
    {
        var result = await mediator.Send(new GetContactFollowUpQuery(filter), ct);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Error);
    }

    [HttpGet("widgets-stats")]
    public async Task<IActionResult> GetWidgetsStats(CancellationToken ct)
    {
        var result = await mediator.Send(new GetWidgetsStatsQuery(currentUser.UserId), ct);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Error);
    }

    [HttpGet("relationship-types")]
    public async Task<IActionResult> GetRelationshipTypes(CancellationToken ct)
    {
        var result = await mediator.Send(new GetContactRelationshipTypesQuery(), ct);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Error);
    }

    [HttpGet("companies")]
    public async Task<IActionResult> GetCompanies([FromQuery] string term, [FromQuery] int count = 10, CancellationToken ct = default)
    {
        var result = await mediator.Send(new GetContactCompaniesBySearchTermQuery(term, count), ct);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Error);
    }

    [HttpGet("types")]
    public async Task<IActionResult> GetContactTypes([FromQuery] int? idWebsite, CancellationToken ct)
    {
        var result = await mediator.Send(new GetContactTypesQuery(idWebsite), ct);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Error);
    }

    [HttpGet("{idContact:int}/types")]
    public async Task<IActionResult> GetContactTypesByContact(int idContact, CancellationToken ct)
    {
        var result = await mediator.Send(new GetContactTypesByContactQuery(idContact), ct);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Error);
    }

    [HttpGet("phone-types")]
    public async Task<IActionResult> GetPhoneTypes(CancellationToken ct)
    {
        var result = await mediator.Send(new GetContactPhoneTypesQuery(), ct);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Error);
    }

    [HttpGet("{idContact:int}/listing-summary")]
    public async Task<IActionResult> GetListingsSummary(int idContact, CancellationToken ct)
    {
        var result = await mediator.Send(new GetContactListingsSummaryQuery(idContact), ct);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Error);
    }

    [HttpGet("eteam")]
    public async Task<IActionResult> GetETeamMembers(CancellationToken ct)
    {
        var result = await mediator.Send(new GetETeamMembersQuery(), ct);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Error);
    }

    [HttpGet("gts-consultants")]
    public async Task<IActionResult> GetGtsConsultants(CancellationToken ct)
    {
        var result = await mediator.Send(new GetGtsConsultantsQuery(), ct);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Error);
    }

    // ── Spam management ────────────────────────────────────────────────────

    [HttpGet("spam-emails")]
    public async Task<IActionResult> GetSpamEmails([FromQuery] SpamEmailFilter filter, CancellationToken ct)
    {
        var result = await mediator.Send(new GetSpamEmailsQuery(filter), ct);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Error);
    }

    [HttpPost("spam-emails")]
    public async Task<IActionResult> MarkEmailsAsSpam([FromBody] MarkSpamRequest request, CancellationToken ct)
    {
        var result = await mediator.Send(new MarkEmailsAsSpamCommand(request.Emails, request.IsSpam), ct);
        return result.IsSuccess ? NoContent() : BadRequest(result.Error);
    }

    [HttpGet("{idContact:int}/is-spam")]
    public async Task<IActionResult> CheckIsSpam(int idContact, CancellationToken ct)
    {
        var result = await mediator.Send(new CheckContactIsSpamQuery(idContact), ct);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Error);
    }
}

// ── Request models ─────────────────────────────────────────────────────────

public sealed record UpdateContactRequest(
    string? FirstName, string? LastName, string? Email, string? Phone,
    string? MobilePhone, string? Address, string? City, string? State, string? Zip,
    int? IdAgent, string? Status, string? Type, string? Notes);

public sealed record ConvertToLeadRequest(int[] ContactTypeIds);
public sealed record BulkDeleteContactsRequest(int[] IdContacts, bool MarkAsSpam);
public sealed record BulkUpdateStatusRequest(int[] IdContacts, int IdContactStatus);
public sealed record BulkUpdateTypesRequest(int[] IdContacts, int[] IdContactTypes);
public sealed record BulkUpdateAgentRequest(int[] IdContacts, string IdAgent);
public sealed record BulkUpdateSharedAgentRequest(int[] IdContacts, int[] IdAppUsers);
public sealed record BulkSyncRequest(int[] IdContacts);
public sealed record ContactTagRequest(string Name, string? Color, int? IdTagType);
public sealed record TagContactsRequest(int[] IdContacts, int[] IdTags);
public sealed record FlagContactsRequest(int[] IdContacts, string[] Flags);
public sealed record RemoveTagsRequest(int[] IdTags);
public sealed record AddActivityRequest(int IdLead, int IdActivityType, string? Comments, string? IdRecord, string? IdAgent);
public sealed record ContactNoteRequest(string Note);
public sealed record ConvertFamilyMemberRequest(string FirstName, string LastName, string Email, int[] ContactTypeIds);
public sealed record ListingPreferenceRequest(
    decimal? MinPrice, decimal? MaxPrice, int? Bedrooms, int? Bathrooms,
    string? City, string? State, string? Zip, decimal? CityRegionId)
{
    public ListingPreference ToEntity() => new()
    {
        MinPrice = MinPrice,
        MaxPrice = MaxPrice,
        Bedrooms = Bedrooms,
        Bathrooms = Bathrooms,
        City = City ?? string.Empty,
        State = State ?? string.Empty,
        Zip = Zip ?? string.Empty,
        CityRegionId = CityRegionId ?? 0,
        Active = true
    };
}
public sealed record ContactAgentRequest(string IdAgent, string? Message);
public sealed record MarkSpamRequest(string[] Emails, bool IsSpam = true);

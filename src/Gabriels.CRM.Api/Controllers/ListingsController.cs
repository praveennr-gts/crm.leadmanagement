using Gabriels.CRM.Application.Commands.Listings;
using Gabriels.CRM.Application.Queries.Listings;
using Gabriels.CRM.Shared.ContextProviders;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using System.Text.Json;

namespace Gabriels.CRM.Api.Controllers;

[ApiController]
[Route("api/v{version:apiVersion}/listings")]
[Authorize]
[EnableRateLimiting("per-user")]
public sealed class ListingsController(
    IMediator mediator,
    ICurrentUserProvider currentUser,
    ILogger<ListingsController> logger) : ControllerBase
{
    // ── Core CRUD ──────────────────────────────────────────────────────────

    [HttpGet("{idListing:int}")]
    [ResponseCache(Duration = 300)]
    public async Task<IActionResult> GetById(int idListing, CancellationToken ct)
    {
        var result = await mediator.Send(new GetListingQuery(idListing), ct);
        return result.IsSuccess ? Ok(result.Value) : NotFound(result.Error);
    }

    [HttpGet]
    public async Task<IActionResult> Search([FromQuery] SearchListingsQuery query, CancellationToken ct)
    {
        var result = await mediator.Send(query, ct);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Error);
    }

    [HttpPost]
    [Authorize(Roles = "Admin,ListingManager")]
    public async Task<IActionResult> Create([FromBody] CreateListingCommand command, CancellationToken ct)
    {
        var result = await mediator.Send(command, ct);
        return result.IsSuccess
            ? CreatedAtAction(nameof(GetById), new { idListing = result.Value }, result.Value)
            : BadRequest(result.Error);
    }

    [HttpPut("{idListing:int}")]
    [Authorize(Roles = "Admin,ListingManager")]
    public async Task<IActionResult> Update(int idListing, [FromBody] UpdateListingCommand command, CancellationToken ct)
    {
        if (idListing != command.IdListing) return BadRequest("Route id does not match body id.");
        var result = await mediator.Send(command, ct);
        return result.IsSuccess ? NoContent() : NotFound(result.Error);
    }

    [HttpDelete("{idListing:int}")]
    [Authorize(Roles = "Admin,ListingManager")]
    public async Task<IActionResult> Delete(int idListing, CancellationToken ct)
    {
        var result = await mediator.Send(new DeleteListingCommand(idListing), ct);
        return result.IsSuccess ? NoContent() : NotFound(result.Error);
    }

    // ── Lookup / search support ────────────────────────────────────────────

    [HttpGet("by-mls/{mlsId}")]
    public async Task<IActionResult> GetByMlsId(string mlsId, CancellationToken ct)
    {
        var result = await mediator.Send(new GetListingByMlsIdQuery(mlsId, currentUser.WebsiteId), ct);
        return result.Value is null ? NotFound() : Ok(result.Value);
    }

    [HttpGet("search-filters")]
    public async Task<IActionResult> GetSearchFilters(CancellationToken ct)
    {
        var result = await mediator.Send(new GetListingSearchFiltersQuery(currentUser.WebsiteId), ct);
        return Ok(result.Value);
    }

    [HttpGet("{idListing:int}/calendar-events")]
    public async Task<IActionResult> GetCalendarEvents(int idListing, CancellationToken ct)
    {
        var result = await mediator.Send(new GetListingMultimediaQuery(idListing), ct);
        return Ok(result.Value);
    }

    [HttpGet("{idListing:int}/multimedia")]
    public async Task<IActionResult> GetMultimedia(int idListing, CancellationToken ct)
    {
        var result = await mediator.Send(new GetListingMultimediaQuery(idListing), ct);
        return Ok(result.Value);
    }

    [HttpGet("market-pulse")]
    public async Task<IActionResult> GetMarketPulseData([FromQuery] MarketPulseRequest request, CancellationToken ct)
    {
        var result = await mediator.Send(new GetMarketPulseDataQuery(request.City, request.Zip, request.PropertyType, currentUser.WebsiteId), ct);
        return Ok(result.Value);
    }

    [HttpGet("{idListing:int}/impressions-report")]
    public async Task<IActionResult> GetImpressionsReport(int idListing, CancellationToken ct)
    {
        var result = await mediator.Send(new GetListingImpressionsReportDataQuery(idListing), ct);
        return Ok(result.Value);
    }

    [HttpGet("regional-corporate-address")]
    public async Task<IActionResult> GetRegionalCorporateAddress(CancellationToken ct)
    {
        var result = await mediator.Send(new GetRegionalCorporateAddressQuery(currentUser.WebsiteId), ct);
        return Ok(result.Value);
    }

    [HttpPost("{idListing:int}/enhance")]
    public async Task<IActionResult> EnhanceListing(int idListing, CancellationToken ct)
    {
        await mediator.Send(new EnhanceListingCommand(idListing, currentUser.WebsiteId), ct);
        return Ok();
    }

    // ── Notes ──────────────────────────────────────────────────────────────

    [HttpGet("{idListing:int}/notes")]
    public async Task<IActionResult> GetNotes(int idListing, CancellationToken ct)
    {
        var result = await mediator.Send(new GetListingNotesQuery(idListing), ct);
        return Ok(result.Value);
    }

    [HttpPost("{idListing:int}/notes")]
    public async Task<IActionResult> AddNote(int idListing, [FromBody] ListingNoteRequest request, CancellationToken ct)
    {
        var result = await mediator.Send(new AddListingNoteCommand(idListing, request.Note, currentUser.UserId), ct);
        return Ok(new { idNote = result.Value });
    }

    [HttpPut("{idListing:int}/notes/{idNote:int}")]
    public async Task<IActionResult> UpdateNote(int idListing, int idNote, [FromBody] ListingNoteRequest request, CancellationToken ct)
    {
        await mediator.Send(new UpdateListingNoteCommand(idNote, request.Note), ct);
        return NoContent();
    }

    [HttpDelete("{idListing:int}/notes/{idNote:int}")]
    public async Task<IActionResult> DeleteNote(int idListing, int idNote, CancellationToken ct)
    {
        await mediator.Send(new DeleteListingNoteCommand(idNote), ct);
        return NoContent();
    }

    // ── Expenses ───────────────────────────────────────────────────────────

    [HttpGet("{idListing:int}/expenses")]
    public async Task<IActionResult> GetExpenses(int idListing, CancellationToken ct)
    {
        var result = await mediator.Send(new GetListingExpensesQuery(idListing), ct);
        return Ok(result.Value);
    }

    [HttpPost("{idListing:int}/expenses")]
    public async Task<IActionResult> AddExpense(int idListing, [FromBody] ListingExpenseRequest request, CancellationToken ct)
    {
        var result = await mediator.Send(new AddListingExpenseCommand(idListing, request.IdCategory, request.Description, request.Amount, request.Date), ct);
        return Ok(new { idExpense = result.Value });
    }

    [HttpDelete("{idListing:int}/expenses/{idExpense:int}")]
    public async Task<IActionResult> DeleteExpense(int idListing, int idExpense, CancellationToken ct)
    {
        await mediator.Send(new DeleteListingExpenseCommand(idExpense), ct);
        return NoContent();
    }

    [HttpGet("expense-categories")]
    public async Task<IActionResult> GetExpenseCategories(CancellationToken ct)
    {
        var result = await mediator.Send(new GetListingExpenseCategoriesQuery(currentUser.WebsiteId), ct);
        return Ok(result.Value);
    }

    // ── Showings ───────────────────────────────────────────────────────────

    [HttpGet("{idListing:int}/showings")]
    public async Task<IActionResult> GetShowings(int idListing, CancellationToken ct)
    {
        var result = await mediator.Send(new GetListingShowingsQuery(idListing), ct);
        return Ok(result.Value);
    }

    [HttpGet("showings")]
    public async Task<IActionResult> GetAllShowings(CancellationToken ct)
    {
        var result = await mediator.Send(new GetAllShowingsQuery(currentUser.WebsiteId), ct);
        return Ok(result.Value);
    }

    [HttpPost("{idListing:int}/showings")]
    public async Task<IActionResult> AddShowing(int idListing, [FromBody] ShowingRequest request, CancellationToken ct)
    {
        var result = await mediator.Send(new AddShowingCommand(idListing, request.IdContact, request.ContactName, request.ContactEmail, request.ContactPhone, request.ShowingTime, request.Notes, currentUser.UserId), ct);
        return Ok(new { idShowing = result.Value });
    }

    [HttpPut("{idListing:int}/showings/{idShowing:int}")]
    public async Task<IActionResult> UpdateShowing(int idListing, int idShowing, [FromBody] ShowingRequest request, CancellationToken ct)
    {
        await mediator.Send(new UpdateShowingCommand(idShowing, request.IdContact, request.ContactName, request.ContactEmail, request.ContactPhone, request.ShowingTime, request.Notes), ct);
        return NoContent();
    }

    [HttpDelete("{idListing:int}/showings/{idShowing:int}")]
    public async Task<IActionResult> DeleteShowing(int idListing, int idShowing, CancellationToken ct)
    {
        await mediator.Send(new DeleteShowingCommand(idShowing), ct);
        return NoContent();
    }

    [HttpGet("{idListing:int}/showing-agents")]
    public async Task<IActionResult> GetShowingAgents(int idListing, CancellationToken ct)
    {
        var result = await mediator.Send(new GetShowingAgentsQuery(idListing), ct);
        return Ok(result.Value);
    }

    [HttpPost("{idListing:int}/showings/{idShowing:int}/record-lookup")]
    public async Task<IActionResult> AppendRecordLookup(int idListing, int idShowing, [FromBody] JsonElement recordLookup, CancellationToken ct)
    {
        await mediator.Send(new AppendRecordLookupCommand(idShowing, recordLookup), ct);
        return Ok();
    }

    // ── Instructions ───────────────────────────────────────────────────────

    [HttpGet("{idListing:int}/instructions")]
    public async Task<IActionResult> GetInstructions(int idListing, CancellationToken ct)
    {
        var result = await mediator.Send(new GetListingInstructionsQuery(idListing), ct);
        return Ok(result.Value);
    }

    [HttpPut("{idListing:int}/instructions")]
    public async Task<IActionResult> UpdateInstructions(int idListing, [FromBody] JsonElement instructions, CancellationToken ct)
    {
        await mediator.Send(new UpdateListingInstructionsCommand(idListing, instructions), ct);
        return NoContent();
    }

    // ── Pocket listings ────────────────────────────────────────────────────

    [HttpGet("pocket/{idListing:int}")]
    public async Task<IActionResult> GetPocketListing(int idListing, CancellationToken ct)
    {
        var result = await mediator.Send(new GetPocketListingQuery(idListing), ct);
        return result.Value is null ? NotFound() : Ok(result.Value);
    }

    [HttpPost("pocket")]
    public async Task<IActionResult> AddPocketListing([FromBody] JsonElement pocketListing, CancellationToken ct)
    {
        var result = await mediator.Send(new AddPocketListingCommand(pocketListing, currentUser.WebsiteId), ct);
        return Ok(new { idListing = result.Value });
    }

    [HttpPut("pocket/{idListing:int}")]
    public async Task<IActionResult> UpdatePocketListing(int idListing, [FromBody] JsonElement pocketListing, CancellationToken ct)
    {
        await mediator.Send(new UpdatePocketListingCommand(idListing, pocketListing), ct);
        return NoContent();
    }

    [HttpDelete("pocket/{idListing:int}")]
    public async Task<IActionResult> DeletePocketListing(int idListing, CancellationToken ct)
    {
        await mediator.Send(new DeletePocketListingCommand(idListing), ct);
        return NoContent();
    }

    // ── Cross-marketing ────────────────────────────────────────────────────

    [HttpGet("{idListing:int}/cross-marketing")]
    public async Task<IActionResult> GetCrossMarketing(int idListing, CancellationToken ct)
    {
        var result = await mediator.Send(new GetListingForCrossMarketingQuery(idListing), ct);
        return Ok(result.Value);
    }

    [HttpPost("{idListing:int}/cross-marketing/toggle")]
    public async Task<IActionResult> ToggleCrossMarketing(int idListing, CancellationToken ct)
    {
        await mediator.Send(new ToggleCrossMarketingCommand(idListing, currentUser.WebsiteId), ct);
        return Ok();
    }

    [HttpGet("{idListing:int}/cross-marketing/available")]
    public async Task<IActionResult> CheckCrossMarketingAvailable(int idListing, CancellationToken ct)
    {
        var result = await mediator.Send(new CheckCrossMarketingAvailableQuery(idListing, currentUser.WebsiteId), ct);
        return Ok(new { available = result.Value });
    }

    [HttpGet("{idListing:int}/cross-marketing/shared")]
    public async Task<IActionResult> CheckCrossMarketingShared(int idListing, CancellationToken ct)
    {
        var result = await mediator.Send(new CheckCrossMarketingSharedQuery(idListing, currentUser.WebsiteId), ct);
        return Ok(new { shared = result.Value });
    }

    [HttpGet("cross-marketing")]
    public async Task<IActionResult> GetCrossMarketingListings(CancellationToken ct)
    {
        var result = await mediator.Send(new GetCrossMarketingListingsQuery(currentUser.WebsiteId), ct);
        return Ok(result.Value);
    }

    [HttpPut("{idListing:int}/cross-marketing/eblast-date")]
    public async Task<IActionResult> UpdateEBlastDate(int idListing, [FromBody] EBlastDateRequest request, CancellationToken ct)
    {
        await mediator.Send(new UpdateCrossMarketingEBlastDateCommand(idListing, request.EBlastDate), ct);
        return NoContent();
    }

    // ── Daily quick look ───────────────────────────────────────────────────

    [HttpPost("{idListing:int}/daily-quick-look/toggle")]
    public async Task<IActionResult> ToggleDailyQuickLook(int idListing, CancellationToken ct)
    {
        await mediator.Send(new ToggleDailyQuickLookCommand(idListing, currentUser.WebsiteId), ct);
        return Ok();
    }

    [HttpGet("daily-quick-look/config")]
    public async Task<IActionResult> GetDailyQuickLookConfig(CancellationToken ct)
    {
        var result = await mediator.Send(new GetDailyQuickLookConfigQuery(currentUser.WebsiteId), ct);
        return Ok(result.Value);
    }

    [HttpGet("daily-quick-look/by-region")]
    public async Task<IActionResult> GetDailyQuickLookByRegion(CancellationToken ct)
    {
        var result = await mediator.Send(new GetDailyQuickLookByRegionQuery(currentUser.WebsiteId), ct);
        return Ok(result.Value);
    }

    // ── Marketing packages ─────────────────────────────────────────────────

    [HttpPost("{idListing:int}/marketing-request")]
    public async Task<IActionResult> RequestMarketingPackage(int idListing, [FromBody] JsonElement marketingRequest, CancellationToken ct)
    {
        var result = await mediator.Send(new RequestMarketingPackageCommand(idListing, marketingRequest, currentUser.UserId), ct);
        return Ok(new { idRequest = result.Value });
    }

    [HttpGet("{idListing:int}/marketing-request")]
    public async Task<IActionResult> GetMarketingRequest(int idListing, CancellationToken ct)
    {
        var result = await mediator.Send(new GetListingMarketingRequestQuery(idListing), ct);
        return Ok(result.Value);
    }

    // ── Property websites ──────────────────────────────────────────────────

    [HttpPost("{idListing:int}/property-website")]
    public async Task<IActionResult> CreatePropertyWebsite(int idListing, [FromBody] JsonElement request, CancellationToken ct)
    {
        var result = await mediator.Send(new CreatePropertyWebsiteRequestCommand(idListing, request, currentUser.WebsiteId), ct);
        return Ok(new { idPropertyWebsite = result.Value });
    }

    [HttpGet("{idListing:int}/property-website")]
    public async Task<IActionResult> GetPropertyWebsite(int idListing, CancellationToken ct)
    {
        var result = await mediator.Send(new GetPropertyWebsiteQuery(idListing), ct);
        return Ok(result.Value);
    }

    [HttpGet("property-website/themes")]
    public async Task<IActionResult> GetPropertyWebsiteThemes(CancellationToken ct)
    {
        var result = await mediator.Send(new GetPropertyWebsiteThemesQuery(), ct);
        return Ok(result.Value);
    }

    [HttpPut("{idListing:int}/property-website/extend")]
    public async Task<IActionResult> ExtendPropertyWebsite(int idListing, CancellationToken ct)
    {
        await mediator.Send(new ExtendPropertyWebsiteCommand(idListing), ct);
        return NoContent();
    }

    [HttpGet("property-website/main-nav")]
    public async Task<IActionResult> GetPropertyWebsiteForMainNav(CancellationToken ct)
    {
        var result = await mediator.Send(new GetPropertyWebsiteForMainNavQuery(currentUser.WebsiteId), ct);
        return Ok(result.Value);
    }

    // ── Coming soon ────────────────────────────────────────────────────────

    [HttpGet("{idListing:int}/coming-soon")]
    public async Task<IActionResult> GetComingSoonPropertyWebsite(int idListing, CancellationToken ct)
    {
        var result = await mediator.Send(new GetComingSoonPropertyWebsiteQuery(idListing), ct);
        return Ok(result.Value);
    }

    [HttpPost("{idListing:int}/coming-soon")]
    public async Task<IActionResult> CreateComingSoonPropertyWebsite(int idListing, [FromBody] JsonElement request, CancellationToken ct)
    {
        var result = await mediator.Send(new CreateComingSoonPropertyWebsiteRequestCommand(idListing, request, currentUser.WebsiteId), ct);
        return Ok(new { idComingSoon = result.Value });
    }

    [HttpPost("{idListing:int}/coming-soon/match")]
    public async Task<IActionResult> MatchActiveListing(int idListing, [FromBody] JsonElement matchRequest, CancellationToken ct)
    {
        await mediator.Send(new MatchActiveListingCommand(idListing, matchRequest), ct);
        return Ok();
    }

    [HttpPost("{idListing:int}/coming-soon/deactivate")]
    public async Task<IActionResult> DeactivateComingSoon(int idListing, CancellationToken ct)
    {
        await mediator.Send(new DeactivateComingSoonCommand(idListing), ct);
        return NoContent();
    }

    [HttpGet("{idListing:int}/coming-soon/matched")]
    public async Task<IActionResult> GetMatchedActiveListings(int idListing, CancellationToken ct)
    {
        var result = await mediator.Send(new GetMatchedActiveListingsQuery(idListing), ct);
        return Ok(result.Value);
    }

    // ── Enter-listing wizard ───────────────────────────────────────────────

    [HttpGet("enter/options")]
    public async Task<IActionResult> GetEnterListingOptions(CancellationToken ct)
    {
        var result = await mediator.Send(new GetEnterListingOptionsQuery(currentUser.WebsiteId), ct);
        return Ok(result.Value);
    }

    [HttpGet("enter/amenities")]
    public async Task<IActionResult> GetAmenities(CancellationToken ct)
    {
        var result = await mediator.Send(new GetListingAmenitiesQuery(currentUser.WebsiteId), ct);
        return Ok(result.Value);
    }

    [HttpGet("enter")]
    public async Task<IActionResult> GetEnterListingsByStatus([FromQuery] string? status, CancellationToken ct)
    {
        var result = await mediator.Send(new GetEnterListingsByStatusQuery(currentUser.WebsiteId, status), ct);
        return Ok(result.Value);
    }

    [HttpGet("enter/{idListing:int}")]
    public async Task<IActionResult> GetEnterListingById(int idListing, CancellationToken ct)
    {
        var result = await mediator.Send(new GetEnterListingByIdQuery(idListing), ct);
        return result.Value is null ? NotFound() : Ok(result.Value);
    }

    [HttpPost("enter")]
    public async Task<IActionResult> SaveEnterListing([FromBody] JsonElement enterListing, CancellationToken ct)
    {
        logger.LogInformation("Agent {User} saving enter listing", User.Identity?.Name);
        var result = await mediator.Send(new SaveEnterListingCommand(enterListing, currentUser.WebsiteId, currentUser.UserId), ct);
        return Ok(new { idListing = result.Value });
    }

    [HttpGet("enter/check-mls/{mlsId}")]
    public async Task<IActionResult> CheckMlsIdExists(string mlsId, CancellationToken ct)
    {
        var result = await mediator.Send(new CheckMlsIdExistsQuery(mlsId, currentUser.WebsiteId), ct);
        return Ok(new { exists = result.Value });
    }

    [HttpDelete("enter/{idListing:int}")]
    public async Task<IActionResult> DeleteInactiveListing(int idListing, CancellationToken ct)
    {
        await mediator.Send(new DeleteInactiveListingCommand(idListing), ct);
        return NoContent();
    }

    // ── Draft wizard steps ─────────────────────────────────────────────────

    [HttpPost("enter/draft")]
    public async Task<IActionResult> StartDraft([FromBody] StartListingDraftRequest request, CancellationToken ct)
    {
        logger.LogInformation("Agent {User} starting listing draft for address {Address}", User.Identity?.Name, request.StreetAddress);
        var result = await mediator.Send(new StartListingDraftCommand(request.StreetAddress, request.MlsNumber, currentUser.WebsiteId, currentUser.UserId), ct);
        return Ok(new { idListing = result.Value, step = "address" });
    }

    [HttpPut("enter/{idListing:int}/address")]
    public async Task<IActionResult> SaveAddress(int idListing, [FromBody] JsonElement address, CancellationToken ct)
    {
        await mediator.Send(new SaveListingAddressCommand(idListing, address), ct);
        return Ok(new { idListing, step = "details" });
    }

    [HttpPut("enter/{idListing:int}/details")]
    public async Task<IActionResult> SaveDetails(int idListing, [FromBody] JsonElement details, CancellationToken ct)
    {
        await mediator.Send(new SaveListingDetailsCommand(idListing, details), ct);
        return Ok(new { idListing, step = "pricing" });
    }

    [HttpPut("enter/{idListing:int}/pricing")]
    public async Task<IActionResult> SavePricing(int idListing, [FromBody] JsonElement pricing, CancellationToken ct)
    {
        await mediator.Send(new SaveListingPricingCommand(idListing, pricing), ct);
        return Ok(new { idListing, step = "media" });
    }

    [HttpPut("enter/{idListing:int}/media")]
    public async Task<IActionResult> SaveMedia(int idListing, [FromBody] JsonElement media, CancellationToken ct)
    {
        await mediator.Send(new SaveListingMediaCommand(idListing, media), ct);
        return Ok(new { idListing, step = "review" });
    }

    [HttpPost("enter/{idListing:int}/submit")]
    public async Task<IActionResult> Submit(int idListing, CancellationToken ct)
    {
        logger.LogInformation("Agent {User} submitting listing {IdListing}", User.Identity?.Name, idListing);
        await mediator.Send(new SubmitListingCommand(idListing, currentUser.UserId), ct);
        return Ok(new { idListing, status = "active" });
    }

    [HttpGet("enter/{idListing:int}/status")]
    public async Task<IActionResult> GetDraftStatus(int idListing, CancellationToken ct)
    {
        var result = await mediator.Send(new GetListingDraftStatusQuery(idListing), ct);
        return Ok(result.Value);
    }
}

// ── Request models ─────────────────────────────────────────────────────────

public sealed record ListingNoteRequest(string Note);
public sealed record ListingExpenseRequest(int IdCategory, string Description, decimal Amount, DateOnly Date);
public sealed record ShowingRequest(
    int? IdContact,
    string? ContactName,
    string? ContactEmail,
    string? ContactPhone,
    DateTimeOffset ShowingTime,
    string? Notes);
public sealed record EBlastDateRequest(DateOnly EBlastDate);
public sealed record MarketPulseRequest(string? City, string? Zip, string? PropertyType);
public sealed record StartListingDraftRequest(string StreetAddress, string? MlsNumber);

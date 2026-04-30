using Gabriels.CRM.Application.Commands.Campaigns;
using Gabriels.CRM.Application.Queries.Campaigns;
using Gabriels.CRM.Shared.ContextProviders;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using System.Text.Json;

namespace Gabriels.CRM.Api.Controllers;

[ApiController]
[Route("api/v{version:apiVersion}/campaigns")]
[Authorize]
[EnableRateLimiting("per-user")]
public sealed class CampaignController(
    IMediator mediator,
    ICurrentUserProvider currentUser) : ControllerBase
{

    // ── Campaign overview ──────────────────────────────────────────────────

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] string? type, CancellationToken ct)
    {
        var result = await mediator.Send(new GetCampaignsQuery(type, currentUser.WebsiteId), ct);
        return Ok(result.Value);
    }

    [HttpGet("{idCampaign:int}")]
    public async Task<IActionResult> GetById(int idCampaign, CancellationToken ct)
    {
        var result = await mediator.Send(new GetCampaignDetailQuery(idCampaign), ct);
        return result.Value is null ? NotFound() : Ok(result.Value);
    }

    [HttpGet("{idCampaign:int}/emails")]
    public async Task<IActionResult> GetCampaignEmails(int idCampaign, CancellationToken ct)
    {
        var result = await mediator.Send(new GetCampaignEmailsQuery(idCampaign), ct);
        return Ok(result.Value);
    }

    [HttpGet("{idCampaign:int}/contacts")]
    public async Task<IActionResult> GetContacts(int idCampaign, CancellationToken ct)
    {
        var result = await mediator.Send(new GetCampaignContactsQuery(idCampaign), ct);
        return Ok(result.Value);
    }

    [HttpGet("email-limit")]
    public async Task<IActionResult> GetEmailCountSentToday(CancellationToken ct)
    {
        var result = await mediator.Send(new GetCampaignEmailLimitQuery(currentUser.WebsiteId), ct);
        return Ok(new { count = result.Value });
    }

    // ── Listing search campaigns ───────────────────────────────────────────

    [HttpPost("listing-search")]
    public async Task<IActionResult> AddLeadCampaign([FromBody] AddLeadCampaignRequest request, CancellationToken ct)
    {
        var result = await mediator.Send(new AddLeadCampaignCommand(
            request.IdContact, request.SearchFilters, request.CampaignName, currentUser.WebsiteId), ct);
        return Ok(new { idCampaign = result.Value });
    }

    [HttpPut("listing-search/{idCampaign:int}")]
    public async Task<IActionResult> UpdateListingSearch(int idCampaign, [FromBody] JsonElement request, CancellationToken ct)
    {
        await mediator.Send(new UpdateListingSearchCampaignCommand(idCampaign, request), ct);
        return NoContent();
    }

    [HttpPut("listing-search/{idCampaign:int}/status")]
    public async Task<IActionResult> UpdateListingSearchStatus(int idCampaign, [FromBody] UpdateStatusRequest request, CancellationToken ct)
    {
        await mediator.Send(new UpdateListingSearchStatusCommand(idCampaign, request.Status), ct);
        return NoContent();
    }

    [HttpPut("listing-search/{idCampaign:int}/filters")]
    public async Task<IActionResult> UpdateListingSearchFilters(int idCampaign, [FromBody] JsonElement filters, CancellationToken ct)
    {
        await mediator.Send(new UpdateListingSearchFiltersCommand(idCampaign, filters), ct);
        return NoContent();
    }

    [HttpPost("listing-search/{idCampaign:int}/reset")]
    public async Task<IActionResult> ResetListingSearch(int idCampaign, CancellationToken ct)
    {
        await mediator.Send(new ResetListingSearchCommand(idCampaign), ct);
        return NoContent();
    }

    [HttpDelete("listing-search/{idCampaign:int}")]
    public async Task<IActionResult> DeleteListingSearch(int idCampaign, CancellationToken ct)
    {
        await mediator.Send(new DeleteListingSearchCampaignCommand(idCampaign), ct);
        return NoContent();
    }

    [HttpGet("listing-search/templates")]
    public async Task<IActionResult> GetListingSearchTemplates(CancellationToken ct)
    {
        var result = await mediator.Send(new GetListingSearchTemplatesQuery(currentUser.WebsiteId), ct);
        return Ok(result.Value);
    }

    [HttpGet("listing-search/by-contact/{idContact:int}")]
    public async Task<IActionResult> GetByContact(int idContact, CancellationToken ct)
    {
        var result = await mediator.Send(new GetListingSearchCampaignsByContactQuery(idContact), ct);
        return Ok(result.Value);
    }

    // ── Mass email campaigns ───────────────────────────────────────────────

    [HttpGet("mass-email/recipient-groups")]
    public async Task<IActionResult> GetMassEmailRecipientGroups(CancellationToken ct)
    {
        var result = await mediator.Send(new GetMassEmailRecipientGroupsQuery(currentUser.WebsiteId), ct);
        return Ok(result.Value);
    }

    // ── Drip marketing campaigns ───────────────────────────────────────────

    [HttpPost("drip")]
    public async Task<IActionResult> AddDripCampaign([FromBody] JsonElement campaign, CancellationToken ct)
    {
        var result = await mediator.Send(new AddDripCampaignCommand(campaign, currentUser.WebsiteId), ct);
        return Ok(new { idCampaign = result.Value });
    }

    [HttpPut("drip/{idCampaign:int}")]
    public async Task<IActionResult> UpdateDripCampaign(int idCampaign, [FromBody] JsonElement campaign, CancellationToken ct)
    {
        await mediator.Send(new UpdateDripCampaignCommand(idCampaign, campaign), ct);
        return NoContent();
    }

    [HttpPost("drip/{idCampaign:int}/recipients")]
    public async Task<IActionResult> AddDripRecipients(int idCampaign, [FromBody] JsonElement recipients, CancellationToken ct)
    {
        await mediator.Send(new AddDripCampaignRecipientsCommand(idCampaign, recipients), ct);
        return Ok();
    }

    [HttpGet("drip/pending-emails")]
    public async Task<IActionResult> GetPendingDripEmails(CancellationToken ct)
    {
        var result = await mediator.Send(new GetQueueDripEmailPendingQuery(currentUser.WebsiteId), ct);
        return Ok(result.Value);
    }

    // ── Status updates ─────────────────────────────────────────────────────

    [HttpPut("{idCampaign:int}/status")]
    public async Task<IActionResult> UpdateCampaignStatus(int idCampaign, [FromBody] UpdateStatusRequest request, CancellationToken ct)
    {
        await mediator.Send(new UpdateCampaignStatusCommand(idCampaign, request.Status), ct);
        return NoContent();
    }

    [HttpPut("{idCampaign:int}/scheduled-time")]
    public async Task<IActionResult> UpdateScheduledTime(int idCampaign, [FromBody] UpdateScheduledTimeRequest request, CancellationToken ct)
    {
        await mediator.Send(new UpdateCampaignScheduledTimeCommand(idCampaign, request.ScheduledDateTime), ct);
        return NoContent();
    }

    [HttpPut("drip/{idCampaign:int}/email-status")]
    public async Task<IActionResult> UpdateDripEmailStatus(int idCampaign, [FromBody] UpdateStatusRequest request, CancellationToken ct)
    {
        await mediator.Send(new UpdateDripEmailStatusCommand(idCampaign, request.Status), ct);
        return NoContent();
    }
}

// ── Request models ─────────────────────────────────────────────────────────

public sealed record AddLeadCampaignRequest(int IdContact, JsonElement SearchFilters, string? CampaignName);
public sealed record UpdateStatusRequest(int Status);
public sealed record UpdateScheduledTimeRequest(DateTimeOffset ScheduledDateTime);

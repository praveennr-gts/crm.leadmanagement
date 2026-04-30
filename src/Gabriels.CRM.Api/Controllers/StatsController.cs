using Gabriels.CRM.Application.Commands.Stats;
using Gabriels.CRM.Application.Queries.Stats;
using Gabriels.CRM.Shared.ContextProviders;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;
using Microsoft.AspNetCore.RateLimiting;

namespace Gabriels.CRM.Api.Controllers;

[ApiController]
[Route("api/v{version:apiVersion}/stats")]
[Authorize]
[EnableRateLimiting("per-user")]
public sealed class StatsController(
    IMediator mediator,
    ICurrentUserProvider currentUser) : ControllerBase
{

    // ── Lead / contact stats ───────────────────────────────────────────────

    [HttpGet("lead-message")]
    public async Task<IActionResult> GetLeadMessage(CancellationToken ct)
    {
        var result = await mediator.Send(new GetLatestLeadMessageQuery(currentUser.WebsiteId), ct);
        return Ok(result.Value);
    }

    [HttpGet("lead-count")]
    public async Task<IActionResult> GetLeadCount(CancellationToken ct)
    {
        var result = await mediator.Send(new GetLatestLeadCountQuery(currentUser.WebsiteId), ct);
        return Ok(result.Value);
    }

    [HttpGet("contact-status-count")]
    public async Task<IActionResult> GetContactStatusCount(CancellationToken ct)
    {
        var result = await mediator.Send(new GetContactStatusCountQuery(currentUser.WebsiteId), ct);
        return Ok(result.Value);
    }

    [HttpGet("tag-count")]
    public async Task<IActionResult> GetTagCount(CancellationToken ct)
    {
        var result = await mediator.Send(new GetTagCountQuery(currentUser.WebsiteId), ct);
        return Ok(result.Value);
    }

    [HttpGet("predefined-tag-values")]
    public async Task<IActionResult> GetPredefinedTagValues(CancellationToken ct)
    {
        var result = await mediator.Send(new GetPredefinedTagValuesQuery(currentUser.WebsiteId), ct);
        return Ok(result.Value);
    }

    // ── Activity stats ─────────────────────────────────────────────────────

    [HttpGet("activity-types")]
    [OutputCache(PolicyName = "listings")]
    public async Task<IActionResult> GetAllActivityTypes(CancellationToken ct)
    {
        var result = await mediator.Send(new GetActivityTypesQuery(currentUser.WebsiteId), ct);
        return Ok(result.Value);
    }

    [HttpGet("agent-activity-summary")]
    public async Task<IActionResult> GetAgentActivitySummary([FromQuery] StatsDateRangeRequest range, CancellationToken ct)
    {
        var result = await mediator.Send(new GetAgentActivitySummaryQuery(currentUser.WebsiteId, range.From, range.To, range.GroupBy), ct);
        return Ok(result.Value);
    }

    [HttpGet("activity-ticker")]
    public async Task<IActionResult> GetActivityTickerCounts(CancellationToken ct)
    {
        var result = await mediator.Send(new GetActivityTickerCountsQuery(currentUser.WebsiteId), ct);
        return Ok(result.Value);
    }

    // ── Mass email stats ───────────────────────────────────────────────────

    [HttpGet("mass-email/{idCampaign:int}")]
    public async Task<IActionResult> GetMassEmailStats(int idCampaign, CancellationToken ct)
    {
        var result = await mediator.Send(new GetMassEmailStatsQuery(idCampaign), ct);
        return result.Value is null ? NotFound() : Ok(result.Value);
    }

    [HttpGet("mass-email/{idCampaign:int}/click-through")]
    public async Task<IActionResult> GetMassEmailClickThroughStats(int idCampaign, CancellationToken ct)
    {
        var result = await mediator.Send(new GetMassEmailClickThroughStatsQuery(idCampaign), ct);
        return Ok(result.Value);
    }

    [HttpGet("mass-email/{idCampaign:int}/contacts")]
    public async Task<IActionResult> GetMassEmailContactStats(int idCampaign, CancellationToken ct)
    {
        var result = await mediator.Send(new GetMassEmailContactStatsQuery(idCampaign), ct);
        return Ok(result.Value);
    }

    // ── Launch / customer status ───────────────────────────────────────────

    [HttpGet("launch/all")]
    public async Task<IActionResult> GetLaunchAllStatus(CancellationToken ct)
    {
        var result = await mediator.Send(new GetLaunchAllStatusQuery(currentUser.WebsiteId), ct);
        return Ok(result.Value);
    }

    [HttpGet("launch/{idStatus:int}")]
    public async Task<IActionResult> GetLaunchStatusById(int idStatus, CancellationToken ct)
    {
        var result = await mediator.Send(new GetLaunchStatusByIdQuery(idStatus), ct);
        return result.Value is null ? NotFound() : Ok(result.Value);
    }

    [HttpPut("launch/{idStatus:int}")]
    public async Task<IActionResult> UpdateLaunchStatus(int idStatus, [FromBody] UpdateLaunchStatusRequest request, CancellationToken ct)
    {
        await mediator.Send(new UpdateLaunchStatusCommand(idStatus, request.Status, request.Notes), ct);
        return NoContent();
    }

    // ── AE project ────────────────────────────────────────────────────────

    [HttpGet("ae-config")]
    public async Task<IActionResult> GetAeConfig(CancellationToken ct)
    {
        var result = await mediator.Send(new GetAeProjectConfigQuery(currentUser.WebsiteId), ct);
        return Ok(result.Value);
    }

    [HttpPost("ae-log")]
    public async Task<IActionResult> AppendAeProjectLog([FromBody] AppendAeLogRequest request, CancellationToken ct)
    {
        await mediator.Send(new AppendAeProjectLogCommand(request.IdProject, request.LogEntry), ct);
        return Ok();
    }

    // ── Location suggest ───────────────────────────────────────────────────

    [HttpGet("location-suggest")]
    public async Task<IActionResult> GetFullLocationSuggest([FromQuery] string term, CancellationToken ct)
    {
        var result = await mediator.Send(new GetLocationSuggestQuery(term, currentUser.WebsiteId), ct);
        return Ok(result.Value);
    }

    [HttpGet("location-suggest/grouped")]
    public async Task<IActionResult> GetFullLocationSuggestGrouped([FromQuery] string term, CancellationToken ct)
    {
        var result = await mediator.Send(new GetLocationSuggestQuery(term, currentUser.WebsiteId), ct);
        var grouped = result.Value?.GroupBy(x => x.Type).ToDictionary(g => g.Key, g => g.ToList());
        return Ok(grouped);
    }

    [HttpGet("regions-with-count")]
    public async Task<IActionResult> GetRegionsByNameWithCount([FromQuery] string? term, CancellationToken ct)
    {
        var result = await mediator.Send(new GetRegionsByNameWithCountQuery(term, currentUser.WebsiteId), ct);
        return Ok(result.Value);
    }
}

// ── Request models ─────────────────────────────────────────────────────────

public sealed record StatsDateRangeRequest(
    [property: FromQuery(Name = "from")] DateOnly? From,
    [property: FromQuery(Name = "to")] DateOnly? To,
    [property: FromQuery(Name = "groupBy")] string GroupBy = "month");

public sealed record UpdateLaunchStatusRequest(int Status, string? Notes);
public sealed record AppendAeLogRequest(int IdProject, string LogEntry);

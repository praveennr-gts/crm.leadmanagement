using Gabriels.CRM.Application.Commands.AgentWebsite;
using Gabriels.CRM.Application.Queries.AgentWebsite;
using Gabriels.CRM.Domain.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using System.Text.Json;

namespace Gabriels.CRM.Api.Controllers.AgentWebsite;

[ApiController]
[Route("api/v{version:apiVersion}/agent-website/media-carousel")]
[Authorize]
[EnableRateLimiting("per-user")]
public sealed class MediaCarouselController(IMediator mediator, ICurrentUserProvider currentUser) : ControllerBase
{
    // â”€â”€ Agent slides â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

    [HttpGet("slides")]
    public async Task<IActionResult> GetSlides([FromQuery] string? type, CancellationToken ct)
    {
        var result = await mediator.Send(new GetAgentSlidesQuery(type, currentUser.UserId, currentUser.WebsiteId), ct);
        return Ok(result.Value);
    }

    [HttpPost("slides/activate")]
    public async Task<IActionResult> ActivateSlides([FromBody] JsonElement activation, CancellationToken ct)
    {
        await mediator.Send(new ActivateSlidesCommand(activation, currentUser.UserId, currentUser.WebsiteId), ct);
        return NoContent();
    }

    [HttpPost("slides/deactivate")]
    public async Task<IActionResult> DeactivateSlides([FromBody] JsonElement activation, CancellationToken ct)
    {
        await mediator.Send(new DeactivateSlidesCommand(activation, currentUser.UserId, currentUser.WebsiteId), ct);
        return NoContent();
    }

    [HttpPut("slides/reorder")]
    public async Task<IActionResult> ReorderSlides([FromBody] ReorderSlideRequest request, CancellationToken ct)
    {
        await mediator.Send(new ReorderSlidesCommand(request.Id, request.Index, currentUser.UserId, currentUser.WebsiteId), ct);
        return NoContent();
    }

    [HttpDelete("slides/{id:int}")]
    public async Task<IActionResult> DeleteSlide(int id, CancellationToken ct)
    {
        await mediator.Send(new DeleteSlideCommand(id, currentUser.UserId, currentUser.WebsiteId), ct);
        return NoContent();
    }

    [HttpGet("slides/{id:int}/settings")]
    public async Task<IActionResult> GetSlideSettings(int id, [FromQuery] string? idListing, CancellationToken ct)
    {
        var result = await mediator.Send(new GetSlideSettingsQuery(id, idListing, currentUser.UserId, currentUser.WebsiteId), ct);
        return result.Value is null ? Ok(new { }) : Content(result.Value, "application/json");
    }

    [HttpPut("slides/{id:int}/settings")]
    public async Task<IActionResult> SetSlideSettings(int id, [FromBody] JsonElement settings, CancellationToken ct)
    {
        await mediator.Send(new SetSlideSettingsCommand(id, settings, currentUser.UserId, currentUser.WebsiteId), ct);
        return NoContent();
    }

    [HttpPut("slides/{id:int}/image")]
    public async Task<IActionResult> SetImageSettings(int id, [FromBody] JsonElement settings, CancellationToken ct)
    {
        await mediator.Send(new SetImageSlideSettingsCommand(id, settings, currentUser.UserId, currentUser.WebsiteId), ct);
        return NoContent();
    }

    [HttpPut("slides/{id:int}/video")]
    public async Task<IActionResult> SetVideoSettings(int id, [FromBody] JsonElement settings, CancellationToken ct)
    {
        await mediator.Send(new SetVideoSlideSettingsCommand(id, settings, currentUser.UserId, currentUser.WebsiteId), ct);
        return NoContent();
    }

    // â”€â”€ Broker slides â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

    [HttpGet("slides/broker")]
    public async Task<IActionResult> GetBrokerSlides([FromQuery] string? type, CancellationToken ct)
    {
        var result = await mediator.Send(new GetBrokerSlidesQuery(type, currentUser.WebsiteId), ct);
        return Ok(result.Value);
    }

    [HttpPost("slides/broker/activate")]
    public async Task<IActionResult> ActivateBrokerSlides([FromBody] JsonElement activation, CancellationToken ct)
    {
        await mediator.Send(new ActivateBrokerSlidesCommand(activation, currentUser.WebsiteId), ct);
        return NoContent();
    }

    [HttpPost("slides/broker/deactivate")]
    public async Task<IActionResult> DeactivateBrokerSlides([FromBody] JsonElement activation, CancellationToken ct)
    {
        await mediator.Send(new DeactivateBrokerSlidesCommand(activation, currentUser.WebsiteId), ct);
        return NoContent();
    }

    // â”€â”€ Display options â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

    [HttpGet("display")]
    public async Task<IActionResult> GetDisplay(CancellationToken ct)
    {
        var result = await mediator.Send(new GetDisplayOptionQuery(currentUser.UserId, currentUser.WebsiteId), ct);
        return Ok(result.Value);
    }

    [HttpPut("display")]
    public async Task<IActionResult> SetDisplay([FromBody] JsonElement display, CancellationToken ct)
    {
        await mediator.Send(new SetDisplayOptionCommand(display, currentUser.UserId, currentUser.WebsiteId), ct);
        return NoContent();
    }

    // â”€â”€ Auto-activate new listing slides â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

    [HttpGet("auto-activate")]
    public async Task<IActionResult> GetAutoActivate(CancellationToken ct)
    {
        var result = await mediator.Send(new GetAutoActivateQuery(currentUser.UserId, currentUser.WebsiteId), ct);
        return Ok(result.Value);
    }

    [HttpPut("auto-activate")]
    public async Task<IActionResult> SetAutoActivate([FromBody] AutoActivateRequest request, CancellationToken ct)
    {
        await mediator.Send(new SetAutoActivateCommand(request.AutoActivate ?? false, currentUser.UserId, currentUser.WebsiteId), ct);
        return NoContent();
    }

    [HttpPost("auto-activate/enable")]
    public async Task<IActionResult> EnableAutoActivate(CancellationToken ct)
    {
        await mediator.Send(new EnableAutoActivateCommand(currentUser.UserId, currentUser.WebsiteId), ct);
        return NoContent();
    }

    [HttpPost("auto-activate/disable")]
    public async Task<IActionResult> DisableAutoActivate(CancellationToken ct)
    {
        await mediator.Send(new DisableAutoActivateCommand(currentUser.UserId, currentUser.WebsiteId), ct);
        return NoContent();
    }

    // â”€â”€ New listings tracking â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

    [HttpGet("new-listings-added")]
    public async Task<IActionResult> GetHasNewListingsAdded(CancellationToken ct)
    {
        var result = await mediator.Send(new GetHasNewListingsBeenAddedQuery(currentUser.UserId, currentUser.WebsiteId), ct);
        return Ok(new { hasNewListingsBeenAdded = result.Value });
    }

    [HttpPut("new-listings-added")]
    public async Task<IActionResult> SetHasNewListingsAdded([FromBody] SetNewListingsAddedRequest request, CancellationToken ct)
    {
        await mediator.Send(new SetHasNewListingsBeenAddedCommand(request.HasNewListingsBeenAdded, currentUser.UserId, currentUser.WebsiteId), ct);
        return NoContent();
    }

    [HttpPost("check-feed-listings")]
    public async Task<IActionResult> CheckFeedListings(CancellationToken ct)
    {
        await mediator.Send(new CheckNewFeedListingsCommand(currentUser.UserId, currentUser.WebsiteId), ct);
        return Ok();
    }

    // â”€â”€ Video management â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

    [HttpGet("video-locations")]
    public async Task<IActionResult> GetVideoLocations(CancellationToken ct)
    {
        var result = await mediator.Send(new GetVideoLocationsQuery(currentUser.WebsiteId), ct);
        return Ok(result.Value);
    }

    [HttpGet("videos")]
    public async Task<IActionResult> GetVideosByLocation([FromQuery] int? idRegion, CancellationToken ct)
    {
        var result = await mediator.Send(new GetVideosByLocationQuery(idRegion, currentUser.WebsiteId), ct);
        return Ok(result.Value);
    }
}

// â”€â”€ Request models â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

public sealed record ReorderSlideRequest(int Id, int Index);
public sealed record AutoActivateRequest(bool? AutoActivate);
public sealed record SetNewListingsAddedRequest(bool HasNewListingsBeenAdded);


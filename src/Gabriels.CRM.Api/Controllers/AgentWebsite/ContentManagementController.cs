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
[Route("api/v{version:apiVersion}/agent-website/content")]
[Authorize]
[EnableRateLimiting("per-user")]
public sealed class ContentManagementController(IMediator mediator, ICurrentUserProvider currentUser) : ControllerBase
{
    // â”€â”€ Content sections â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

    [HttpGet("sections")]
    public async Task<IActionResult> GetSections(CancellationToken ct)
    {
        var result = await mediator.Send(new GetContentSectionsQuery(currentUser.UserId, currentUser.WebsiteId), ct);
        return Ok(result.Value);
    }

    [HttpPut("sections")]
    public async Task<IActionResult> SetSections([FromBody] JsonElement sections, CancellationToken ct)
    {
        await mediator.Send(new SetContentSectionsCommand(sections, currentUser.UserId, currentUser.WebsiteId), ct);
        return NoContent();
    }

    [HttpPut("sections/{id:int}/status")]
    public async Task<IActionResult> SetSectionStatus(int id, [FromBody] SetStatusRequest request, CancellationToken ct)
    {
        await mediator.Send(new SetContentSectionStatusCommand(id, request.Active, currentUser.UserId, currentUser.WebsiteId), ct);
        return NoContent();
    }

    // â”€â”€ Custom tiles â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

    [HttpGet("custom-tiles")]
    public async Task<IActionResult> GetCustomTiles(CancellationToken ct)
    {
        var result = await mediator.Send(new GetContentCustomTilesQuery(currentUser.UserId, currentUser.WebsiteId), ct);
        return Ok(result.Value);
    }

    [HttpPut("custom-tiles")]
    public async Task<IActionResult> SetCustomTiles([FromBody] JsonElement tiles, CancellationToken ct)
    {
        await mediator.Send(new SetContentCustomTilesCommand(tiles, currentUser.UserId, currentUser.WebsiteId), ct);
        return NoContent();
    }

    [HttpPut("custom-tiles/{id:int}/order")]
    public async Task<IActionResult> ReorderTile(int id, [FromBody] ReorderRequest request, CancellationToken ct)
    {
        await mediator.Send(new ReorderTilesCommand(id, request.Index, currentUser.UserId, currentUser.WebsiteId), ct);
        return NoContent();
    }

    // â”€â”€ Property widgets â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

    [HttpGet("property-widgets")]
    public async Task<IActionResult> GetPropertyWidgets(CancellationToken ct)
    {
        var result = await mediator.Send(new GetContentPropertyWidgetsQuery(currentUser.UserId, currentUser.WebsiteId), ct);
        return Ok(result.Value);
    }

    [HttpPut("property-widgets")]
    public async Task<IActionResult> SetPropertyWidgets([FromBody] JsonElement widgets, CancellationToken ct)
    {
        await mediator.Send(new SetContentPropertyWidgetsCommand(widgets, currentUser.UserId, currentUser.WebsiteId), ct);
        return NoContent();
    }

    // â”€â”€ Custom content â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

    [HttpGet("custom")]
    public async Task<IActionResult> GetCustomContent([FromQuery] int? contentId, CancellationToken ct)
    {
        var result = await mediator.Send(new GetCustomContentQuery(contentId, currentUser.UserId, currentUser.WebsiteId), ct);
        return Ok(result.Value);
    }

    [HttpPut("custom")]
    public async Task<IActionResult> SetCustomContent([FromBody] JsonElement customContent, CancellationToken ct)
    {
        await mediator.Send(new SetCustomContentCommand(customContent, currentUser.UserId, currentUser.WebsiteId), ct);
        return NoContent();
    }

    [HttpPut("custom/status")]
    public async Task<IActionResult> SetCustomContentStatus([FromBody] JsonElement customContent, CancellationToken ct)
    {
        await mediator.Send(new SetCustomContentStatusCommand(customContent, currentUser.UserId, currentUser.WebsiteId), ct);
        return NoContent();
    }

    // â”€â”€ About us â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

    [HttpGet("about-us")]
    public async Task<IActionResult> GetAboutUs(CancellationToken ct)
    {
        var result = await mediator.Send(new GetAboutUsQuery(currentUser.UserId, currentUser.WebsiteId), ct);
        return Ok(result.Value);
    }

    [HttpPut("about-us")]
    public async Task<IActionResult> SetAboutUs([FromBody] AboutUsRequest request, CancellationToken ct)
    {
        await mediator.Send(new SetAboutUsCommand(request.Title, request.Text, request.BackgroundImageUrl, currentUser.UserId, currentUser.WebsiteId), ct);
        return NoContent();
    }
}

// â”€â”€ Request models â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

public sealed record SetStatusRequest(bool Active);
public sealed record ReorderRequest(int Index);
public sealed record AboutUsRequest(string? Title, string? Text, string? BackgroundImageUrl);


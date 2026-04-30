using Gabriels.CRM.Application.Commands.AgentWebsite;
using Gabriels.CRM.Application.Queries.AgentWebsite;
using Gabriels.CRM.Domain.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Gabriels.CRM.Api.Controllers.AgentWebsite;

[ApiController]
[Route("api/v{version:apiVersion}/agent-website/style")]
[Authorize]
[EnableRateLimiting("per-user")]
public sealed class StyleManagementController(IMediator mediator, ICurrentUserProvider currentUser) : ControllerBase
{
    [HttpGet("colors")]
    public async Task<IActionResult> GetCustomColors(
        [FromQuery] int? idCollection,
        [FromQuery] int? idHeaderStyle,
        [FromQuery] bool? isTopPick,
        CancellationToken ct)
    {
        var result = await mediator.Send(new GetCustomColorOptionsQuery(
            idCollection, idHeaderStyle, isTopPick, currentUser.UserId, currentUser.WebsiteId), ct);
        return Ok(result.Value);
    }

    [HttpPut("colors")]
    public async Task<IActionResult> SetCustomColor([FromBody] SetColorRequest request, CancellationToken ct)
    {
        await mediator.Send(new SetColorSetCommand(request.ColorSet, currentUser.UserId, currentUser.WebsiteId), ct);
        return NoContent();
    }

    [HttpGet("fonts")]
    public async Task<IActionResult> GetFonts(CancellationToken ct)
    {
        var result = await mediator.Send(new GetFontsQuery(currentUser.UserId, currentUser.WebsiteId), ct);
        return Ok(result.Value);
    }

    [HttpPut("fonts")]
    public async Task<IActionResult> SetFonts([FromBody] SetFontsRequest request, CancellationToken ct)
    {
        await mediator.Send(new SetFontsCommand(request.PrimaryFont, request.SecondaryFont, currentUser.UserId, currentUser.WebsiteId), ct);
        return NoContent();
    }

    [HttpGet("collections")]
    public async Task<IActionResult> GetCollections([FromQuery] int? idCollection, CancellationToken ct)
    {
        var result = await mediator.Send(new GetColorCollectionsQuery(idCollection, currentUser.WebsiteId), ct);
        return Ok(result.Value);
    }

    [HttpGet("header-styles")]
    public async Task<IActionResult> GetHeaderStyles(
        [FromQuery] int? idCollection,
        [FromQuery] int? idHeaderStyle,
        CancellationToken ct)
    {
        var result = await mediator.Send(new GetColorHeaderStylesQuery(idCollection, idHeaderStyle, currentUser.WebsiteId), ct);
        return Ok(result.Value);
    }
}

// â”€â”€ Request models â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

public sealed record SetColorRequest(string ColorSet);
public sealed record SetFontsRequest(string? PrimaryFont, string? SecondaryFont);


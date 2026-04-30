using Gabriels.CRM.Application.Queries.Search;
using Gabriels.CRM.Shared.ContextProviders;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Gabriels.CRM.Api.Controllers;

/// <summary>
/// Replaces QuickSearchHandler.ashx (2 actions) — quick search configuration and results.
/// </summary>
[ApiController]
[Route("api/v{version:apiVersion}/search")]
[Authorize]
[EnableRateLimiting("per-user")]
public sealed class SearchController(
    IMediator mediator,
    ICurrentUserProvider currentUser) : ControllerBase
{
    [HttpGet("configuration")]
    public async Task<IActionResult> GetConfiguration(CancellationToken ct)
    {
        var result = await mediator.Send(new GetQuickSearchConfigurationQuery(currentUser.UserId), ct);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Error);
    }

    [HttpGet]
    public async Task<IActionResult> Search([FromQuery] string term, CancellationToken ct)
    {
        var result = await mediator.Send(new GetQuickSearchResultsQuery(term, currentUser.UserId), ct);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Error);
    }
}

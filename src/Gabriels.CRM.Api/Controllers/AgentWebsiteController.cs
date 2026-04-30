using Gabriels.CRM.Application.Commands.AgentWebsite;
using Gabriels.CRM.Application.Queries.AgentWebsite;
using Gabriels.CRM.Domain.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Gabriels.CRM.Api.Controllers;

[ApiController]
[Route("api/v{version:apiVersion}/agent-website")]
[Authorize]
[EnableRateLimiting("per-user")]
public sealed class AgentWebsiteController(IMediator mediator, ICurrentUserProvider currentUser) : ControllerBase
{
    [HttpGet("publish-button")]
    public async Task<IActionResult> IsPublishButtonEnabled(CancellationToken ct)
    {
        var result = await mediator.Send(new IsAgentPublishButtonEnabledQuery(currentUser.UserId, currentUser.WebsiteId), ct);
        return Ok(new { enabled = result.Value });
    }

    [HttpGet("purchase-button")]
    public async Task<IActionResult> IsPurchaseButtonEnabled(CancellationToken ct)
    {
        var result = await mediator.Send(new IsAgentPurchaseButtonEnabledQuery(currentUser.UserId, currentUser.WebsiteId), ct);
        return Ok(new { enabled = result.Value });
    }

    [HttpPost("publish")]
    public async Task<IActionResult> Publish(CancellationToken ct)
    {
        await mediator.Send(new PublishAgentWebsiteCommand(currentUser.UserId, currentUser.WebsiteId), ct);
        return Ok();
    }

    [HttpGet("last-publish-date")]
    public async Task<IActionResult> GetLastPublishDate(CancellationToken ct)
    {
        var result = await mediator.Send(new GetAgentLastPublishDateQuery(currentUser.UserId, currentUser.WebsiteId), ct);
        return Ok(new { lastPublishDate = result.Value });
    }
}


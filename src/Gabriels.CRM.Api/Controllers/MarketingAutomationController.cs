using System.Text.Json;
using Gabriels.CRM.Application.Commands.MarketingAutomation;
using Gabriels.CRM.Application.Queries.MarketingAutomation;
using Gabriels.CRM.Shared.ContextProviders;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Gabriels.CRM.Api.Controllers;

/// <summary>
/// Replaces MarketingAutomationHandler.ashx (2 actions) — marketing automation settings.
/// </summary>
[ApiController]
[Route("api/v{version:apiVersion}/marketing-automation")]
[Authorize]
[EnableRateLimiting("per-user")]
public sealed class MarketingAutomationController(
    IMediator mediator,
    ICurrentUserProvider currentUser) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetSettings(CancellationToken ct)
    {
        var result = await mediator.Send(new GetMkAutomationSettingsQuery(currentUser.UserId), ct);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Error);
    }

    [HttpPut]
    public async Task<IActionResult> SaveSettings([FromBody] JsonElement settings, CancellationToken ct)
    {
        var result = await mediator.Send(new SaveMkAutomationSettingsCommand(currentUser.UserId, settings), ct);
        return result.IsSuccess ? NoContent() : BadRequest(result.Error);
    }
}

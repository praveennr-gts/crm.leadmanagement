using Gabriels.CRM.Application.Commands.Notifications;
using Gabriels.CRM.Application.Queries.Notifications;
using Gabriels.CRM.Shared.ContextProviders;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Gabriels.CRM.Api.Controllers;

/// <summary>
/// Replaces NotificationsHandler.ashx (2 actions) — lead routing notifications and acknowledgement.
/// </summary>
[ApiController]
[Route("api/v{version:apiVersion}/notifications")]
[Authorize]
[EnableRateLimiting("per-user")]
public sealed class NotificationsController(
    IMediator mediator,
    ICurrentUserProvider currentUser) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken ct)
    {
        var result = await mediator.Send(new GetLeadRoutingNotificationsQuery(currentUser.UserId), ct);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Error);
    }

    [HttpPost("{idRouting:int}/acknowledge")]
    public async Task<IActionResult> AcknowledgeLeadRouting(int idRouting, CancellationToken ct)
    {
        var result = await mediator.Send(new AcknowledgeLeadRoutingCommand(idRouting, currentUser.UserId), ct);
        return result.IsSuccess ? NoContent() : BadRequest(result.Error);
    }
}

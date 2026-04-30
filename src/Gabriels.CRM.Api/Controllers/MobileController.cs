using Gabriels.CRM.Application.Commands.Mobile;
using Gabriels.CRM.Domain.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Gabriels.CRM.Api.Controllers;

[ApiController]
[Route("api/v{version:apiVersion}/mobile")]
[Authorize]
[EnableRateLimiting("per-user")]
public sealed class MobileController(IMediator mediator, ICurrentUserProvider currentUser) : ControllerBase
{
    [HttpPost("push-notifications")]
    public async Task<IActionResult> Register([FromBody] PushNotificationRequest request, CancellationToken ct)
    {
        await mediator.Send(new RegisterPushNotificationCommand(request.DeviceToken, request.Platform, currentUser.UserId, currentUser.WebsiteId), ct);
        return Ok();
    }

    [HttpDelete("push-notifications/{deviceToken}")]
    public async Task<IActionResult> Unregister(string deviceToken, CancellationToken ct)
    {
        await mediator.Send(new UnregisterPushNotificationCommand(deviceToken, currentUser.UserId), ct);
        return NoContent();
    }
}

public sealed record PushNotificationRequest(string DeviceToken, string Platform);


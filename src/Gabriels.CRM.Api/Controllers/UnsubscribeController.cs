using Gabriels.CRM.Application.Commands.Unsubscribe;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Gabriels.CRM.Api.Controllers;

[ApiController]
[Route("api/v{version:apiVersion}/unsubscribe")]
public sealed class UnsubscribeController(IMediator mediator) : ControllerBase
{
    [HttpGet("{validationGuid}")]
    [AllowAnonymous]
    public async Task<IActionResult> Unsubscribe(string validationGuid, CancellationToken ct)
    {
        await mediator.Send(new UnsubscribeCommand(validationGuid), ct);
        return Redirect("/unsubscribed");
    }
}

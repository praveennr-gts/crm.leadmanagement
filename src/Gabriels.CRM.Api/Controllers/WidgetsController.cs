using Gabriels.CRM.Application.Commands.Widgets;
using Gabriels.CRM.Application.Queries.Widgets;
using Gabriels.CRM.Domain.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using System.Text.Json;

namespace Gabriels.CRM.Api.Controllers;

[ApiController]
[Route("api/v{version:apiVersion}/widgets")]
[Authorize]
[EnableRateLimiting("per-user")]
public sealed class WidgetsController(IMediator mediator, ICurrentUserProvider currentUser) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken ct)
    {
        var result = await mediator.Send(new GetCustomWidgetsQuery(currentUser.WebsiteId), ct);
        return Ok(result.Value);
    }

    [HttpGet("{idWidgetTemplate:int}")]
    public async Task<IActionResult> GetById(int idWidgetTemplate, CancellationToken ct)
    {
        var result = await mediator.Send(new GetCustomWidgetByIdQuery(idWidgetTemplate, currentUser.WebsiteId), ct);
        return result.Value is null ? NotFound() : Ok(result.Value);
    }

    [HttpPut("{idWidget:int}")]
    public async Task<IActionResult> Update(int idWidget, [FromBody] JsonElement widget, CancellationToken ct)
    {
        await mediator.Send(new UpdateCustomWidgetCommand(idWidget, currentUser.WebsiteId, widget), ct);
        return NoContent();
    }
}


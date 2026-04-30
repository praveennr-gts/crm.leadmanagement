using Gabriels.CRM.Application.Commands.SiteSettings;
using Gabriels.CRM.Application.Queries.SiteSettings;
using Gabriels.CRM.Domain.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using System.Text.Json;

namespace Gabriels.CRM.Api.Controllers;

[ApiController]
[Route("api/v{version:apiVersion}/site-settings")]
[Authorize]
[EnableRateLimiting("per-user")]
public sealed class SiteSettingsController(IMediator mediator, ICurrentUserProvider currentUser) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get(CancellationToken ct)
    {
        var result = await mediator.Send(new GetSiteSettingsQuery(currentUser.UserId, currentUser.WebsiteId), ct);
        return result.Value is null ? Ok(new { }) : Content(result.Value, "application/json");
    }

    [HttpPut]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Update([FromBody] JsonElement settings, CancellationToken ct)
    {
        await mediator.Send(new UpdateSiteSettingsCommand(currentUser.UserId, currentUser.WebsiteId, settings), ct);
        return NoContent();
    }

    [HttpGet("context")]
    public async Task<IActionResult> GetContextSettings(CancellationToken ct)
    {
        var result = await mediator.Send(new GetContextSettingsQuery(currentUser.UserId, currentUser.WebsiteId, currentUser.ContextId), ct);
        return result.Value is null ? Ok(new { }) : Content(result.Value, "application/json");
    }

    [HttpPut("context")]
    public async Task<IActionResult> UpdateContextSettings([FromBody] JsonElement settings, CancellationToken ct)
    {
        await mediator.Send(new UpdateContextSettingsCommand(currentUser.UserId, currentUser.WebsiteId, currentUser.ContextId, settings), ct);
        return NoContent();
    }

    [HttpGet("notification-preferences")]
    public async Task<IActionResult> GetNotificationPreferences(CancellationToken ct)
    {
        var result = await mediator.Send(new GetNotificationPreferencesQuery(currentUser.UserId, currentUser.WebsiteId), ct);
        return result.Value is null ? Ok(new { }) : Content(result.Value, "application/json");
    }

    [HttpPut("notification-preferences")]
    public async Task<IActionResult> UpdateNotificationPreferences([FromBody] JsonElement preferences, CancellationToken ct)
    {
        await mediator.Send(new UpdateNotificationPreferencesCommand(currentUser.UserId, currentUser.WebsiteId, preferences), ct);
        return NoContent();
    }

    [HttpGet("quick-links")]
    public async Task<IActionResult> GetQuickLinks(CancellationToken ct)
    {
        var result = await mediator.Send(new GetQuickLinksQuery(currentUser.UserId, currentUser.WebsiteId), ct);
        return result.Value is null ? Ok(new { }) : Content(result.Value, "application/json");
    }

    [HttpPut("quick-links")]
    public async Task<IActionResult> UpdateQuickLinks([FromBody] JsonElement quickLinks, CancellationToken ct)
    {
        await mediator.Send(new UpdateQuickLinksCommand(currentUser.UserId, currentUser.WebsiteId, quickLinks), ct);
        return NoContent();
    }

    [HttpGet("user-config")]
    public async Task<IActionResult> GetUserConfig(CancellationToken ct)
    {
        var result = await mediator.Send(new GetUserConfigurationQuery(currentUser.UserId, currentUser.WebsiteId), ct);
        return result.Value is null ? Ok(new { }) : Content(result.Value, "application/json");
    }

    [HttpGet("defaults")]
    public async Task<IActionResult> GetDefaultConfig(CancellationToken ct)
    {
        var result = await mediator.Send(new GetDefaultConfigurationQuery(currentUser.WebsiteId), ct);
        return result.Value is null ? Ok(new { }) : Content(result.Value, "application/json");
    }
}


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
[Route("api/v{version:apiVersion}/agent-website/navigation")]
[Authorize]
[EnableRateLimiting("per-user")]
public sealed class NavigationController(IMediator mediator, ICurrentUserProvider currentUser) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetNavigation(CancellationToken ct)
    {
        var result = await mediator.Send(new GetNavigationQuery(currentUser.UserId, currentUser.WebsiteId), ct);
        return Ok(result.Value);
    }

    [HttpPut]
    public async Task<IActionResult> SaveNavigation([FromBody] SaveNavigationRequest request, CancellationToken ct)
    {
        await mediator.Send(new SaveNavigationCommand(request.CurrentPages, currentUser.UserId, currentUser.WebsiteId), ct);
        return NoContent();
    }

    // â”€â”€ Testimonials â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

    [HttpGet("testimonials")]
    public async Task<IActionResult> GetTestimonials([FromQuery] int? testimonialId, CancellationToken ct)
    {
        var result = await mediator.Send(new GetTestimonialsQuery(testimonialId, currentUser.UserId, currentUser.WebsiteId), ct);
        return Ok(result.Value);
    }

    [HttpPost("testimonials")]
    public async Task<IActionResult> SaveTestimonial([FromBody] JsonElement testimonial, CancellationToken ct)
    {
        var result = await mediator.Send(new SaveTestimonialCommand(testimonial, currentUser.UserId, currentUser.WebsiteId), ct);
        return Ok(new { id = result.Value });
    }

    [HttpDelete("testimonials/{testimonialId:int}")]
    public async Task<IActionResult> RemoveTestimonial(int testimonialId, CancellationToken ct)
    {
        await mediator.Send(new RemoveTestimonialCommand(testimonialId, currentUser.UserId, currentUser.WebsiteId), ct);
        return NoContent();
    }

    // â”€â”€ Press â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

    [HttpGet("press")]
    public async Task<IActionResult> GetPress([FromQuery] int? pressId, CancellationToken ct)
    {
        var result = await mediator.Send(new GetPressQuery(pressId, currentUser.UserId, currentUser.WebsiteId), ct);
        return Ok(result.Value);
    }

    [HttpPost("press")]
    public async Task<IActionResult> SavePress([FromBody] JsonElement press, CancellationToken ct)
    {
        var result = await mediator.Send(new SavePressCommand(press, currentUser.UserId, currentUser.WebsiteId), ct);
        return Ok(new { id = result.Value });
    }

    [HttpDelete("press/{pressId:int}")]
    public async Task<IActionResult> RemovePress(int pressId, CancellationToken ct)
    {
        await mediator.Send(new RemovePressCommand(pressId, currentUser.UserId, currentUser.WebsiteId), ct);
        return NoContent();
    }

    // â”€â”€ Custom pages â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

    [HttpGet("custom-pages")]
    public async Task<IActionResult> GetCustomPages([FromQuery] int? pageId, CancellationToken ct)
    {
        var result = await mediator.Send(new GetCustomPagesQuery(pageId, currentUser.UserId, currentUser.WebsiteId), ct);
        return Ok(result.Value);
    }

    [HttpGet("custom-pages/library-sources")]
    public async Task<IActionResult> GetLibrarySources(CancellationToken ct)
    {
        var result = await mediator.Send(new GetLibrarySourcesQuery(currentUser.WebsiteId), ct);
        return Ok(result.Value);
    }

    [HttpPost("custom-pages")]
    public async Task<IActionResult> SaveCustomPage(
        [FromBody] JsonElement customPage,
        [FromQuery] bool? withResponse,
        CancellationToken ct)
    {
        var result = await mediator.Send(new SaveCustomPageCommand(customPage, withResponse ?? false, currentUser.UserId, currentUser.WebsiteId), ct);
        return Ok(new { id = result.Value });
    }

    [HttpPut("custom-pages")]
    public async Task<IActionResult> SaveAllCustomPages([FromBody] JsonElement customPages, CancellationToken ct)
    {
        await mediator.Send(new SaveAllCustomPagesCommand(customPages, currentUser.UserId, currentUser.WebsiteId), ct);
        return NoContent();
    }

    [HttpDelete("custom-pages/{pageId:int}")]
    public async Task<IActionResult> RemoveCustomPage(int pageId, CancellationToken ct)
    {
        await mediator.Send(new RemoveCustomPageCommand(pageId, currentUser.UserId, currentUser.WebsiteId), ct);
        return NoContent();
    }

    [HttpPut("custom-pages/{pageId:int}/activate")]
    public async Task<IActionResult> ActivateCustomPage(int pageId, CancellationToken ct)
    {
        await mediator.Send(new ActivateCustomPageCommand(pageId, currentUser.UserId, currentUser.WebsiteId), ct);
        return NoContent();
    }

    [HttpPut("custom-pages/{pageId:int}/deactivate")]
    public async Task<IActionResult> DeactivateCustomPage(int pageId, CancellationToken ct)
    {
        await mediator.Send(new DeactivateCustomPageCommand(pageId, currentUser.UserId, currentUser.WebsiteId), ct);
        return NoContent();
    }

    [HttpGet("custom-pages/{pageId:int}/meta")]
    public async Task<IActionResult> GetCustomPageMeta(int pageId, CancellationToken ct)
    {
        var result = await mediator.Send(new GetCustomPageMetaQuery(pageId, currentUser.WebsiteId), ct);
        return Ok(result.Value);
    }

    [HttpPut("custom-pages/{pageId:int}/meta")]
    public async Task<IActionResult> SetCustomPageMeta(int pageId, [FromBody] SetPageMetaRequest request, CancellationToken ct)
    {
        await mediator.Send(new SetCustomPageMetaCommand(pageId, request.Meta, currentUser.UserId, currentUser.WebsiteId), ct);
        return NoContent();
    }
}

// â”€â”€ Request models â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

public sealed record SaveNavigationRequest(string CurrentPages);
public sealed record SetPageMetaRequest(string Meta);


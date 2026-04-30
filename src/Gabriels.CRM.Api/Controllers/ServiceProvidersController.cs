using Gabriels.CRM.Application.Commands.ServiceProviders;
using Gabriels.CRM.Application.Queries.ServiceProviders;
using Gabriels.CRM.Domain.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Gabriels.CRM.Api.Controllers;

[ApiController]
[Route("api/v{version:apiVersion}/service-providers")]
[Authorize]
[EnableRateLimiting("per-user")]
public sealed class ServiceProvidersController(IMediator mediator, ICurrentUserProvider currentUser) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] string? category, CancellationToken ct)
    {
        var result = await mediator.Send(new GetServiceProvidersQuery(currentUser.WebsiteId, category), ct);
        return Ok(result.Value);
    }

    [HttpGet("{idProvider:int}")]
    public async Task<IActionResult> GetById(int idProvider, CancellationToken ct)
    {
        var result = await mediator.Send(new GetServiceProviderByIdQuery(idProvider, currentUser.WebsiteId), ct);
        return result.Value is null ? NotFound() : Ok(result.Value);
    }

    [HttpGet("categories")]
    public async Task<IActionResult> GetCategories(CancellationToken ct)
    {
        var result = await mediator.Send(new GetServiceProviderCategoriesQuery(currentUser.WebsiteId), ct);
        return Ok(result.Value);
    }

    [HttpPost]
    public async Task<IActionResult> Add([FromBody] ServiceProviderRequest request, CancellationToken ct)
    {
        var result = await mediator.Send(new AddServiceProviderCommand(
            request.Name, request.Category, request.Phone, request.Email, request.Website, request.Notes,
            currentUser.WebsiteId, currentUser.UserId), ct);
        return Ok(new { id = result.Value });
    }

    [HttpPut("{idProvider:int}")]
    public async Task<IActionResult> Update(int idProvider, [FromBody] ServiceProviderRequest request, CancellationToken ct)
    {
        await mediator.Send(new UpdateServiceProviderCommand(
            idProvider, request.Name, request.Category, request.Phone, request.Email, request.Website, request.Notes), ct);
        return NoContent();
    }

    [HttpDelete("{idProvider:int}")]
    public async Task<IActionResult> Delete(int idProvider, CancellationToken ct)
    {
        await mediator.Send(new DeleteServiceProviderCommand(idProvider), ct);
        return NoContent();
    }

    [HttpGet("reviews")]
    public async Task<IActionResult> GetReviews([FromQuery] int? idProvider, CancellationToken ct)
    {
        var result = await mediator.Send(new GetServiceProviderReviewsQuery(currentUser.WebsiteId, idProvider), ct);
        return Ok(result.Value);
    }

    [HttpPost("{idProvider:int}/reviews")]
    public async Task<IActionResult> Review(int idProvider, [FromBody] ServiceProviderReviewRequest request, CancellationToken ct)
    {
        var result = await mediator.Send(new ReviewServiceProviderCommand(
            idProvider, request.Rating, request.Comment, currentUser.UserId, currentUser.WebsiteId), ct);
        return Ok(new { id = result.Value });
    }
}

// â”€â”€ Request models â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

public sealed record ServiceProviderRequest(
    string Name,
    string? Category,
    string? Phone,
    string? Email,
    string? Website,
    string? Notes);

public sealed record ServiceProviderReviewRequest(int Rating, string? Comment);


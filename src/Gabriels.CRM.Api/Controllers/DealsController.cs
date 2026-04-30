using Gabriels.CRM.Application.Commands.Deals;
using Gabriels.CRM.Application.Queries.Deals;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.ContextProviders;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Gabriels.CRM.Api.Controllers;

/// <summary>
/// Replaces DealsHandler.ashx (11 actions) — deal CRUD, deal types/statuses/sides,
/// and testimonial requests.
/// </summary>
[ApiController]
[Route("api/v{version:apiVersion}/deals")]
[Authorize]
[EnableRateLimiting("per-user")]
public sealed class DealsController(
    IMediator mediator,
    ICurrentUserProvider currentUser) : ControllerBase
{

    // ── Deals ──────────────────────────────────────────────────────────────

    [HttpGet]
    public async Task<IActionResult> GetDeals([FromQuery] DealsFilter filter, CancellationToken ct)
    {
        var repoFilter = new DealFilter
        {
            IdAppUser = currentUser.UserId,
            IdContact = filter.IdContact,
            Status = filter.Status,
            From = filter.From,
            To = filter.To
        };
        var result = await mediator.Send(new GetDealsQuery(repoFilter), ct);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Error);
    }

    [HttpGet("by-lead/{idLead:int}")]
    public async Task<IActionResult> GetByLead(int idLead, CancellationToken ct)
    {
        var result = await mediator.Send(new GetDealsByLeadQuery(idLead), ct);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Error);
    }

    [HttpGet("{idDeal:int}")]
    public async Task<IActionResult> GetById(int idDeal, CancellationToken ct)
    {
        var result = await mediator.Send(new GetDealByIdQuery(idDeal), ct);
        return result.IsSuccess ? Ok(result.Value) : NotFound(result.Error);
    }

    [HttpPost]
    public async Task<IActionResult> AddDeal([FromBody] DealRequest request, CancellationToken ct)
    {
        var result = await mediator.Send(new AddDealCommand(
            request.IdLead,
            request.IdDealType,
            request.IdDealStatus,
            request.IdDealSide,
            request.Price,
            request.Commission,
            request.CloseDate,
            request.Notes,
            currentUser.UserId), ct);
        return result.IsSuccess ? Ok(new { id = result.Value }) : BadRequest(result.Error);
    }

    [HttpPut("{idDeal:int}")]
    public async Task<IActionResult> UpdateDeal(int idDeal, [FromBody] DealRequest request, CancellationToken ct)
    {
        var result = await mediator.Send(new UpdateDealCommand(
            idDeal,
            request.IdLead,
            request.IdDealType,
            request.IdDealStatus,
            request.IdDealSide,
            request.Price,
            request.Commission,
            request.CloseDate,
            request.Notes,
            currentUser.UserId), ct);
        return result.IsSuccess ? NoContent() : BadRequest(result.Error);
    }

    [HttpDelete("{idDeal:int}")]
    public async Task<IActionResult> DeleteDeal(int idDeal, CancellationToken ct)
    {
        var result = await mediator.Send(new DeleteDealCommand(idDeal, currentUser.UserId), ct);
        return result.IsSuccess ? NoContent() : BadRequest(result.Error);
    }

    // ── Lookups ────────────────────────────────────────────────────────────

    [HttpGet("types-statuses")]
    public async Task<IActionResult> GetDealTypesStatuses(CancellationToken ct)
    {
        var result = await mediator.Send(new GetDealTypesStatusesQuery(), ct);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Error);
    }

    [HttpGet("sides")]
    public async Task<IActionResult> GetDealSides(CancellationToken ct)
    {
        var result = await mediator.Send(new GetDealSidesQuery(), ct);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Error);
    }

    // ── Testimonials ───────────────────────────────────────────────────────

    [HttpGet("{idDeal:int}/testimonials")]
    public async Task<IActionResult> GetTestimonials(int idDeal, CancellationToken ct)
    {
        var result = await mediator.Send(new GetTestimonialsQuery(idDeal), ct);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Error);
    }

    [HttpPost("{idDeal:int}/testimonials/request")]
    public async Task<IActionResult> RequestTestimonial(int idDeal, CancellationToken ct)
    {
        var result = await mediator.Send(new RequestTestimonialCommand(idDeal), ct);
        return result.IsSuccess ? Ok() : BadRequest(result.Error);
    }

    [HttpPost("{idDeal:int}/testimonials/resend")]
    public async Task<IActionResult> ResendTestimonial(int idDeal, CancellationToken ct)
    {
        var result = await mediator.Send(new ResendTestimonialCommand(idDeal), ct);
        return result.IsSuccess ? NoContent() : BadRequest(result.Error);
    }
}

// ── Request models ─────────────────────────────────────────────────────────

public sealed record DealsFilter(
    [property: FromQuery] int? IdContact,
    [property: FromQuery] string? Status,
    [property: FromQuery] DateOnly? From,
    [property: FromQuery] DateOnly? To);

public sealed record DealRequest(
    int? IdLead,
    int IdDealType,
    int IdDealStatus,
    int IdDealSide,
    decimal? Price,
    decimal? Commission,
    DateOnly? CloseDate,
    string? Notes);

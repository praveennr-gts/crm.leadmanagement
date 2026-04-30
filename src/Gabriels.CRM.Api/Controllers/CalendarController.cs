using Gabriels.CRM.Application.Commands.Calendar;
using Gabriels.CRM.Application.Queries.Calendar;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.ContextProviders;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Gabriels.CRM.Api.Controllers;

/// <summary>
/// Replaces CalendarHandler.ashx (18 actions) — calendar events, recurring events,
/// RSVP events, and completion tracking.
/// </summary>
[ApiController]
[Route("api/v{version:apiVersion}/calendar")]
[Authorize]
[EnableRateLimiting("per-user")]
public sealed class CalendarController(
    IMediator mediator,
    ICurrentUserProvider currentUser) : ControllerBase
{

    // ── Events ─────────────────────────────────────────────────────────────

    [HttpGet("events")]
    public async Task<IActionResult> GetEvents([FromQuery] CalendarEventsFilter filter, CancellationToken ct)
    {
        var repoFilter = new CalendarEventFilter
        {
            IdAppUser = currentUser.UserId,
            From = filter.From,
            To = filter.To,
            IdContact = filter.IdContact
        };
        var result = await mediator.Send(new GetCalendarEventsQuery(repoFilter), ct);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Error);
    }

    [HttpGet("events/scheduled")]
    public async Task<IActionResult> GetScheduledEvents(CancellationToken ct)
    {
        var result = await mediator.Send(new GetScheduledCalendarEventsQuery(currentUser.UserId), ct);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Error);
    }

    [HttpPost("events")]
    public async Task<IActionResult> AddEvent([FromBody] CalendarEventRequest request, CancellationToken ct)
    {
        var result = await mediator.Send(new AddCalendarEventCommand(
            request.Title, request.StartTime, request.EndTime,
            request.Description, request.Location, request.IdContact,
            currentUser.UserId, currentUser.Username), ct);
        return result.IsSuccess ? Ok(new { id = result.Value }) : BadRequest(result.Error);
    }

    [HttpPut("events/{idEvent:int}")]
    public async Task<IActionResult> UpdateEvent(int idEvent, [FromBody] CalendarEventRequest request, CancellationToken ct)
    {
        var result = await mediator.Send(new UpdateCalendarEventCommand(
            idEvent, request.Title, request.StartTime, request.EndTime,
            request.Description, request.Location, request.IdContact), ct);
        return result.IsSuccess ? NoContent() : BadRequest(result.Error);
    }

    [HttpDelete("events/{idEvent:int}")]
    public async Task<IActionResult> DeleteEvent(int idEvent, CancellationToken ct)
    {
        var result = await mediator.Send(new DeleteCalendarEventCommand(idEvent), ct);
        return result.IsSuccess ? NoContent() : BadRequest(result.Error);
    }

    [HttpPost("events/{idEvent:int}/complete")]
    public async Task<IActionResult> MarkAsCompleted(int idEvent, CancellationToken ct)
    {
        var result = await mediator.Send(new MarkCalendarEventCompletedCommand(idEvent), ct);
        return result.IsSuccess ? NoContent() : BadRequest(result.Error);
    }

    // ── Recurring events ───────────────────────────────────────────────────

    [HttpGet("recurring/{idEvent:int}")]
    public async Task<IActionResult> GetRecurringEventById(int idEvent, CancellationToken ct)
    {
        var result = await mediator.Send(new GetRecurringEventByIdQuery(idEvent), ct);
        return result.IsSuccess ? Ok(result.Value) : NotFound(result.Error);
    }

    [HttpPost("recurring")]
    public async Task<IActionResult> AddRecurringEvent([FromBody] RecurringEventRequest request, CancellationToken ct)
    {
        var result = await mediator.Send(new AddRecurringEventCommand(
            request.Title, request.StartTime, request.EndTime,
            request.RecurrenceType, request.RecurrenceEndDate,
            request.Description, request.IdContact,
            currentUser.UserId, currentUser.Username), ct);
        return result.IsSuccess ? Ok(new { id = result.Value }) : BadRequest(result.Error);
    }

    [HttpPut("recurring/{idEvent:int}")]
    public async Task<IActionResult> UpdateRecurringEvent(int idEvent, [FromBody] RecurringEventRequest request, CancellationToken ct)
    {
        var result = await mediator.Send(new UpdateRecurringEventCommand(
            idEvent, request.Title, request.StartTime, request.EndTime,
            request.RecurrenceType, request.RecurrenceEndDate,
            request.Description, request.IdContact), ct);
        return result.IsSuccess ? NoContent() : BadRequest(result.Error);
    }

    [HttpDelete("recurring/{idEvent:int}")]
    public async Task<IActionResult> DeleteRecurringEvent(int idEvent, CancellationToken ct)
    {
        var result = await mediator.Send(new DeleteRecurringEventCommand(idEvent), ct);
        return result.IsSuccess ? NoContent() : BadRequest(result.Error);
    }

    // ── RSVP events ────────────────────────────────────────────────────────

    [HttpGet("rsvp")]
    public async Task<IActionResult> GetRsvpEvents(CancellationToken ct)
    {
        var result = await mediator.Send(new GetRsvpEventsQuery(currentUser.UserId), ct);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Error);
    }

    [HttpGet("rsvp/{idEvent:int}")]
    public async Task<IActionResult> GetRsvpEventById(int idEvent, CancellationToken ct)
    {
        var result = await mediator.Send(new GetRsvpEventByIdQuery(idEvent), ct);
        return result.IsSuccess ? Ok(result.Value) : NotFound(result.Error);
    }

    [HttpGet("rsvp/{idEvent:int}/recipients")]
    public async Task<IActionResult> GetRsvpEventRecipients(int idEvent, CancellationToken ct)
    {
        var result = await mediator.Send(new GetRsvpEventRecipientsQuery(idEvent), ct);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Error);
    }

    [HttpPost("rsvp")]
    public async Task<IActionResult> CreateRsvpEvent([FromBody] RsvpEventRequest request, CancellationToken ct)
    {
        var result = await mediator.Send(new CreateRsvpEventCommand(
            request.Title, request.EventDateTime, request.Location,
            request.Description, request.IdRecipients, currentUser.UserId), ct);
        return result.IsSuccess ? Ok(new { id = result.Value }) : BadRequest(result.Error);
    }

    [HttpPut("rsvp/{idEvent:int}")]
    public async Task<IActionResult> UpdateRsvpEvent(int idEvent, [FromBody] RsvpEventRequest request, CancellationToken ct)
    {
        var result = await mediator.Send(new UpdateRsvpEventCommand(
            idEvent, request.Title, request.EventDateTime, request.Location,
            request.Description, request.IdRecipients), ct);
        return result.IsSuccess ? NoContent() : BadRequest(result.Error);
    }

    [HttpDelete("rsvp/{idEvent:int}")]
    public async Task<IActionResult> DeleteRsvpEvent(int idEvent, CancellationToken ct)
    {
        var result = await mediator.Send(new DeleteRsvpEventCommand(idEvent), ct);
        return result.IsSuccess ? NoContent() : BadRequest(result.Error);
    }

    [HttpPost("rsvp/{idEvent:int}/acknowledge")]
    public async Task<IActionResult> AcknowledgeRsvpEvent(int idEvent, [FromBody] AcknowledgeRsvpRequest request, CancellationToken ct)
    {
        var result = await mediator.Send(new AcknowledgeRsvpEventCommand(
            idEvent, currentUser.UserId, request.Attending, request.Message), ct);
        return result.IsSuccess ? NoContent() : BadRequest(result.Error);
    }
}

// ── Request models ─────────────────────────────────────────────────────────

public sealed record CalendarEventsFilter(
    [property: FromQuery] DateOnly? From,
    [property: FromQuery] DateOnly? To,
    [property: FromQuery] int? IdContact);

public sealed record CalendarEventRequest(
    string Title,
    DateTimeOffset StartTime,
    DateTimeOffset EndTime,
    string? Description,
    string? Location,
    int? IdContact);

public sealed record RecurringEventRequest(
    string Title,
    DateTimeOffset StartTime,
    DateTimeOffset EndTime,
    string RecurrenceType,
    DateOnly? RecurrenceEndDate,
    string? Description,
    int? IdContact);

public sealed record RsvpEventRequest(
    string Title,
    DateTimeOffset EventDateTime,
    string? Location,
    string? Description,
    int[]? IdRecipients);

public sealed record AcknowledgeRsvpRequest(bool Attending, string? Message);

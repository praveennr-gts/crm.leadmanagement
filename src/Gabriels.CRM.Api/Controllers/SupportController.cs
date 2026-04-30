using Gabriels.CRM.Application.Commands.Support;
using Gabriels.CRM.Application.Queries.Support;
using Gabriels.CRM.Shared.ContextProviders;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using System.Text.Json;

namespace Gabriels.CRM.Api.Controllers;

[ApiController]
[Route("api/v{version:apiVersion}/support")]
[Authorize]
[EnableRateLimiting("per-user")]
public sealed class SupportController(
    IMediator mediator,
    ICurrentUserProvider currentUser,
    ILogger<SupportController> logger) : ControllerBase
{
    // ── Configuration ──────────────────────────────────────────────────────

    [HttpGet("configuration")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetConfiguration(CancellationToken ct)
    {
        var result = await mediator.Send(new GetTicketsConfigurationQuery(), ct);
        return Ok(result.Value);
    }

    [HttpPut("configuration")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> SetConfiguration([FromBody] JsonElement config, CancellationToken ct)
    {
        await mediator.Send(new SetTicketsConfigurationCommand(config), ct);
        return NoContent();
    }

    // ── Tickets ────────────────────────────────────────────────────────────

    [HttpGet("tickets")]
    public async Task<IActionResult> ListTickets(CancellationToken ct)
    {
        var result = await mediator.Send(new GetSupportTicketsQuery(), ct);
        return Ok(result.Value);
    }

    [HttpGet("tickets/{idTicket:int}")]
    public async Task<IActionResult> GetTicket(int idTicket, CancellationToken ct)
    {
        var result = await mediator.Send(new GetTicketByIdQuery(idTicket), ct);
        return result.Value is null ? NotFound() : Ok(result.Value);
    }

    [HttpGet("tickets/search")]
    public async Task<IActionResult> SearchTickets([FromQuery] string? term, CancellationToken ct)
    {
        var result = await mediator.Send(new SearchTicketsQuery(term), ct);
        return Ok(result.Value);
    }

    [HttpPost("tickets")]
    public async Task<IActionResult> CreateTicket([FromBody] CreateSupportTicketRequest request, CancellationToken ct)
    {
        logger.LogInformation("Support ticket from {User}: {Subject}", User.Identity?.Name, request.Subject);
        var result = await mediator.Send(new CreateSupportTicketCommand(
            request.Subject, request.Description, request.Category, currentUser.UserId), ct);
        return Ok(new { ticketId = result.Value });
    }

    [HttpPut("tickets/{idTicket:int}")]
    public async Task<IActionResult> UpdateTicket(int idTicket, [FromBody] UpdateSupportTicketRequest request, CancellationToken ct)
    {
        await mediator.Send(new UpdateSupportTicketCommand(
            idTicket, request.Subject, request.Description, request.Status, request.IdAssignee), ct);
        return NoContent();
    }

    [HttpPost("tickets/{idTicket:int}/confirm")]
    public async Task<IActionResult> ConfirmService(int idTicket, CancellationToken ct)
    {
        await mediator.Send(new ConfirmServiceCommand(idTicket), ct);
        return NoContent();
    }

    // ── Comments & attachments ─────────────────────────────────────────────

    [HttpPost("tickets/{idTicket:int}/comments")]
    public async Task<IActionResult> AddComment(int idTicket, [FromBody] AddCommentRequest request, CancellationToken ct)
    {
        var result = await mediator.Send(new AddTicketCommentCommand(idTicket, request.Comment), ct);
        return Ok(new { idComment = result.Value });
    }

    [HttpDelete("tickets/{idTicket:int}/comments/{idComment:int}")]
    public async Task<IActionResult> DeleteComment(int idTicket, int idComment, CancellationToken ct)
    {
        await mediator.Send(new DeleteTicketCommentCommand(idTicket, idComment), ct);
        return NoContent();
    }

    [HttpDelete("tickets/{idTicket:int}/attachments/{idAttachment:int}")]
    public async Task<IActionResult> DeleteAttachment(int idTicket, int idAttachment, CancellationToken ct)
    {
        await mediator.Send(new DeleteTicketAttachmentCommand(idTicket, idAttachment), ct);
        return NoContent();
    }

    // ── Members / round-robin ──────────────────────────────────────────────

    [HttpGet("members")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetSupportMembers(CancellationToken ct)
    {
        var result = await mediator.Send(new GetSupportMembersQuery(), ct);
        return Ok(result.Value);
    }

    [HttpGet("round-robin")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetRoundRobinUsers(CancellationToken ct)
    {
        var result = await mediator.Send(new GetRoundRobinUsersQuery(), ct);
        return Ok(result.Value);
    }

    [HttpPut("round-robin")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> SaveRoundRobinUsers([FromBody] JsonElement roundRobinUsers, CancellationToken ct)
    {
        await mediator.Send(new SaveRoundRobinUsersCommand(roundRobinUsers), ct);
        return NoContent();
    }

    // ── Login tokens ───────────────────────────────────────────────────────

    [HttpGet("login-tokens")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetLoginTokens(CancellationToken ct)
    {
        var result = await mediator.Send(new GetLoginTokensQuery(), ct);
        return Ok(result.Value);
    }

    // ── SSL provisioning ───────────────────────────────────────────────────

    [HttpPost("ssl")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> RequestSslProvisioning([FromBody] SslRequest request, CancellationToken ct)
    {
        logger.LogInformation("SSL provisioning requested for domain {Domain}", request.Domain);
        await mediator.Send(new RequestSslCommand(request.Domain, request.IdWebsite), ct);
        return Ok();
    }

    [HttpGet("ssl/status/{idTicket:int}")]
    public async Task<IActionResult> GetSslStatus(int idTicket, CancellationToken ct)
    {
        var result = await mediator.Send(new GetSslTicketStatusQuery(idTicket), ct);
        return result.Value is null ? NotFound() : Ok(result.Value);
    }
}

// ── Request models ─────────────────────────────────────────────────────────

public sealed record CreateSupportTicketRequest(string Subject, string Description, string? Category);
public sealed record UpdateSupportTicketRequest(string? Subject, string? Description, string? Status, int? IdAssignee);
public sealed record AddCommentRequest(string Comment);
public sealed record SslRequest(string Domain, int IdWebsite);

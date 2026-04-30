using System.Text.Json;
using Gabriels.CRM.Application.Commands.Email;
using Gabriels.CRM.Shared.ContextProviders;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Gabriels.CRM.Api.Controllers;

/// <summary>
/// Replaces EmailHandler.ashx (5 actions) — mass email blast, approval tasks,
/// drip queue updates, and customer account health survey.
/// </summary>
[ApiController]
[Route("api/v{version:apiVersion}/email")]
[Authorize]
[EnableRateLimiting("per-user")]
public sealed class EmailController(
    IMediator mediator,
    ICurrentUserProvider currentUser,
    ILogger<EmailController> logger) : ControllerBase
{
    private readonly ILogger<EmailController> _logger = logger;

    [HttpPost("blast")]
    public async Task<IActionResult> SendBlast([FromBody] EmailBlastRequest request, CancellationToken ct)
    {
        _logger.LogInformation("Mass email blast by {User}: campaign {IdCampaign}", User.Identity?.Name, request.IdCampaign);
        var result = await mediator.Send(new SendMassEmailBlastCommand(
            request.IdCampaign, request.IdContacts, request.ScheduledTime, currentUser.UserId), ct);
        return result.IsSuccess ? Ok() : BadRequest(result.Error);
    }

    [HttpPost("approval-task")]
    public async Task<IActionResult> AddApprovalTaskEmail([FromBody] ApprovalTaskEmailRequest request, CancellationToken ct)
    {
        var result = await mediator.Send(new AddApprovalTaskEmailCommand(
            request.IdCampaign, request.IdProject, request.Notes, currentUser.UserId), ct);
        return result.IsSuccess ? Ok(new { id = result.Value }) : BadRequest(result.Error);
    }

    [HttpPut("approval-task/{idTask:int}")]
    public async Task<IActionResult> UpdateApprovalTaskEmail(int idTask, [FromBody] ApprovalTaskEmailRequest request, CancellationToken ct)
    {
        var result = await mediator.Send(new UpdateApprovalTaskEmailCommand(
            idTask, request.IdCampaign, request.IdProject, request.Notes), ct);
        return result.IsSuccess ? NoContent() : BadRequest(result.Error);
    }

    [HttpPut("drip-queue/{idQueueEmail:int}")]
    public async Task<IActionResult> UpdateQueueDripEmail(int idQueueEmail, [FromBody] UpdateQueueDripEmailRequest request, CancellationToken ct)
    {
        var result = await mediator.Send(new UpdateQueueDripEmailCommand(
            idQueueEmail, request.ScheduledTime, request.Cancel), ct);
        return result.IsSuccess ? NoContent() : BadRequest(result.Error);
    }

    [HttpPost("health-survey")]
    public async Task<IActionResult> SaveHealthSurvey([FromBody] HealthSurveyRequest request, CancellationToken ct)
    {
        var result = await mediator.Send(new SaveHealthSurveyCommand(
            request.IdContact, request.IdTemplate, request.SurveyData), ct);
        return result.IsSuccess ? Ok() : BadRequest(result.Error);
    }
}

// ── Request models ─────────────────────────────────────────────────────────

public sealed record EmailBlastRequest(int IdCampaign, int[]? IdContacts, DateTimeOffset? ScheduledTime);
public sealed record ApprovalTaskEmailRequest(int IdCampaign, int IdProject, string? Notes);
public sealed record UpdateQueueDripEmailRequest(DateTimeOffset? ScheduledTime, bool? Cancel);
public sealed record HealthSurveyRequest(int IdContact, int IdTemplate, JsonElement SurveyData);

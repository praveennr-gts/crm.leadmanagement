using Gabriels.CRM.Application.Commands.Tasks;
using Gabriels.CRM.Application.Queries.Tasks;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.ContextProviders;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Gabriels.CRM.Api.Controllers;

/// <summary>
/// Replaces TaskHandler.ashx (4 actions) — task CRUD + status/priority options.
/// </summary>
[ApiController]
[Route("api/v{version:apiVersion}/tasks")]
[Authorize]
[EnableRateLimiting("per-user")]
public sealed class TasksController(
    IMediator mediator,
    ICurrentUserProvider currentUser) : ControllerBase
{

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] TasksFilter filter, CancellationToken ct)
    {
        var repoFilter = new TaskFilter
        {
            IdAppUser = currentUser.UserId,
            IdContact = filter.IdContact,
            Status = filter.Status
        };
        var result = await mediator.Send(new GetAllTasksQuery(repoFilter), ct);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Error);
    }

    [HttpGet("{idTask:int}")]
    public async Task<IActionResult> GetById(int idTask, CancellationToken ct)
    {
        var result = await mediator.Send(new GetTaskByIdQuery(idTask), ct);
        return result.IsSuccess ? Ok(result.Value) : NotFound(result.Error);
    }

    [HttpPost]
    public async Task<IActionResult> SaveTask([FromBody] SaveTaskRequest request, CancellationToken ct)
    {
        var result = await mediator.Send(new SaveTaskCommand(
            request.IdTask,
            request.Title,
            request.Description,
            request.IdContact,
            request.DueDate,
            request.Priority,
            request.Status,
            currentUser.UserId), ct);
        return result.IsSuccess ? Ok(new { id = result.Value }) : BadRequest(result.Error);
    }

    [HttpGet("options")]
    public async Task<IActionResult> GetOptions(CancellationToken ct)
    {
        var result = await mediator.Send(new GetTaskOptionsQuery(), ct);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Error);
    }
}

// ── Request models ─────────────────────────────────────────────────────────

public sealed record TasksFilter(
    [property: FromQuery] int? IdContact,
    [property: FromQuery] string? Status);

public sealed record SaveTaskRequest(
    int? IdTask,
    string Title,
    string? Description,
    int? IdContact,
    DateOnly? DueDate,
    int? Priority,
    int? Status);

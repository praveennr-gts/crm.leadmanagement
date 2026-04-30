using System.Text.Json;
using Gabriels.CRM.Application.Commands.Workflows;
using Gabriels.CRM.Application.Queries.Workflows;
using Gabriels.CRM.Shared.ContextProviders;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Gabriels.CRM.Api.Controllers;

/// <summary>
/// Replaces WorkflowsHandler.ashx (11 actions) — drip marketing workflow CRUD,
/// workflow tasks, and sharing options.
/// </summary>
[ApiController]
[Route("api/v{version:apiVersion}/workflows")]
[Authorize]
[EnableRateLimiting("per-user")]
public sealed class WorkflowsController(
    IMediator mediator,
    ICurrentUserProvider currentUser) : ControllerBase
{

    [HttpGet]
    public async Task<IActionResult> GetWorkflows(CancellationToken ct)
    {
        var result = await mediator.Send(new GetWorkflowsQuery(currentUser.UserId), ct);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Error);
    }

    [HttpGet("{idWorkflow:int}")]
    public async Task<IActionResult> GetById(int idWorkflow, CancellationToken ct)
    {
        var result = await mediator.Send(new GetWorkflowByIdQuery(idWorkflow), ct);
        return result.IsSuccess ? Ok(result.Value) : NotFound(result.Error);
    }

    [HttpPost]
    public async Task<IActionResult> CreateWorkflow([FromBody] WorkflowRequest request, CancellationToken ct)
    {
        var result = await mediator.Send(new CreateWorkflowCommand(
            request.Name, request.Description, request.IsActive, currentUser.UserId), ct);
        return result.IsSuccess ? Ok(new { id = result.Value }) : BadRequest(result.Error);
    }

    [HttpPut("{idWorkflow:int}")]
    public async Task<IActionResult> UpdateWorkflow(int idWorkflow, [FromBody] WorkflowRequest request, CancellationToken ct)
    {
        var result = await mediator.Send(new UpdateWorkflowCommand(
            idWorkflow, request.Name, request.Description, request.IsActive, currentUser.UserId), ct);
        return result.IsSuccess ? NoContent() : BadRequest(result.Error);
    }

    [HttpDelete("{idWorkflow:int}")]
    public async Task<IActionResult> RemoveWorkflow(int idWorkflow, CancellationToken ct)
    {
        var result = await mediator.Send(new RemoveWorkflowCommand(idWorkflow, currentUser.UserId), ct);
        return result.IsSuccess ? NoContent() : BadRequest(result.Error);
    }

    // ── Workflow tasks ─────────────────────────────────────────────────────

    [HttpGet("{idWorkflow:int}/tasks")]
    public async Task<IActionResult> GetTasks(int idWorkflow, CancellationToken ct)
    {
        var result = await mediator.Send(new GetWorkflowTasksQuery(idWorkflow), ct);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Error);
    }

    [HttpPost("{idWorkflow:int}/tasks")]
    public async Task<IActionResult> CreateTask(int idWorkflow, [FromBody] WorkflowTaskRequest request, CancellationToken ct)
    {
        var result = await mediator.Send(new CreateWorkflowTaskCommand(
            idWorkflow, request.TaskType, request.DelayDays, request.TaskData), ct);
        return result.IsSuccess ? Ok(new { id = result.Value }) : BadRequest(result.Error);
    }

    [HttpPut("{idWorkflow:int}/tasks/{idTask:int}")]
    public async Task<IActionResult> UpdateTask(int idWorkflow, int idTask, [FromBody] WorkflowTaskRequest request, CancellationToken ct)
    {
        var result = await mediator.Send(new UpdateWorkflowTaskCommand(
            idWorkflow, idTask, request.TaskType, request.DelayDays, request.TaskData), ct);
        return result.IsSuccess ? NoContent() : BadRequest(result.Error);
    }

    [HttpDelete("{idWorkflow:int}/tasks/{idTask:int}")]
    public async Task<IActionResult> RemoveTask(int idWorkflow, int idTask, CancellationToken ct)
    {
        var result = await mediator.Send(new RemoveWorkflowTaskCommand(idWorkflow, idTask), ct);
        return result.IsSuccess ? NoContent() : BadRequest(result.Error);
    }

    // ── Sharing ────────────────────────────────────────────────────────────

    [HttpGet("{idWorkflow:int}/share-option")]
    public async Task<IActionResult> GetShareOption(int idWorkflow, CancellationToken ct)
    {
        var result = await mediator.Send(new GetWorkflowShareOptionQuery(idWorkflow), ct);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Error);
    }

    [HttpPut("{idWorkflow:int}/share-option")]
    public async Task<IActionResult> SetShareOption(int idWorkflow, [FromBody] WorkflowShareOptionRequest request, CancellationToken ct)
    {
        var result = await mediator.Send(new SetWorkflowShareOptionCommand(
            idWorkflow, request.ShareOption, request.IdTargets), ct);
        return result.IsSuccess ? NoContent() : BadRequest(result.Error);
    }
}

// ── Request models ─────────────────────────────────────────────────────────

public sealed record WorkflowRequest(string Name, string? Description, bool IsActive);
public sealed record WorkflowTaskRequest(string TaskType, int DelayDays, JsonElement? TaskData);
public sealed record WorkflowShareOptionRequest(int ShareOption, int[]? IdTargets);

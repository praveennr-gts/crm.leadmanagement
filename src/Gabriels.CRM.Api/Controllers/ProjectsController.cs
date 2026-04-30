using Gabriels.CRM.Application.Commands.Projects;
using Gabriels.CRM.Application.Queries.Projects;
using Gabriels.CRM.Domain.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using System.Text.Json;

namespace Gabriels.CRM.Api.Controllers;

[ApiController]
[Route("api/v{version:apiVersion}/projects")]
[Authorize]
[EnableRateLimiting("per-user")]
public sealed class ProjectsController(IMediator mediator, ICurrentUserProvider currentUser) : ControllerBase
{
    // â”€â”€ Project overview â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] ProjectsFilter filter, CancellationToken ct)
    {
        var result = await mediator.Send(new GetProjectsQuery(filter.Type, filter.Status, filter.IdListing, currentUser.UserId, currentUser.WebsiteId), ct);
        return Ok(result.Value);
    }

    [HttpGet("{idTask:int}")]
    public async Task<IActionResult> GetById(int idTask, CancellationToken ct)
    {
        var result = await mediator.Send(new GetProjectTaskDetailQuery(idTask, currentUser.WebsiteId), ct);
        return Ok(result.Value);
    }

    [HttpGet("status")]
    public async Task<IActionResult> GetProjectStatus([FromQuery] int? idTask, CancellationToken ct)
    {
        var result = await mediator.Send(new GetProjectStatusQuery(idTask, currentUser.UserId, currentUser.WebsiteId), ct);
        return result.Value is null ? Ok(new { }) : Content(result.Value, "application/json");
    }

    [HttpGet("transitions")]
    public async Task<IActionResult> GetTransitions([FromQuery] int idTask, CancellationToken ct)
    {
        var result = await mediator.Send(new GetProjectTransitionsQuery(idTask, currentUser.WebsiteId), ct);
        return Ok(result.Value);
    }

    // â”€â”€ Task CRUD â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

    [HttpPost]
    public async Task<IActionResult> AddProjectTask([FromBody] JsonElement task, CancellationToken ct)
    {
        var result = await mediator.Send(new AddProjectTaskCommand(task, currentUser.UserId, currentUser.WebsiteId), ct);
        return Ok(new { idTask = result.Value });
    }

    [HttpPost("bulk")]
    public async Task<IActionResult> AddProjectTasks([FromBody] JsonElement tasks, CancellationToken ct)
    {
        await mediator.Send(new AddProjectTasksCommand(tasks, currentUser.UserId, currentUser.WebsiteId), ct);
        return Ok();
    }

    [HttpPut("{idTask:int}")]
    public async Task<IActionResult> UpdateProjectTask(int idTask, [FromBody] JsonElement task, CancellationToken ct)
    {
        await mediator.Send(new UpdateProjectTaskCommand(idTask, task), ct);
        return NoContent();
    }

    [HttpDelete("{idTask:int}")]
    public async Task<IActionResult> DeleteProjectTask(int idTask, CancellationToken ct)
    {
        await mediator.Send(new DeleteProjectTaskCommand(idTask), ct);
        return NoContent();
    }

    [HttpGet("task-property-website-domain")]
    public async Task<IActionResult> GetTaskPropertyWebsiteDomain([FromQuery] int idTask, CancellationToken ct)
    {
        var result = await mediator.Send(new GetTaskPropertyWebsiteDomainQuery(idTask), ct);
        return Ok(result.Value);
    }

    [HttpDelete("{idTask:int}/attachment/{idAttachment:int}")]
    public async Task<IActionResult> DeleteAttachment(int idTask, int idAttachment, CancellationToken ct)
    {
        await mediator.Send(new DeleteProjectAttachmentCommand(idTask, idAttachment), ct);
        return NoContent();
    }

    // â”€â”€ Workflow transitions â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

    [HttpPost("{idTask:int}/transition")]
    public async Task<IActionResult> TransitionTask(int idTask, [FromBody] TransitionRequest request, CancellationToken ct)
    {
        await mediator.Send(new TransitionTaskCommand(idTask, request.TransitionName, request.Notes, currentUser.UserId), ct);
        return Ok();
    }

    // â”€â”€ AQ task workflow â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

    [HttpPost("{idTask:int}/aq/assign-review")]
    public async Task<IActionResult> AssignAqTaskForReview(int idTask, CancellationToken ct)
    {
        await mediator.Send(new AssignAqTaskForReviewCommand(idTask, currentUser.UserId), ct);
        return NoContent();
    }

    [HttpPost("{idTask:int}/aq/cancel")]
    public async Task<IActionResult> CancelAqTask(int idTask, CancellationToken ct)
    {
        await mediator.Send(new CancelAqTaskCommand(idTask, currentUser.UserId), ct);
        return NoContent();
    }

    [HttpPost("{idTask:int}/aq/approve")]
    public async Task<IActionResult> ApproveAqTask(int idTask, CancellationToken ct)
    {
        await mediator.Send(new ApproveAqTaskCommand(idTask, currentUser.UserId), ct);
        return NoContent();
    }

    [HttpGet("{idTask:int}/aq/document")]
    public async Task<IActionResult> GetAqTaskDocument(int idTask, CancellationToken ct)
    {
        var result = await mediator.Send(new GetAqTaskDocumentQuery(idTask), ct);
        return Ok(result.Value);
    }

    [HttpGet("aq/task-type")]
    public async Task<IActionResult> GetAeTaskType(CancellationToken ct)
    {
        var result = await mediator.Send(new GetAeTaskTypeQuery(currentUser.WebsiteId), ct);
        return result.Value is null ? Ok(new { }) : Content(result.Value, "application/json");
    }

    // â”€â”€ AE project â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

    [HttpPost("ae")]
    public async Task<IActionResult> AddAeProjectTask([FromBody] JsonElement task, CancellationToken ct)
    {
        var result = await mediator.Send(new AddAeProjectTaskCommand(task, currentUser.UserId, currentUser.WebsiteId), ct);
        return Ok(new { idTask = result.Value });
    }

    [HttpPost("{idTask:int}/ae/complete")]
    public async Task<IActionResult> CompleteAeProject(int idTask, CancellationToken ct)
    {
        await mediator.Send(new CompleteAeProjectCommand(idTask, currentUser.UserId), ct);
        return NoContent();
    }

    [HttpGet("ae/users")]
    public async Task<IActionResult> GetAeUsers(CancellationToken ct)
    {
        var result = await mediator.Send(new GetAeUsersQuery(currentUser.WebsiteId), ct);
        return Ok(result.Value);
    }

    // â”€â”€ AOD task â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

    [HttpGet("aod/task-type")]
    public async Task<IActionResult> GetAodTaskType(CancellationToken ct)
    {
        var result = await mediator.Send(new GetAodTaskTypeQuery(currentUser.WebsiteId), ct);
        return result.Value is null ? Ok(new { }) : Content(result.Value, "application/json");
    }

    [HttpGet("aod/status")]
    public async Task<IActionResult> GetAodStatus(CancellationToken ct)
    {
        var result = await mediator.Send(new GetAodStatusQuery(currentUser.WebsiteId), ct);
        return result.Value is null ? Ok(new { }) : Content(result.Value, "application/json");
    }

    [HttpGet("aod/calendar")]
    public async Task<IActionResult> GetAodCalendar(CancellationToken ct)
    {
        var result = await mediator.Send(new GetAodCalendarQuery(currentUser.WebsiteId), ct);
        return result.Value is null ? Ok(new { }) : Content(result.Value, "application/json");
    }

    [HttpPost("{idTask:int}/aod/complete")]
    public async Task<IActionResult> CompleteAodTask(int idTask, CancellationToken ct)
    {
        await mediator.Send(new CompleteAodTaskCommand(idTask, currentUser.UserId), ct);
        return NoContent();
    }

    [HttpPost("{idTask:int}/aod/reject")]
    public async Task<IActionResult> RejectAodTask(int idTask, [FromBody] RejectRequest request, CancellationToken ct)
    {
        await mediator.Send(new RejectAodTaskCommand(idTask, request.Reason, currentUser.UserId), ct);
        return NoContent();
    }

    // â”€â”€ Submissions â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

    [HttpPost("{idTask:int}/submissions")]
    public async Task<IActionResult> AddSubmission(int idTask, [FromBody] JsonElement submission, CancellationToken ct)
    {
        var result = await mediator.Send(new AddProjectSubmissionCommand(idTask, submission, currentUser.UserId), ct);
        return Ok(new { id = result.Value });
    }

    [HttpPut("{idTask:int}/submissions/{idSubmission:int}")]
    public async Task<IActionResult> UpdateSubmission(int idTask, int idSubmission, [FromBody] JsonElement submission, CancellationToken ct)
    {
        await mediator.Send(new UpdateProjectSubmissionCommand(idTask, idSubmission, submission), ct);
        return NoContent();
    }

    [HttpGet("{idTask:int}/sub-tasks")]
    public async Task<IActionResult> GetSubTasks(int idTask, CancellationToken ct)
    {
        var result = await mediator.Send(new GetProjectSubTasksQuery(idTask), ct);
        return Ok(result.Value);
    }

    [HttpGet("{idTask:int}/package-upload-pdfs")]
    public async Task<IActionResult> GetPackageUploadPdfs(int idTask, CancellationToken ct)
    {
        var result = await mediator.Send(new GetPackageUploadPdfsQuery(idTask), ct);
        return Ok(result.Value);
    }

    // â”€â”€ PM (Property Marketing) workflow â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

    [HttpPost("{idTask:int}/pm/accept")]
    public async Task<IActionResult> AcceptPm(int idTask, CancellationToken ct)
    {
        await mediator.Send(new AcceptPmRequestCommand(idTask, currentUser.UserId), ct);
        return NoContent();
    }

    [HttpPost("{idTask:int}/pm/reject")]
    public async Task<IActionResult> RejectPm(int idTask, [FromBody] RejectRequest request, CancellationToken ct)
    {
        await mediator.Send(new RejectPmRequestCommand(idTask, request.Reason, currentUser.UserId), ct);
        return NoContent();
    }

    [HttpPost("{idTask:int}/pm/cancel")]
    public async Task<IActionResult> CancelPm(int idTask, CancellationToken ct)
    {
        await mediator.Send(new CancelPmCommand(idTask, currentUser.UserId), ct);
        return NoContent();
    }

    [HttpPost("{idTask:int}/pm/close")]
    public async Task<IActionResult> ClosePm(int idTask, CancellationToken ct)
    {
        await mediator.Send(new ClosePmCommand(idTask, currentUser.UserId), ct);
        return NoContent();
    }

    [HttpPost("{idTask:int}/pm/reassign")]
    public async Task<IActionResult> ReassignPm(int idTask, [FromBody] ReassignRequest request, CancellationToken ct)
    {
        await mediator.Send(new ReassignPmCommand(idTask, request.IdAssignee, request.Notes, currentUser.UserId), ct);
        return NoContent();
    }

    [HttpPost("{idTask:int}/pm/submission")]
    public async Task<IActionResult> AddPmSubmission(int idTask, [FromBody] JsonElement submission, CancellationToken ct)
    {
        var result = await mediator.Send(new AddPmSubmissionCommand(idTask, submission, currentUser.UserId), ct);
        return Ok(new { id = result.Value });
    }

    [HttpPost("{idTask:int}/pm/complete-with-time")]
    public async Task<IActionResult> CompleteWithTimePm(int idTask, [FromBody] CompleteWithTimeRequest request, CancellationToken ct)
    {
        await mediator.Send(new CompleteWithTimePmCommand(idTask, request.HoursSpent, request.Notes, currentUser.UserId), ct);
        return NoContent();
    }

    [HttpPost("{idTask:int}/pm/import-listing-documents")]
    public async Task<IActionResult> ImportListingDocumentsPm(int idTask, CancellationToken ct)
    {
        await mediator.Send(new ImportListingDocumentsPmCommand(idTask, currentUser.UserId), ct);
        return Ok();
    }

    // â”€â”€ PMP (Property Marketing Package) â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

    [HttpGet("pmp/packages")]
    public async Task<IActionResult> GetPmpPackages(CancellationToken ct)
    {
        var result = await mediator.Send(new GetPmpPackagesQuery(currentUser.WebsiteId), ct);
        return Ok(result.Value);
    }

    [HttpGet("pmp/extra-options")]
    public async Task<IActionResult> GetPmpExtraOptions(CancellationToken ct)
    {
        var result = await mediator.Send(new GetPmpExtraOptionsQuery(currentUser.WebsiteId), ct);
        return Ok(result.Value);
    }

    [HttpGet("pmp/listing-has-request")]
    public async Task<IActionResult> GetListingHasPackageRequest([FromQuery] int idListing, CancellationToken ct)
    {
        var result = await mediator.Send(new GetListingHasPackageRequestQuery(idListing, currentUser.WebsiteId), ct);
        return Ok(new { hasRequest = result.Value });
    }

    [HttpGet("pmp/listing-accepted-request")]
    public async Task<IActionResult> CheckListingAcceptedRequest([FromQuery] int idListing, CancellationToken ct)
    {
        var result = await mediator.Send(new CheckListingAcceptedPackageRequestQuery(idListing, currentUser.WebsiteId), ct);
        return Ok(new { hasAcceptedRequest = result.Value });
    }

    [HttpPost("pmp/a-la-carte")]
    public async Task<IActionResult> CreateALaCarteRequest([FromBody] JsonElement request, CancellationToken ct)
    {
        var result = await mediator.Send(new CreateALaCarteRequestCommand(request, currentUser.UserId, currentUser.WebsiteId), ct);
        return Ok(new { idTask = result.Value });
    }

    [HttpPost("pmp/package-request")]
    public async Task<IActionResult> CreatePmpPackageRequest([FromBody] JsonElement request, CancellationToken ct)
    {
        var result = await mediator.Send(new CreatePmpPackageRequestCommand(request, currentUser.UserId, currentUser.WebsiteId), ct);
        return Ok(new { idTask = result.Value });
    }

    // â”€â”€ Assistant availability â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

    [HttpGet("pmp/designers")]
    public async Task<IActionResult> GetDesigners(CancellationToken ct)
    {
        var result = await mediator.Send(new GetPmpDesignersQuery(currentUser.WebsiteId), ct);
        return Ok(result.Value);
    }

    [HttpGet("pmp/availability-statuses")]
    public async Task<IActionResult> GetAvailabilityStatuses(CancellationToken ct)
    {
        var result = await mediator.Send(new GetPmpAvailabilityStatusesQuery(currentUser.WebsiteId), ct);
        return Ok(result.Value);
    }

    [HttpGet("pmp/services")]
    public async Task<IActionResult> GetPmpServices(CancellationToken ct)
    {
        var result = await mediator.Send(new GetPmpServicesQuery(currentUser.WebsiteId), ct);
        return Ok(result.Value);
    }

    [HttpGet("pmp/designer-availability/{idDesigner:int}")]
    public async Task<IActionResult> GetDesignerAvailability(int idDesigner, CancellationToken ct)
    {
        var result = await mediator.Send(new GetDesignerAvailabilityQuery(idDesigner, currentUser.WebsiteId), ct);
        return Ok(result.Value);
    }

    [HttpPut("pmp/designer-availability/{idDesigner:int}")]
    public async Task<IActionResult> SetDesignerAvailability(int idDesigner, [FromBody] AvailabilityStatusRequest request, CancellationToken ct)
    {
        await mediator.Send(new SetDesignerAvailabilityCommand(idDesigner, request.Status, currentUser.WebsiteId), ct);
        return NoContent();
    }

    [HttpGet("assistants")]
    public async Task<IActionResult> GetAllAssistants(CancellationToken ct)
    {
        var result = await mediator.Send(new GetAllAssistantsQuery(currentUser.WebsiteId), ct);
        return Ok(result.Value);
    }

    [HttpGet("assistants/available")]
    public async Task<IActionResult> GetAvailableAssistants([FromQuery] string? filter, CancellationToken ct)
    {
        var result = await mediator.Send(new GetAvailableAssistantsQuery(filter, currentUser.WebsiteId), ct);
        return Ok(result.Value);
    }

    [HttpGet("assistants/admin-calendar")]
    public async Task<IActionResult> GetAdminCalendar(CancellationToken ct)
    {
        var result = await mediator.Send(new GetAssistantAdminCalendarQuery(currentUser.WebsiteId), ct);
        return Ok(result.Value);
    }

    [HttpPost("assistants/availability")]
    public async Task<IActionResult> AddAssistantAvailability([FromBody] AssistantAvailabilityRequest request, CancellationToken ct)
    {
        var result = await mediator.Send(new AddAssistantAvailabilityCommand(
            request.StartTime, request.EndTime, request.Notes, currentUser.UserId, currentUser.WebsiteId), ct);
        return Ok(new { id = result.Value });
    }

    [HttpPut("assistants/availability/{idAvailability:int}")]
    public async Task<IActionResult> UpdateAssistantAvailability(int idAvailability, [FromBody] AssistantAvailabilityRequest request, CancellationToken ct)
    {
        await mediator.Send(new UpdateAssistantAvailabilityCommand(idAvailability, request.StartTime, request.EndTime, request.Notes), ct);
        return NoContent();
    }

    [HttpDelete("assistants/availability/{idAvailability:int}")]
    public async Task<IActionResult> DeleteAssistantAvailability(int idAvailability, CancellationToken ct)
    {
        await mediator.Send(new DeleteAssistantAvailabilityCommand(idAvailability), ct);
        return NoContent();
    }
}

// â”€â”€ Request models â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

public sealed record ProjectsFilter(
    [property: FromQuery] string? Type,
    [property: FromQuery] string? Status,
    [property: FromQuery] int? IdListing);

public sealed record TransitionRequest(string TransitionName, string? Notes);
public sealed record RejectRequest(string Reason);
public sealed record ReassignRequest(int IdAssignee, string? Notes);
public sealed record CompleteWithTimeRequest(decimal HoursSpent, string? Notes);
public sealed record AvailabilityStatusRequest(int Status);
public sealed record AssistantAvailabilityRequest(DateTimeOffset StartTime, DateTimeOffset EndTime, string? Notes);


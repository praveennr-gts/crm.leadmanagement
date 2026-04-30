using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Results;
using MediatR;
using System.Text.Json;

namespace Gabriels.CRM.Application.Commands.Projects;

// ── Task CRUD ──────────────────────────────────────────────────────────────

public sealed record AddProjectTaskCommand(JsonElement Task, int IdAppUser, int IdWebsite) : IRequest<Result<int>>;

internal sealed class AddProjectTaskHandler(IProjectsRepository repo) : IRequestHandler<AddProjectTaskCommand, Result<int>>
{
    public async Task<Result<int>> Handle(AddProjectTaskCommand req, CancellationToken ct)
        => Result<int>.Success(await repo.AddProjectTaskAsync(req.Task.GetRawText(), req.IdAppUser, req.IdWebsite, ct));
}

public sealed record AddProjectTasksCommand(JsonElement Tasks, int IdAppUser, int IdWebsite) : IRequest<Result>;

internal sealed class AddProjectTasksHandler(IProjectsRepository repo) : IRequestHandler<AddProjectTasksCommand, Result>
{
    public async Task<Result> Handle(AddProjectTasksCommand req, CancellationToken ct)
    {
        await repo.AddProjectTasksAsync(req.Tasks.GetRawText(), req.IdAppUser, req.IdWebsite, ct);
        return Result.Success();
    }
}

public sealed record UpdateProjectTaskCommand(int IdTask, JsonElement Task) : IRequest<Result>;

internal sealed class UpdateProjectTaskHandler(IProjectsRepository repo) : IRequestHandler<UpdateProjectTaskCommand, Result>
{
    public async Task<Result> Handle(UpdateProjectTaskCommand req, CancellationToken ct)
    {
        await repo.UpdateProjectTaskAsync(req.IdTask, req.Task.GetRawText(), ct);
        return Result.Success();
    }
}

public sealed record DeleteProjectTaskCommand(int IdTask) : IRequest<Result>;

internal sealed class DeleteProjectTaskHandler(IProjectsRepository repo) : IRequestHandler<DeleteProjectTaskCommand, Result>
{
    public async Task<Result> Handle(DeleteProjectTaskCommand req, CancellationToken ct)
    {
        await repo.DeleteProjectTaskAsync(req.IdTask, ct);
        return Result.Success();
    }
}

public sealed record DeleteProjectAttachmentCommand(int IdTask, int IdAttachment) : IRequest<Result>;

internal sealed class DeleteProjectAttachmentHandler(IProjectsRepository repo) : IRequestHandler<DeleteProjectAttachmentCommand, Result>
{
    public async Task<Result> Handle(DeleteProjectAttachmentCommand req, CancellationToken ct)
    {
        await repo.DeleteAttachmentAsync(req.IdTask, req.IdAttachment, ct);
        return Result.Success();
    }
}

// ── Transitions ────────────────────────────────────────────────────────────

public sealed record TransitionTaskCommand(int IdTask, string TransitionName, string? Notes, int IdAppUser) : IRequest<Result>;

internal sealed class TransitionTaskHandler(IProjectsRepository repo) : IRequestHandler<TransitionTaskCommand, Result>
{
    public async Task<Result> Handle(TransitionTaskCommand req, CancellationToken ct)
    {
        await repo.TransitionTaskAsync(req.IdTask, req.TransitionName, req.Notes, req.IdAppUser, ct);
        return Result.Success();
    }
}

// ── AQ task ────────────────────────────────────────────────────────────────

public sealed record AssignAqTaskForReviewCommand(int IdTask, int IdAppUser) : IRequest<Result>;

internal sealed class AssignAqTaskForReviewHandler(IProjectsRepository repo) : IRequestHandler<AssignAqTaskForReviewCommand, Result>
{
    public async Task<Result> Handle(AssignAqTaskForReviewCommand req, CancellationToken ct)
    {
        await repo.AssignAqTaskForReviewAsync(req.IdTask, req.IdAppUser, ct);
        return Result.Success();
    }
}

public sealed record CancelAqTaskCommand(int IdTask, int IdAppUser) : IRequest<Result>;

internal sealed class CancelAqTaskHandler(IProjectsRepository repo) : IRequestHandler<CancelAqTaskCommand, Result>
{
    public async Task<Result> Handle(CancelAqTaskCommand req, CancellationToken ct)
    {
        await repo.CancelAqTaskAsync(req.IdTask, req.IdAppUser, ct);
        return Result.Success();
    }
}

public sealed record ApproveAqTaskCommand(int IdTask, int IdAppUser) : IRequest<Result>;

internal sealed class ApproveAqTaskHandler(IProjectsRepository repo) : IRequestHandler<ApproveAqTaskCommand, Result>
{
    public async Task<Result> Handle(ApproveAqTaskCommand req, CancellationToken ct)
    {
        await repo.ApproveAqTaskAsync(req.IdTask, req.IdAppUser, ct);
        return Result.Success();
    }
}

// ── AE project ─────────────────────────────────────────────────────────────

public sealed record AddAeProjectTaskCommand(JsonElement Task, int IdAppUser, int IdWebsite) : IRequest<Result<int>>;

internal sealed class AddAeProjectTaskHandler(IProjectsRepository repo) : IRequestHandler<AddAeProjectTaskCommand, Result<int>>
{
    public async Task<Result<int>> Handle(AddAeProjectTaskCommand req, CancellationToken ct)
        => Result<int>.Success(await repo.AddAeProjectTaskAsync(req.Task.GetRawText(), req.IdAppUser, req.IdWebsite, ct));
}

public sealed record CompleteAeProjectCommand(int IdTask, int IdAppUser) : IRequest<Result>;

internal sealed class CompleteAeProjectHandler(IProjectsRepository repo) : IRequestHandler<CompleteAeProjectCommand, Result>
{
    public async Task<Result> Handle(CompleteAeProjectCommand req, CancellationToken ct)
    {
        await repo.CompleteAeProjectAsync(req.IdTask, req.IdAppUser, ct);
        return Result.Success();
    }
}

// ── AOD task ───────────────────────────────────────────────────────────────

public sealed record CompleteAodTaskCommand(int IdTask, int IdAppUser) : IRequest<Result>;

internal sealed class CompleteAodTaskHandler(IProjectsRepository repo) : IRequestHandler<CompleteAodTaskCommand, Result>
{
    public async Task<Result> Handle(CompleteAodTaskCommand req, CancellationToken ct)
    {
        await repo.CompleteAodTaskAsync(req.IdTask, req.IdAppUser, ct);
        return Result.Success();
    }
}

public sealed record RejectAodTaskCommand(int IdTask, string Reason, int IdAppUser) : IRequest<Result>;

internal sealed class RejectAodTaskHandler(IProjectsRepository repo) : IRequestHandler<RejectAodTaskCommand, Result>
{
    public async Task<Result> Handle(RejectAodTaskCommand req, CancellationToken ct)
    {
        await repo.RejectAodTaskAsync(req.IdTask, req.Reason, req.IdAppUser, ct);
        return Result.Success();
    }
}

// ── Submissions ────────────────────────────────────────────────────────────

public sealed record AddProjectSubmissionCommand(int IdTask, JsonElement Submission, int IdAppUser) : IRequest<Result<int>>;

internal sealed class AddProjectSubmissionHandler(IProjectsRepository repo) : IRequestHandler<AddProjectSubmissionCommand, Result<int>>
{
    public async Task<Result<int>> Handle(AddProjectSubmissionCommand req, CancellationToken ct)
        => Result<int>.Success(await repo.AddSubmissionAsync(req.IdTask, req.Submission.GetRawText(), req.IdAppUser, ct));
}

public sealed record UpdateProjectSubmissionCommand(int IdTask, int IdSubmission, JsonElement Submission) : IRequest<Result>;

internal sealed class UpdateProjectSubmissionHandler(IProjectsRepository repo) : IRequestHandler<UpdateProjectSubmissionCommand, Result>
{
    public async Task<Result> Handle(UpdateProjectSubmissionCommand req, CancellationToken ct)
    {
        await repo.UpdateSubmissionAsync(req.IdTask, req.IdSubmission, req.Submission.GetRawText(), ct);
        return Result.Success();
    }
}

// ── PM workflow ────────────────────────────────────────────────────────────

public sealed record AcceptPmRequestCommand(int IdTask, int IdAppUser) : IRequest<Result>;

internal sealed class AcceptPmRequestHandler(IProjectsRepository repo) : IRequestHandler<AcceptPmRequestCommand, Result>
{
    public async Task<Result> Handle(AcceptPmRequestCommand req, CancellationToken ct)
    {
        await repo.AcceptPmRequestAsync(req.IdTask, req.IdAppUser, ct);
        return Result.Success();
    }
}

public sealed record RejectPmRequestCommand(int IdTask, string Reason, int IdAppUser) : IRequest<Result>;

internal sealed class RejectPmRequestHandler(IProjectsRepository repo) : IRequestHandler<RejectPmRequestCommand, Result>
{
    public async Task<Result> Handle(RejectPmRequestCommand req, CancellationToken ct)
    {
        await repo.RejectPmRequestAsync(req.IdTask, req.Reason, req.IdAppUser, ct);
        return Result.Success();
    }
}

public sealed record CancelPmCommand(int IdTask, int IdAppUser) : IRequest<Result>;

internal sealed class CancelPmHandler(IProjectsRepository repo) : IRequestHandler<CancelPmCommand, Result>
{
    public async Task<Result> Handle(CancelPmCommand req, CancellationToken ct)
    {
        await repo.CancelPmAsync(req.IdTask, req.IdAppUser, ct);
        return Result.Success();
    }
}

public sealed record ClosePmCommand(int IdTask, int IdAppUser) : IRequest<Result>;

internal sealed class ClosePmHandler(IProjectsRepository repo) : IRequestHandler<ClosePmCommand, Result>
{
    public async Task<Result> Handle(ClosePmCommand req, CancellationToken ct)
    {
        await repo.ClosePmAsync(req.IdTask, req.IdAppUser, ct);
        return Result.Success();
    }
}

public sealed record ReassignPmCommand(int IdTask, int IdAssignee, string? Notes, int IdAppUser) : IRequest<Result>;

internal sealed class ReassignPmHandler(IProjectsRepository repo) : IRequestHandler<ReassignPmCommand, Result>
{
    public async Task<Result> Handle(ReassignPmCommand req, CancellationToken ct)
    {
        await repo.ReassignPmAsync(req.IdTask, req.IdAssignee, req.Notes, req.IdAppUser, ct);
        return Result.Success();
    }
}

public sealed record AddPmSubmissionCommand(int IdTask, JsonElement Submission, int IdAppUser) : IRequest<Result<int>>;

internal sealed class AddPmSubmissionHandler(IProjectsRepository repo) : IRequestHandler<AddPmSubmissionCommand, Result<int>>
{
    public async Task<Result<int>> Handle(AddPmSubmissionCommand req, CancellationToken ct)
        => Result<int>.Success(await repo.AddPmSubmissionAsync(req.IdTask, req.Submission.GetRawText(), req.IdAppUser, ct));
}

public sealed record CompleteWithTimePmCommand(int IdTask, decimal HoursSpent, string? Notes, int IdAppUser) : IRequest<Result>;

internal sealed class CompleteWithTimePmHandler(IProjectsRepository repo) : IRequestHandler<CompleteWithTimePmCommand, Result>
{
    public async Task<Result> Handle(CompleteWithTimePmCommand req, CancellationToken ct)
    {
        await repo.CompleteWithTimePmAsync(req.IdTask, req.HoursSpent, req.Notes, req.IdAppUser, ct);
        return Result.Success();
    }
}

public sealed record ImportListingDocumentsPmCommand(int IdTask, int IdAppUser) : IRequest<Result>;

internal sealed class ImportListingDocumentsPmHandler(IProjectsRepository repo) : IRequestHandler<ImportListingDocumentsPmCommand, Result>
{
    public async Task<Result> Handle(ImportListingDocumentsPmCommand req, CancellationToken ct)
    {
        await repo.ImportListingDocumentsPmAsync(req.IdTask, req.IdAppUser, ct);
        return Result.Success();
    }
}

// ── PMP ────────────────────────────────────────────────────────────────────

public sealed record CreateALaCarteRequestCommand(JsonElement Request, int IdAppUser, int IdWebsite) : IRequest<Result<int>>;

internal sealed class CreateALaCarteRequestHandler(IProjectsRepository repo) : IRequestHandler<CreateALaCarteRequestCommand, Result<int>>
{
    public async Task<Result<int>> Handle(CreateALaCarteRequestCommand req, CancellationToken ct)
        => Result<int>.Success(await repo.CreateALaCarteRequestAsync(req.Request.GetRawText(), req.IdAppUser, req.IdWebsite, ct));
}

public sealed record CreatePmpPackageRequestCommand(JsonElement Request, int IdAppUser, int IdWebsite) : IRequest<Result<int>>;

internal sealed class CreatePmpPackageRequestHandler(IProjectsRepository repo) : IRequestHandler<CreatePmpPackageRequestCommand, Result<int>>
{
    public async Task<Result<int>> Handle(CreatePmpPackageRequestCommand req, CancellationToken ct)
        => Result<int>.Success(await repo.CreatePmpPackageRequestAsync(req.Request.GetRawText(), req.IdAppUser, req.IdWebsite, ct));
}

public sealed record SetDesignerAvailabilityCommand(int IdDesigner, int Status, int IdWebsite) : IRequest<Result>;

internal sealed class SetDesignerAvailabilityHandler(IProjectsRepository repo) : IRequestHandler<SetDesignerAvailabilityCommand, Result>
{
    public async Task<Result> Handle(SetDesignerAvailabilityCommand req, CancellationToken ct)
    {
        await repo.SetDesignerAvailabilityAsync(req.IdDesigner, req.Status, req.IdWebsite, ct);
        return Result.Success();
    }
}

// ── Assistants ─────────────────────────────────────────────────────────────

public sealed record AddAssistantAvailabilityCommand(DateTimeOffset StartTime, DateTimeOffset EndTime, string? Notes, int IdAppUser, int IdWebsite) : IRequest<Result<int>>;

internal sealed class AddAssistantAvailabilityHandler(IProjectsRepository repo) : IRequestHandler<AddAssistantAvailabilityCommand, Result<int>>
{
    public async Task<Result<int>> Handle(AddAssistantAvailabilityCommand req, CancellationToken ct)
        => Result<int>.Success(await repo.AddAssistantAvailabilityAsync(req.StartTime, req.EndTime, req.Notes, req.IdAppUser, req.IdWebsite, ct));
}

public sealed record UpdateAssistantAvailabilityCommand(int IdAvailability, DateTimeOffset StartTime, DateTimeOffset EndTime, string? Notes) : IRequest<Result>;

internal sealed class UpdateAssistantAvailabilityHandler(IProjectsRepository repo) : IRequestHandler<UpdateAssistantAvailabilityCommand, Result>
{
    public async Task<Result> Handle(UpdateAssistantAvailabilityCommand req, CancellationToken ct)
    {
        await repo.UpdateAssistantAvailabilityAsync(req.IdAvailability, req.StartTime, req.EndTime, req.Notes, ct);
        return Result.Success();
    }
}

public sealed record DeleteAssistantAvailabilityCommand(int IdAvailability) : IRequest<Result>;

internal sealed class DeleteAssistantAvailabilityHandler(IProjectsRepository repo) : IRequestHandler<DeleteAssistantAvailabilityCommand, Result>
{
    public async Task<Result> Handle(DeleteAssistantAvailabilityCommand req, CancellationToken ct)
    {
        await repo.DeleteAssistantAvailabilityAsync(req.IdAvailability, ct);
        return Result.Success();
    }
}

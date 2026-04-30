using System.Text.Json;
using Gabriels.CRM.Application.Behaviors;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Results;
using MediatR;

namespace Gabriels.CRM.Application.Commands.Email;

// ── Send mass email blast ─────────────────────────────────────────────────

public sealed record SendMassEmailBlastCommand(
    int IdCampaign,
    int[]? IdContacts,
    DateTimeOffset? ScheduledTime,
    int IdAppUser)
    : IRequest<Result>;

public sealed class SendMassEmailBlastCommandHandler(IEmailRepository repository)
    : IRequestHandler<SendMassEmailBlastCommand, Result>
{
    public async Task<Result> Handle(SendMassEmailBlastCommand cmd, CancellationToken ct)
    {
        await repository.SendMassEmailBlastAsync(cmd.IdCampaign, cmd.IdContacts, cmd.ScheduledTime, cmd.IdAppUser, ct);
        return Result.Success();
    }
}

// ── Add approval task email ───────────────────────────────────────────────

public sealed record AddApprovalTaskEmailCommand(int IdCampaign, int IdProject, string? Notes, int IdAppUser)
    : IRequest<Result<int>>;

public sealed class AddApprovalTaskEmailCommandHandler(IEmailRepository repository)
    : IRequestHandler<AddApprovalTaskEmailCommand, Result<int>>
{
    public async Task<Result<int>> Handle(AddApprovalTaskEmailCommand cmd, CancellationToken ct)
    {
        var id = await repository.AddApprovalTaskEmailAsync(cmd.IdCampaign, cmd.IdProject, cmd.Notes, cmd.IdAppUser, ct);
        return Result.Success(id);
    }
}

// ── Update approval task email ────────────────────────────────────────────

public sealed record UpdateApprovalTaskEmailCommand(int IdTask, int IdCampaign, int IdProject, string? Notes)
    : IRequest<Result>;

public sealed class UpdateApprovalTaskEmailCommandHandler(IEmailRepository repository)
    : IRequestHandler<UpdateApprovalTaskEmailCommand, Result>
{
    public async Task<Result> Handle(UpdateApprovalTaskEmailCommand cmd, CancellationToken ct)
    {
        await repository.UpdateApprovalTaskEmailAsync(cmd.IdTask, cmd.IdCampaign, cmd.IdProject, cmd.Notes, ct);
        return Result.Success();
    }
}

// ── Update queued drip email ──────────────────────────────────────────────

public sealed record UpdateQueueDripEmailCommand(int IdQueueEmail, DateTimeOffset? ScheduledTime, bool? Cancel)
    : IRequest<Result>;

public sealed class UpdateQueueDripEmailCommandHandler(IEmailRepository repository)
    : IRequestHandler<UpdateQueueDripEmailCommand, Result>
{
    public async Task<Result> Handle(UpdateQueueDripEmailCommand cmd, CancellationToken ct)
    {
        await repository.UpdateQueueDripEmailAsync(cmd.IdQueueEmail, cmd.ScheduledTime, cmd.Cancel, ct);
        return Result.Success();
    }
}

// ── Save health survey ────────────────────────────────────────────────────

public sealed record SaveHealthSurveyCommand(int IdContact, int IdTemplate, JsonElement SurveyData)
    : IRequest<Result>;

public sealed class SaveHealthSurveyCommandHandler(IEmailRepository repository)
    : IRequestHandler<SaveHealthSurveyCommand, Result>
{
    public async Task<Result> Handle(SaveHealthSurveyCommand cmd, CancellationToken ct)
    {
        await repository.SaveHealthSurveyAsync(cmd.IdContact, cmd.IdTemplate, cmd.SurveyData.GetRawText(), ct);
        return Result.Success();
    }
}

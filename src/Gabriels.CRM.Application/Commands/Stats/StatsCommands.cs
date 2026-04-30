using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Results;
using MediatR;

namespace Gabriels.CRM.Application.Commands.Stats;

// ── Update launch status ───────────────────────────────────────────────────

public sealed record UpdateLaunchStatusCommand(int IdStatus, int Status, string? Notes) : IRequest<Result>;

public sealed class UpdateLaunchStatusCommandHandler(IStatsRepository repository)
    : IRequestHandler<UpdateLaunchStatusCommand, Result>
{
    public async Task<Result> Handle(UpdateLaunchStatusCommand cmd, CancellationToken ct)
    {
        await repository.UpdateLaunchStatusAsync(cmd.IdStatus, cmd.Status, cmd.Notes, ct);
        return Result.Success();
    }
}

// ── Append AE project log ──────────────────────────────────────────────────

public sealed record AppendAeProjectLogCommand(int IdProject, string LogEntry) : IRequest<Result>;

public sealed class AppendAeProjectLogCommandHandler(IStatsRepository repository)
    : IRequestHandler<AppendAeProjectLogCommand, Result>
{
    public async Task<Result> Handle(AppendAeProjectLogCommand cmd, CancellationToken ct)
    {
        await repository.AppendAeProjectLogAsync(cmd.IdProject, cmd.LogEntry, ct);
        return Result.Success();
    }
}

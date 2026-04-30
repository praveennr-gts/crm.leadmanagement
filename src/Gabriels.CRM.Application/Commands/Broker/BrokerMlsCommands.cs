using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Results;
using MediatR;

namespace Gabriels.CRM.Application.Commands.Broker;

// ── Add MLS ───────────────────────────────────────────────────────────────

public sealed record AddMlsCommand(
    int IdWebsite,
    int IdMls,
    string MlsName,
    bool IsNewMls)
    : IRequest<Result>;

public sealed class AddMlsCommandHandler(IBrokerMlsRepository repository)
    : IRequestHandler<AddMlsCommand, Result>
{
    public async Task<Result> Handle(AddMlsCommand cmd, CancellationToken ct)
    {
        await repository.AddMlsAsync(cmd.IdMls, cmd.MlsName, cmd.IsNewMls, cmd.IdWebsite, ct);
        return Result.Success();
    }
}

// ── Delete MLS ────────────────────────────────────────────────────────────

public sealed record DeleteMlsCommand(int IdMls) : IRequest<Result>;

public sealed class DeleteMlsCommandHandler(IBrokerMlsRepository repository)
    : IRequestHandler<DeleteMlsCommand, Result>
{
    public async Task<Result> Handle(DeleteMlsCommand cmd, CancellationToken ct)
    {
        await repository.DeleteMlsAsync(cmd.IdMls, ct);
        return Result.Success();
    }
}

// ── Set MLS active status ─────────────────────────────────────────────────

public sealed record SetMlsActiveStatusCommand(int IdMls, bool IsActive) : IRequest<Result>;

public sealed class SetMlsActiveStatusCommandHandler(IBrokerMlsRepository repository)
    : IRequestHandler<SetMlsActiveStatusCommand, Result>
{
    public async Task<Result> Handle(SetMlsActiveStatusCommand cmd, CancellationToken ct)
    {
        await repository.SetMlsActiveStatusAsync(cmd.IdMls, cmd.IsActive, ct);
        return Result.Success();
    }
}

// ── Approve MLS ───────────────────────────────────────────────────────────

public sealed record ApproveMlsCommand(string AdminApiUrl, int IdWebsite, int IdMls) : IRequest<Result>;

public sealed class ApproveMlsCommandHandler(IBrokerMlsRepository repository)
    : IRequestHandler<ApproveMlsCommand, Result>
{
    public async Task<Result> Handle(ApproveMlsCommand cmd, CancellationToken ct)
    {
        await repository.ApproveMlsAsync(cmd.AdminApiUrl, cmd.IdWebsite, cmd.IdMls, ct);
        return Result.Success();
    }
}

// ── Add MLS office ────────────────────────────────────────────────────────

public sealed record AddMlsOfficeCommand(int IdMls, int[] IdOffices) : IRequest<Result>;

public sealed class AddMlsOfficeCommandHandler(IBrokerMlsRepository repository)
    : IRequestHandler<AddMlsOfficeCommand, Result>
{
    public async Task<Result> Handle(AddMlsOfficeCommand cmd, CancellationToken ct)
    {
        await repository.AddMlsOfficeAsync(cmd.IdMls, cmd.IdOffices, ct);
        return Result.Success();
    }
}

// ── Delete MLS office ─────────────────────────────────────────────────────

public sealed record DeleteMlsOfficeCommand(int IdOffice) : IRequest<Result>;

public sealed class DeleteMlsOfficeCommandHandler(IBrokerMlsRepository repository)
    : IRequestHandler<DeleteMlsOfficeCommand, Result>
{
    public async Task<Result> Handle(DeleteMlsOfficeCommand cmd, CancellationToken ct)
    {
        await repository.DeleteMlsOfficeAsync(cmd.IdOffice, ct);
        return Result.Success();
    }
}

// ── Update MLS office ─────────────────────────────────────────────────────

public sealed record UpdateMlsOfficeCommand(int IdMls, int IdOffice, string? OfficeStatus) : IRequest<Result>;

public sealed class UpdateMlsOfficeCommandHandler(IBrokerMlsRepository repository)
    : IRequestHandler<UpdateMlsOfficeCommand, Result>
{
    public async Task<Result> Handle(UpdateMlsOfficeCommand cmd, CancellationToken ct)
    {
        await repository.UpdateMlsOfficeAsync(cmd.IdMls, cmd.IdOffice, cmd.OfficeStatus, ct);
        return Result.Success();
    }
}

// ── Update MLS office status ──────────────────────────────────────────────

public sealed record UpdateMlsOfficeStatusCommand(int IdOffice, string OfficeStatus) : IRequest<Result>;

public sealed class UpdateMlsOfficeStatusCommandHandler(IBrokerMlsRepository repository)
    : IRequestHandler<UpdateMlsOfficeStatusCommand, Result>
{
    public async Task<Result> Handle(UpdateMlsOfficeStatusCommand cmd, CancellationToken ct)
    {
        await repository.UpdateMlsOfficeStatusAsync(cmd.IdOffice, cmd.OfficeStatus, ct);
        return Result.Success();
    }
}

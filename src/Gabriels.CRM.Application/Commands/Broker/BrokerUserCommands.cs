using Gabriels.CRM.Domain.Entities.Account;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Results;
using MediatR;

namespace Gabriels.CRM.Application.Commands.Broker;

// ── Create user ───────────────────────────────────────────────────────────

public sealed record CreateBrokerUserCommand(
    int IdWebsite,
    string FirstName,
    string LastName,
    string Email,
    string Role,
    bool SendWelcomeEmail)
    : IRequest<Result<int>>;

public sealed class CreateBrokerUserCommandHandler(IBrokerUserRepository repository)
    : IRequestHandler<CreateBrokerUserCommand, Result<int>>
{
    public async Task<Result<int>> Handle(CreateBrokerUserCommand cmd, CancellationToken ct)
    {
        var user = new AppUser
        {
            FirstName = cmd.FirstName,
            LastName = cmd.LastName,
            Email = cmd.Email,
            IdWebsite = cmd.IdWebsite
        };
        var id = await repository.CreateUserAsync(user, cmd.Role, cmd.SendWelcomeEmail, ct);
        return Result.Success(id);
    }
}

// ── Update user ───────────────────────────────────────────────────────────

public sealed record UpdateBrokerUserCommand(
    int IdAppUser,
    string? FirstName,
    string? LastName,
    string? Email,
    int? IdWebsite)
    : IRequest<Result>;

public sealed class UpdateBrokerUserCommandHandler(IBrokerUserRepository repository)
    : IRequestHandler<UpdateBrokerUserCommand, Result>
{
    public async Task<Result> Handle(UpdateBrokerUserCommand cmd, CancellationToken ct)
    {
        var user = new AppUser
        {
            IdAppUser = cmd.IdAppUser,
            FirstName = cmd.FirstName ?? string.Empty,
            LastName = cmd.LastName ?? string.Empty,
            Email = cmd.Email ?? string.Empty,
            IdWebsite = cmd.IdWebsite ?? 0
        };
        await repository.UpdateUserAsync(user, ct);
        return Result.Success();
    }
}

// ── Change role ───────────────────────────────────────────────────────────

public sealed record ChangeBrokerUserRoleCommand(int IdUser, string Role) : IRequest<Result>;

public sealed class ChangeBrokerUserRoleCommandHandler(IBrokerUserRepository repository)
    : IRequestHandler<ChangeBrokerUserRoleCommand, Result>
{
    public async Task<Result> Handle(ChangeBrokerUserRoleCommand cmd, CancellationToken ct)
    {
        await repository.ChangeUserRoleAsync(cmd.IdUser, cmd.Role, ct);
        return Result.Success();
    }
}

// ── Suspend user ──────────────────────────────────────────────────────────

public sealed record SuspendBrokerUserCommand(int IdUser) : IRequest<Result>;

public sealed class SuspendBrokerUserCommandHandler(IBrokerUserRepository repository)
    : IRequestHandler<SuspendBrokerUserCommand, Result>
{
    public async Task<Result> Handle(SuspendBrokerUserCommand cmd, CancellationToken ct)
    {
        await repository.SuspendUserAsync(cmd.IdUser, ct);
        return Result.Success();
    }
}

// ── Reactivate user ───────────────────────────────────────────────────────

public sealed record ReactivateBrokerUserCommand(int IdUser) : IRequest<Result>;

public sealed class ReactivateBrokerUserCommandHandler(IBrokerUserRepository repository)
    : IRequestHandler<ReactivateBrokerUserCommand, Result>
{
    public async Task<Result> Handle(ReactivateBrokerUserCommand cmd, CancellationToken ct)
    {
        await repository.ReactivateUserAsync(cmd.IdUser, ct);
        return Result.Success();
    }
}

// ── Delete user ───────────────────────────────────────────────────────────

public sealed record DeleteBrokerUserCommand(int IdUser) : IRequest<Result>;

public sealed class DeleteBrokerUserCommandHandler(IBrokerUserRepository repository)
    : IRequestHandler<DeleteBrokerUserCommand, Result>
{
    public async Task<Result> Handle(DeleteBrokerUserCommand cmd, CancellationToken ct)
    {
        await repository.DeleteUserAsync(cmd.IdUser, ct);
        return Result.Success();
    }
}

// ── Reset password ────────────────────────────────────────────────────────

public sealed record AdminResetBrokerUserPasswordCommand(int IdUser) : IRequest<Result>;

public sealed class AdminResetBrokerUserPasswordCommandHandler(IBrokerUserRepository repository)
    : IRequestHandler<AdminResetBrokerUserPasswordCommand, Result>
{
    public async Task<Result> Handle(AdminResetBrokerUserPasswordCommand cmd, CancellationToken ct)
    {
        await repository.ResetUserPasswordAsync(cmd.IdUser, ct);
        return Result.Success();
    }
}

// ── Update permissions ────────────────────────────────────────────────────

public sealed record UpdateUserPermissionsCommand(
    int IdUser,
    Dictionary<string, bool> Permissions)
    : IRequest<Result>;

public sealed class UpdateUserPermissionsCommandHandler(IBrokerUserRepository repository)
    : IRequestHandler<UpdateUserPermissionsCommand, Result>
{
    public async Task<Result> Handle(UpdateUserPermissionsCommand cmd, CancellationToken ct)
    {
        await repository.UpdateUserPermissionsAsync(cmd.IdUser, cmd.Permissions, ct);
        return Result.Success();
    }
}

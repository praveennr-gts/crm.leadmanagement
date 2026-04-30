using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Results;
using MediatR;

namespace Gabriels.CRM.Application.Commands.Auth;

// ── Register ──────────────────────────────────────────────────────────────

public sealed record RegisterUserCommand(
    string FirstName,
    string LastName,
    string Email,
    string Password,
    string? InviteToken)
    : IRequest<Result<int>>;

public sealed class RegisterUserCommandHandler(IAuthRepository repository)
    : IRequestHandler<RegisterUserCommand, Result<int>>
{
    public async Task<Result<int>> Handle(RegisterUserCommand cmd, CancellationToken ct)
    {
        var id = await repository.RegisterUserAsync(
            cmd.FirstName, cmd.LastName, cmd.Email, cmd.Password, cmd.InviteToken, ct);
        return Result.Success(id);
    }
}

// ── Confirm email ─────────────────────────────────────────────────────────

public sealed record ConfirmEmailCommand(int IdAppUser, string PackageType) : IRequest<Result>;

public sealed class ConfirmEmailCommandHandler(IAuthRepository repository)
    : IRequestHandler<ConfirmEmailCommand, Result>
{
    public async Task<Result> Handle(ConfirmEmailCommand cmd, CancellationToken ct)
    {
        await repository.ConfirmEmailAsync(cmd.IdAppUser, cmd.PackageType, ct);
        return Result.Success();
    }
}

// ── Confirm new primary email ─────────────────────────────────────────────

public sealed record ConfirmNewEmailCommand(int IdAppUser) : IRequest<Result>;

public sealed class ConfirmNewEmailCommandHandler(IAuthRepository repository)
    : IRequestHandler<ConfirmNewEmailCommand, Result>
{
    public async Task<Result> Handle(ConfirmNewEmailCommand cmd, CancellationToken ct)
    {
        await repository.ConfirmNewEmailAsync(cmd.IdAppUser, ct);
        return Result.Success();
    }
}

// ── Close data link modal ─────────────────────────────────────────────────

public sealed record CloseDataLinkCommand(int IdAppUser) : IRequest<Result>;

public sealed class CloseDataLinkCommandHandler(IAuthRepository repository)
    : IRequestHandler<CloseDataLinkCommand, Result>
{
    public async Task<Result> Handle(CloseDataLinkCommand cmd, CancellationToken ct)
    {
        await repository.CloseDataLinkAsync(cmd.IdAppUser, ct);
        return Result.Success();
    }
}

// ── Request password reset ────────────────────────────────────────────────

public sealed record RequestPasswordResetCommand(string Email) : IRequest<Result>;

public sealed class RequestPasswordResetCommandHandler(IAuthRepository repository)
    : IRequestHandler<RequestPasswordResetCommand, Result>
{
    public async Task<Result> Handle(RequestPasswordResetCommand cmd, CancellationToken ct)
    {
        await repository.SendPasswordResetEmailAsync(cmd.Email, ct);
        return Result.Success();
    }
}

// ── Complete password reset ───────────────────────────────────────────────

public sealed record CompletePasswordResetCommand(string Token, string Email, string NewPassword) : IRequest<Result>;

public sealed class CompletePasswordResetCommandHandler(IAuthRepository repository)
    : IRequestHandler<CompletePasswordResetCommand, Result>
{
    public async Task<Result> Handle(CompletePasswordResetCommand cmd, CancellationToken ct)
    {
        await repository.ResetPasswordAsync(cmd.Token, cmd.Email, cmd.NewPassword, ct);
        return Result.Success();
    }
}

// ── Send magic-link login email ───────────────────────────────────────────

public sealed record SendLoginEmailCommand(string Email) : IRequest<Result>;

public sealed class SendLoginEmailCommandHandler(IAuthRepository repository)
    : IRequestHandler<SendLoginEmailCommand, Result>
{
    public async Task<Result> Handle(SendLoginEmailCommand cmd, CancellationToken ct)
    {
        await repository.SendLoginEmailAsync(cmd.Email, ct);
        return Result.Success();
    }
}

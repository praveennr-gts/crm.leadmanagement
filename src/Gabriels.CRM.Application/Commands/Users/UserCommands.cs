using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Results;
using MediatR;
using System.Text.Json;

namespace Gabriels.CRM.Application.Commands.Users;

// ── Own profile ────────────────────────────────────────────────────────────

public sealed record UpdateApplicationUserCommand(int IdAppUser, JsonElement Profile) : IRequest<Result>;

internal sealed class UpdateApplicationUserHandler(IUsersRepository repo)
    : IRequestHandler<UpdateApplicationUserCommand, Result>
{
    public async Task<Result> Handle(UpdateApplicationUserCommand req, CancellationToken ct)
    {
        await repo.UpdateApplicationUserAsync(req.IdAppUser, req.Profile.GetRawText(), ct);
        return Result.Success();
    }
}

public sealed record ChangePasswordCommand(int IdAppUser, string CurrentPassword, string NewPassword) : IRequest<Result>;

internal sealed class ChangePasswordHandler(IUsersRepository repo)
    : IRequestHandler<ChangePasswordCommand, Result>
{
    public async Task<Result> Handle(ChangePasswordCommand req, CancellationToken ct)
    {
        await repo.ChangePasswordAsync(req.IdAppUser, req.CurrentPassword, req.NewPassword, ct);
        return Result.Success();
    }
}

public sealed record SetHelpVisibilityCommand(int IdAppUser, bool Visible) : IRequest<Result>;

internal sealed class SetHelpVisibilityHandler(IUsersRepository repo)
    : IRequestHandler<SetHelpVisibilityCommand, Result>
{
    public async Task<Result> Handle(SetHelpVisibilityCommand req, CancellationToken ct)
    {
        await repo.SetHelpVisibilityAsync(req.IdAppUser, req.Visible, ct);
        return Result.Success();
    }
}

// ── Context ────────────────────────────────────────────────────────────────

public sealed record SetContextDataCommand(int IdAppUser, JsonElement ContextData) : IRequest<Result>;

internal sealed class SetContextDataHandler(IUsersRepository repo)
    : IRequestHandler<SetContextDataCommand, Result>
{
    public async Task<Result> Handle(SetContextDataCommand req, CancellationToken ct)
    {
        await repo.SetContextDataAsync(req.IdAppUser, req.ContextData.GetRawText(), ct);
        return Result.Success();
    }
}

// ── Domain management ──────────────────────────────────────────────────────

public sealed record SetAgentDomainNameCommand(int IdWebsite, string DomainName) : IRequest<Result>;

internal sealed class SetAgentDomainNameHandler(IUsersRepository repo)
    : IRequestHandler<SetAgentDomainNameCommand, Result>
{
    public async Task<Result> Handle(SetAgentDomainNameCommand req, CancellationToken ct)
    {
        await repo.SetDomainNameAsync(req.IdWebsite, req.DomainName, ct);
        return Result.Success();
    }
}

// ── Feedback ───────────────────────────────────────────────────────────────

public sealed record SaveFeedbackCommand(int IdAppUser, string Product, int Rating, string? Comment) : IRequest<Result>;

internal sealed class SaveFeedbackHandler(IUsersRepository repo)
    : IRequestHandler<SaveFeedbackCommand, Result>
{
    public async Task<Result> Handle(SaveFeedbackCommand req, CancellationToken ct)
    {
        await repo.SaveFeedbackAsync(req.IdAppUser, req.Product, req.Rating, req.Comment, ct);
        return Result.Success();
    }
}

// ── Data link ─────────────────────────────────────────────────────────────

public sealed record CloseDataLinkModalCommand(int IdAppUser) : IRequest<Result>;

internal sealed class CloseDataLinkModalHandler(IUsersRepository repo)
    : IRequestHandler<CloseDataLinkModalCommand, Result>
{
    public async Task<Result> Handle(CloseDataLinkModalCommand req, CancellationToken ct)
    {
        await repo.CloseDataLinkModalAsync(req.IdAppUser, ct);
        return Result.Success();
    }
}

public sealed record SendDataLinkNotCompletedEmailCommand(int IdAppUser) : IRequest<Result>;

internal sealed class SendDataLinkNotCompletedEmailHandler(IUsersRepository repo)
    : IRequestHandler<SendDataLinkNotCompletedEmailCommand, Result>
{
    public async Task<Result> Handle(SendDataLinkNotCompletedEmailCommand req, CancellationToken ct)
    {
        await repo.SendDataLinkNotCompletedEmailAsync(req.IdAppUser, ct);
        return Result.Success();
    }
}

public sealed record ResendVerificationEmailCommand(int IdAppUser) : IRequest<Result>;

internal sealed class ResendVerificationEmailHandler(IUsersRepository repo)
    : IRequestHandler<ResendVerificationEmailCommand, Result>
{
    public async Task<Result> Handle(ResendVerificationEmailCommand req, CancellationToken ct)
    {
        await repo.ResendVerificationEmailAsync(req.IdAppUser, ct);
        return Result.Success();
    }
}

// ── SSO ────────────────────────────────────────────────────────────────────

public sealed record SendSsoLoginDataCommand(int IdAppUser, string Provider, string? TargetUrl) : IRequest<Result>;

internal sealed class SendSsoLoginDataHandler(IUsersRepository repo)
    : IRequestHandler<SendSsoLoginDataCommand, Result>
{
    public async Task<Result> Handle(SendSsoLoginDataCommand req, CancellationToken ct)
    {
        await repo.SendSsoLoginDataAsync(req.IdAppUser, req.Provider, req.TargetUrl, ct);
        return Result.Success();
    }
}

// ── Welcome cards ──────────────────────────────────────────────────────────

public sealed record SendWelcomeCardCommand(int IdUser) : IRequest<Result>;

internal sealed class SendWelcomeCardHandler(IUsersRepository repo)
    : IRequestHandler<SendWelcomeCardCommand, Result>
{
    public async Task<Result> Handle(SendWelcomeCardCommand req, CancellationToken ct)
    {
        await repo.SendWelcomeCardAsync(req.IdUser, ct);
        return Result.Success();
    }
}

// ── Messages ───────────────────────────────────────────────────────────────

public sealed record PushMessageCommand(int IdAppUser, int IdRecipient, string Message) : IRequest<Result>;

internal sealed class PushMessageHandler(IUsersRepository repo)
    : IRequestHandler<PushMessageCommand, Result>
{
    public async Task<Result> Handle(PushMessageCommand req, CancellationToken ct)
    {
        await repo.PushMessageAsync(req.IdAppUser, req.IdRecipient, req.Message, ct);
        return Result.Success();
    }
}

public sealed record PushLeadSmsMessageCommand(int IdAppUser, int IdLead, string Message) : IRequest<Result>;

internal sealed class PushLeadSmsMessageHandler(IUsersRepository repo)
    : IRequestHandler<PushLeadSmsMessageCommand, Result>
{
    public async Task<Result> Handle(PushLeadSmsMessageCommand req, CancellationToken ct)
    {
        await repo.PushLeadSmsMessageAsync(req.IdAppUser, req.IdLead, req.Message, ct);
        return Result.Success();
    }
}

// ── Admin ──────────────────────────────────────────────────────────────────

public sealed record CreateUserCommand(string FirstName, string LastName, string Email, string? Role) : IRequest<Result<int>>;

internal sealed class CreateUserHandler(IUsersRepository repo)
    : IRequestHandler<CreateUserCommand, Result<int>>
{
    public async Task<Result<int>> Handle(CreateUserCommand req, CancellationToken ct)
    {
        var id = await repo.CreateUserAsync(req.FirstName, req.LastName, req.Email, req.Role, ct);
        return Result<int>.Success(id);
    }
}

public sealed record DeleteUserCommand(int IdUser) : IRequest<Result>;

internal sealed class DeleteUserHandler(IUsersRepository repo)
    : IRequestHandler<DeleteUserCommand, Result>
{
    public async Task<Result> Handle(DeleteUserCommand req, CancellationToken ct)
    {
        await repo.DeleteUserAsync(req.IdUser, ct);
        return Result.Success();
    }
}

public sealed record UpdateBulkUserStatusCommand(int[] IdUsers, int Status) : IRequest<Result>;

internal sealed class UpdateBulkUserStatusHandler(IUsersRepository repo)
    : IRequestHandler<UpdateBulkUserStatusCommand, Result>
{
    public async Task<Result> Handle(UpdateBulkUserStatusCommand req, CancellationToken ct)
    {
        await repo.UpdateBulkUserStatusAsync(req.IdUsers, req.Status, ct);
        return Result.Success();
    }
}

// ── Password reset ─────────────────────────────────────────────────────────

public sealed record RequestPasswordResetCommand(string Email) : IRequest<Result>;

internal sealed class RequestPasswordResetHandler(IUsersRepository repo)
    : IRequestHandler<RequestPasswordResetCommand, Result>
{
    public async Task<Result> Handle(RequestPasswordResetCommand req, CancellationToken ct)
    {
        await repo.RequestPasswordResetAsync(req.Email, ct);
        return Result.Success();
    }
}

// ── Registration ───────────────────────────────────────────────────────────

public sealed record RegisterCityHomesUserCommand(JsonElement Registration) : IRequest<Result<int>>;

internal sealed class RegisterCityHomesUserHandler(IUsersRepository repo)
    : IRequestHandler<RegisterCityHomesUserCommand, Result<int>>
{
    public async Task<Result<int>> Handle(RegisterCityHomesUserCommand req, CancellationToken ct)
    {
        var id = await repo.RegisterCityHomesUserAsync(req.Registration.GetRawText(), ct);
        return Result<int>.Success(id);
    }
}

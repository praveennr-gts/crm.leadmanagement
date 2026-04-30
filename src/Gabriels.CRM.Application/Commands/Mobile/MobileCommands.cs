using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Results;
using MediatR;

namespace Gabriels.CRM.Application.Commands.Mobile;

public sealed record RegisterPushNotificationCommand(string DeviceToken, string Platform, int IdAppUser, int IdWebsite) : IRequest<Result>;

internal sealed class RegisterPushNotificationHandler(IMobileRepository repo) : IRequestHandler<RegisterPushNotificationCommand, Result>
{
    public async Task<Result> Handle(RegisterPushNotificationCommand req, CancellationToken ct)
    {
        await repo.RegisterAsync(req.DeviceToken, req.Platform, req.IdAppUser, req.IdWebsite, ct);
        return Result.Success();
    }
}

public sealed record UnregisterPushNotificationCommand(string DeviceToken, int IdAppUser) : IRequest<Result>;

internal sealed class UnregisterPushNotificationHandler(IMobileRepository repo) : IRequestHandler<UnregisterPushNotificationCommand, Result>
{
    public async Task<Result> Handle(UnregisterPushNotificationCommand req, CancellationToken ct)
    {
        await repo.UnregisterAsync(req.DeviceToken, req.IdAppUser, ct);
        return Result.Success();
    }
}

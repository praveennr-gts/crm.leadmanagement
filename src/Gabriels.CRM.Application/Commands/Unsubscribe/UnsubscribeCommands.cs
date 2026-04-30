using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Results;
using MediatR;

namespace Gabriels.CRM.Application.Commands.Unsubscribe;

public sealed record UnsubscribeCommand(string ValidationGuid) : IRequest<Result>;

internal sealed class UnsubscribeHandler(IUnsubscribeRepository repo) : IRequestHandler<UnsubscribeCommand, Result>
{
    public async Task<Result> Handle(UnsubscribeCommand req, CancellationToken ct)
    {
        await repo.UnsubscribeAsync(req.ValidationGuid, ct);
        return Result.Success();
    }
}

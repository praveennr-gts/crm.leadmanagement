using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Results;
using MediatR;

namespace Gabriels.CRM.Application.Commands.Notifications;

public sealed record AcknowledgeLeadRoutingCommand(int IdRouting, int IdAppUser) : IRequest<Result>;

public sealed record NotifyContactAgentCommand(int IdContact, string IdAgent, string? Message) : IRequest<Result>;

public sealed class NotifyContactAgentCommandHandler(INotificationRepository repository)
    : IRequestHandler<NotifyContactAgentCommand, Result>
{
    public async Task<Result> Handle(NotifyContactAgentCommand cmd, CancellationToken ct)
    {
        await repository.AddEmailNotificationAsync(cmd.IdContact, cmd.IdAgent, cmd.Message, ct);
        return Result.Success();
    }
}

public sealed class AcknowledgeLeadRoutingCommandHandler(INotificationRepository repository)
    : IRequestHandler<AcknowledgeLeadRoutingCommand, Result>
{
    public async Task<Result> Handle(AcknowledgeLeadRoutingCommand cmd, CancellationToken ct)
    {
        await repository.AcknowledgeLeadRoutingAsync(cmd.IdRouting, cmd.IdAppUser, ct);
        return Result.Success();
    }
}

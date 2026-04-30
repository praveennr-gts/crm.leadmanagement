using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Results;
using MediatR;

namespace Gabriels.CRM.Application.Commands.AgentWebsite;

public sealed record PublishAgentWebsiteCommand(int IdAppUser, int IdWebsite) : IRequest<Result>;

internal sealed class PublishAgentWebsiteHandler(IAgentWebsiteRepository repo) : IRequestHandler<PublishAgentWebsiteCommand, Result>
{
    public async Task<Result> Handle(PublishAgentWebsiteCommand req, CancellationToken ct)
    {
        await repo.PublishAsync(req.IdAppUser, req.IdWebsite, ct);
        return Result.Success();
    }
}

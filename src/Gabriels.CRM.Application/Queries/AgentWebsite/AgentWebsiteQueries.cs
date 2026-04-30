using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Results;
using MediatR;

namespace Gabriels.CRM.Application.Queries.AgentWebsite;

public sealed record IsAgentPublishButtonEnabledQuery(int IdAppUser, int IdWebsite) : IRequest<Result<bool>>;

internal sealed class IsAgentPublishButtonEnabledHandler(IAgentWebsiteRepository repo) : IRequestHandler<IsAgentPublishButtonEnabledQuery, Result<bool>>
{
    public async Task<Result<bool>> Handle(IsAgentPublishButtonEnabledQuery req, CancellationToken ct)
        => Result<bool>.Success(await repo.IsPublishButtonEnabledAsync(req.IdAppUser, req.IdWebsite, ct));
}

public sealed record IsAgentPurchaseButtonEnabledQuery(int IdAppUser, int IdWebsite) : IRequest<Result<bool>>;

internal sealed class IsAgentPurchaseButtonEnabledHandler(IAgentWebsiteRepository repo) : IRequestHandler<IsAgentPurchaseButtonEnabledQuery, Result<bool>>
{
    public async Task<Result<bool>> Handle(IsAgentPurchaseButtonEnabledQuery req, CancellationToken ct)
        => Result<bool>.Success(await repo.IsPurchaseButtonEnabledAsync(req.IdAppUser, req.IdWebsite, ct));
}

public sealed record GetAgentLastPublishDateQuery(int IdAppUser, int IdWebsite) : IRequest<Result<DateTime?>>;

internal sealed class GetAgentLastPublishDateHandler(IAgentWebsiteRepository repo) : IRequestHandler<GetAgentLastPublishDateQuery, Result<DateTime?>>
{
    public async Task<Result<DateTime?>> Handle(GetAgentLastPublishDateQuery req, CancellationToken ct)
        => Result<DateTime?>.Success(await repo.GetLastPublishDateAsync(req.IdAppUser, req.IdWebsite, ct));
}

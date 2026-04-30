using Gabriels.CRM.Domain.Entities.Utility;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Results;
using MediatR;

namespace Gabriels.CRM.Application.Queries.Utility;

public sealed record GetCampaignEmailByIdQuery(int IdCampaignEmail, int IdWebsite) : IRequest<Result<CampaignEmailPreview?>>;

internal sealed class GetCampaignEmailByIdHandler(IUtilityRepository repo) : IRequestHandler<GetCampaignEmailByIdQuery, Result<CampaignEmailPreview?>>
{
    public async Task<Result<CampaignEmailPreview?>> Handle(GetCampaignEmailByIdQuery req, CancellationToken ct)
        => Result<CampaignEmailPreview?>.Success(await repo.GetCampaignEmailByIdAsync(req.IdCampaignEmail, req.IdWebsite, ct));
}

public sealed record GetCampaignSocialCountsQuery(int IdCampaign, int IdWebsite) : IRequest<Result<SocialCounts?>>;

internal sealed class GetCampaignSocialCountsHandler(IUtilityRepository repo) : IRequestHandler<GetCampaignSocialCountsQuery, Result<SocialCounts?>>
{
    public async Task<Result<SocialCounts?>> Handle(GetCampaignSocialCountsQuery req, CancellationToken ct)
        => Result<SocialCounts?>.Success(await repo.GetCampaignSocialCountsAsync(req.IdCampaign, req.IdWebsite, ct));
}

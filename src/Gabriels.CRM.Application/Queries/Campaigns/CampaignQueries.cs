using Gabriels.CRM.Domain.Entities.Campaigns;
using Gabriels.CRM.Domain.Entities.Contacts;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Results;
using MediatR;

namespace Gabriels.CRM.Application.Queries.Campaigns;

public sealed record GetCampaignsQuery(string? Type, int IdWebsite) : IRequest<Result<IReadOnlyList<Campaign>>>;

public sealed class GetCampaignsQueryHandler(ICampaignRepository repository)
    : IRequestHandler<GetCampaignsQuery, Result<IReadOnlyList<Campaign>>>
{
    public async Task<Result<IReadOnlyList<Campaign>>> Handle(GetCampaignsQuery query, CancellationToken ct)
        => Result.Success(await repository.GetCampaignsAsync(query.Type, query.IdWebsite, ct));
}

public sealed record GetCampaignDetailQuery(int IdCampaign) : IRequest<Result<Campaign?>>;

public sealed class GetCampaignDetailQueryHandler(ICampaignRepository repository)
    : IRequestHandler<GetCampaignDetailQuery, Result<Campaign?>>
{
    public async Task<Result<Campaign?>> Handle(GetCampaignDetailQuery query, CancellationToken ct)
        => Result.Success(await repository.GetCampaignByIdAsync(query.IdCampaign, ct));
}

public sealed record GetCampaignEmailsQuery(int IdCampaign) : IRequest<Result<IReadOnlyList<CampaignEmail>>>;

public sealed class GetCampaignEmailsQueryHandler(ICampaignRepository repository)
    : IRequestHandler<GetCampaignEmailsQuery, Result<IReadOnlyList<CampaignEmail>>>
{
    public async Task<Result<IReadOnlyList<CampaignEmail>>> Handle(GetCampaignEmailsQuery query, CancellationToken ct)
        => Result.Success(await repository.GetCampaignEmailsAsync(query.IdCampaign, ct));
}

public sealed record GetCampaignContactsQuery(int IdCampaign) : IRequest<Result<IReadOnlyList<Contact>>>;

public sealed class GetCampaignContactsQueryHandler(ICampaignRepository repository)
    : IRequestHandler<GetCampaignContactsQuery, Result<IReadOnlyList<Contact>>>
{
    public async Task<Result<IReadOnlyList<Contact>>> Handle(GetCampaignContactsQuery query, CancellationToken ct)
        => Result.Success(await repository.GetCampaignContactsAsync(query.IdCampaign, ct));
}

public sealed record GetCampaignEmailLimitQuery(int IdWebsite) : IRequest<Result<int>>;

public sealed class GetCampaignEmailLimitQueryHandler(ICampaignRepository repository)
    : IRequestHandler<GetCampaignEmailLimitQuery, Result<int>>
{
    public async Task<Result<int>> Handle(GetCampaignEmailLimitQuery query, CancellationToken ct)
        => Result.Success(await repository.GetCampaignEmailCountSentTodayAsync(query.IdWebsite, ct));
}

public sealed record GetListingSearchTemplatesQuery(int IdWebsite) : IRequest<Result<IReadOnlyList<ListingSearchTemplate>>>;

public sealed class GetListingSearchTemplatesQueryHandler(ICampaignRepository repository)
    : IRequestHandler<GetListingSearchTemplatesQuery, Result<IReadOnlyList<ListingSearchTemplate>>>
{
    public async Task<Result<IReadOnlyList<ListingSearchTemplate>>> Handle(GetListingSearchTemplatesQuery query, CancellationToken ct)
        => Result.Success(await repository.GetListingSearchTemplatesAsync(query.IdWebsite, ct));
}

public sealed record GetListingSearchCampaignsByContactQuery(int IdContact) : IRequest<Result<IReadOnlyList<Campaign>>>;

public sealed class GetListingSearchCampaignsByContactQueryHandler(ICampaignRepository repository)
    : IRequestHandler<GetListingSearchCampaignsByContactQuery, Result<IReadOnlyList<Campaign>>>
{
    public async Task<Result<IReadOnlyList<Campaign>>> Handle(GetListingSearchCampaignsByContactQuery query, CancellationToken ct)
        => Result.Success(await repository.GetListingSearchCampaignsByContactAsync(query.IdContact, ct));
}

public sealed record GetMassEmailRecipientGroupsQuery(int IdWebsite) : IRequest<Result<IReadOnlyList<string>>>;

public sealed class GetMassEmailRecipientGroupsQueryHandler(ICampaignRepository repository)
    : IRequestHandler<GetMassEmailRecipientGroupsQuery, Result<IReadOnlyList<string>>>
{
    public async Task<Result<IReadOnlyList<string>>> Handle(GetMassEmailRecipientGroupsQuery query, CancellationToken ct)
        => Result.Success(await repository.GetMassEmailRecipientGroupsAsync(query.IdWebsite, ct));
}

public sealed record GetQueueDripEmailPendingQuery(int IdWebsite) : IRequest<Result<IReadOnlyList<DripCampaign>>>;

public sealed class GetQueueDripEmailPendingQueryHandler(ICampaignRepository repository)
    : IRequestHandler<GetQueueDripEmailPendingQuery, Result<IReadOnlyList<DripCampaign>>>
{
    public async Task<Result<IReadOnlyList<DripCampaign>>> Handle(GetQueueDripEmailPendingQuery query, CancellationToken ct)
        => Result.Success(await repository.GetPendingDripEmailsAsync(query.IdWebsite, ct));
}

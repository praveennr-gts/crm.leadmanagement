using Gabriels.CRM.Domain.Entities.Contacts;
using Gabriels.CRM.Domain.Entities.Leads;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Results;
using MediatR;

namespace Gabriels.CRM.Application.Queries.Stats;

public sealed record GetLatestLeadMessageQuery(int IdWebsite) : IRequest<Result<LatestLeadMessage?>>;

public sealed class GetLatestLeadMessageQueryHandler(IStatsRepository repository)
    : IRequestHandler<GetLatestLeadMessageQuery, Result<LatestLeadMessage?>>
{
    public async Task<Result<LatestLeadMessage?>> Handle(GetLatestLeadMessageQuery query, CancellationToken ct)
        => Result.Success(await repository.GetLatestLeadMessageAsync(query.IdWebsite, ct));
}

public sealed record GetLatestLeadCountQuery(int IdWebsite) : IRequest<Result<IReadOnlyList<LatestLeadCount>>>;

public sealed class GetLatestLeadCountQueryHandler(IStatsRepository repository)
    : IRequestHandler<GetLatestLeadCountQuery, Result<IReadOnlyList<LatestLeadCount>>>
{
    public async Task<Result<IReadOnlyList<LatestLeadCount>>> Handle(GetLatestLeadCountQuery query, CancellationToken ct)
        => Result.Success(await repository.GetLatestLeadCountAsync(query.IdWebsite, ct));
}

public sealed record GetContactStatusCountQuery(int IdWebsite) : IRequest<Result<IReadOnlyList<ContactStatus>>>;

public sealed class GetContactStatusCountQueryHandler(IStatsRepository repository)
    : IRequestHandler<GetContactStatusCountQuery, Result<IReadOnlyList<ContactStatus>>>
{
    public async Task<Result<IReadOnlyList<ContactStatus>>> Handle(GetContactStatusCountQuery query, CancellationToken ct)
        => Result.Success(await repository.GetContactStatusCountAsync(query.IdWebsite, ct));
}

public sealed record GetTagCountQuery(int IdWebsite) : IRequest<Result<IReadOnlyList<TagCount>>>;

public sealed class GetTagCountQueryHandler(IStatsRepository repository)
    : IRequestHandler<GetTagCountQuery, Result<IReadOnlyList<TagCount>>>
{
    public async Task<Result<IReadOnlyList<TagCount>>> Handle(GetTagCountQuery query, CancellationToken ct)
        => Result.Success(await repository.GetTagCountAsync(query.IdWebsite, ct));
}

public sealed record GetPredefinedTagValuesQuery(int IdWebsite) : IRequest<Result<IReadOnlyList<TagCount>>>;

public sealed class GetPredefinedTagValuesQueryHandler(IStatsRepository repository)
    : IRequestHandler<GetPredefinedTagValuesQuery, Result<IReadOnlyList<TagCount>>>
{
    public async Task<Result<IReadOnlyList<TagCount>>> Handle(GetPredefinedTagValuesQuery query, CancellationToken ct)
        => Result.Success(await repository.GetPredefinedTagValuesAsync(query.IdWebsite, ct));
}

public sealed record GetActivityTypesQuery(int IdWebsite) : IRequest<Result<IReadOnlyList<ActivityType>>>;

public sealed class GetActivityTypesQueryHandler(IStatsRepository repository)
    : IRequestHandler<GetActivityTypesQuery, Result<IReadOnlyList<ActivityType>>>
{
    public async Task<Result<IReadOnlyList<ActivityType>>> Handle(GetActivityTypesQuery query, CancellationToken ct)
        => Result.Success(await repository.GetActivityTypesAsync(query.IdWebsite, ct));
}

public sealed record GetAgentActivitySummaryQuery(int IdWebsite, DateOnly? From, DateOnly? To, string GroupBy) : IRequest<Result<IReadOnlyList<ActivitySummary>>>;

public sealed class GetAgentActivitySummaryQueryHandler(IStatsRepository repository)
    : IRequestHandler<GetAgentActivitySummaryQuery, Result<IReadOnlyList<ActivitySummary>>>
{
    public async Task<Result<IReadOnlyList<ActivitySummary>>> Handle(GetAgentActivitySummaryQuery query, CancellationToken ct)
        => Result.Success(await repository.GetAgentActivitySummaryAsync(query.IdWebsite, query.From, query.To, query.GroupBy, ct));
}

public sealed record GetActivityTickerCountsQuery(int IdWebsite) : IRequest<Result<IReadOnlyList<ActivityTicker>>>;

public sealed class GetActivityTickerCountsQueryHandler(IStatsRepository repository)
    : IRequestHandler<GetActivityTickerCountsQuery, Result<IReadOnlyList<ActivityTicker>>>
{
    public async Task<Result<IReadOnlyList<ActivityTicker>>> Handle(GetActivityTickerCountsQuery query, CancellationToken ct)
        => Result.Success(await repository.GetActivityTickerCountsAsync(query.IdWebsite, ct));
}

public sealed record GetMassEmailStatsQuery(int IdCampaign) : IRequest<Result<MassEmailStats?>>;

public sealed class GetMassEmailStatsQueryHandler(IStatsRepository repository)
    : IRequestHandler<GetMassEmailStatsQuery, Result<MassEmailStats?>>
{
    public async Task<Result<MassEmailStats?>> Handle(GetMassEmailStatsQuery query, CancellationToken ct)
        => Result.Success(await repository.GetMassEmailStatsAsync(query.IdCampaign, ct));
}

public sealed record GetMassEmailClickThroughStatsQuery(int IdCampaign) : IRequest<Result<IReadOnlyList<MassEmailClickStats>>>;

public sealed class GetMassEmailClickThroughStatsQueryHandler(IStatsRepository repository)
    : IRequestHandler<GetMassEmailClickThroughStatsQuery, Result<IReadOnlyList<MassEmailClickStats>>>
{
    public async Task<Result<IReadOnlyList<MassEmailClickStats>>> Handle(GetMassEmailClickThroughStatsQuery query, CancellationToken ct)
        => Result.Success(await repository.GetMassEmailClickThroughStatsAsync(query.IdCampaign, ct));
}

public sealed record GetMassEmailContactStatsQuery(int IdCampaign) : IRequest<Result<IReadOnlyList<MassEmailContactStats>>>;

public sealed class GetMassEmailContactStatsQueryHandler(IStatsRepository repository)
    : IRequestHandler<GetMassEmailContactStatsQuery, Result<IReadOnlyList<MassEmailContactStats>>>
{
    public async Task<Result<IReadOnlyList<MassEmailContactStats>>> Handle(GetMassEmailContactStatsQuery query, CancellationToken ct)
        => Result.Success(await repository.GetMassEmailContactStatsAsync(query.IdCampaign, ct));
}

public sealed record GetLaunchAllStatusQuery(int IdWebsite) : IRequest<Result<IReadOnlyList<Gabriels.CRM.Domain.Entities.Leads.LaunchStatus>>>;

public sealed class GetLaunchAllStatusQueryHandler(IStatsRepository repository)
    : IRequestHandler<GetLaunchAllStatusQuery, Result<IReadOnlyList<Gabriels.CRM.Domain.Entities.Leads.LaunchStatus>>>
{
    public async Task<Result<IReadOnlyList<Gabriels.CRM.Domain.Entities.Leads.LaunchStatus>>> Handle(GetLaunchAllStatusQuery query, CancellationToken ct)
        => Result.Success(await repository.GetLaunchAllStatusAsync(query.IdWebsite, ct));
}

public sealed record GetLaunchStatusByIdQuery(int IdStatus) : IRequest<Result<Gabriels.CRM.Domain.Entities.Leads.LaunchStatus?>>;

public sealed class GetLaunchStatusByIdQueryHandler(IStatsRepository repository)
    : IRequestHandler<GetLaunchStatusByIdQuery, Result<Gabriels.CRM.Domain.Entities.Leads.LaunchStatus?>>
{
    public async Task<Result<Gabriels.CRM.Domain.Entities.Leads.LaunchStatus?>> Handle(GetLaunchStatusByIdQuery query, CancellationToken ct)
        => Result.Success(await repository.GetLaunchStatusByIdAsync(query.IdStatus, ct));
}

public sealed record GetAeProjectConfigQuery(int IdWebsite) : IRequest<Result<AeProjectConfig?>>;

public sealed class GetAeProjectConfigQueryHandler(IStatsRepository repository)
    : IRequestHandler<GetAeProjectConfigQuery, Result<AeProjectConfig?>>
{
    public async Task<Result<AeProjectConfig?>> Handle(GetAeProjectConfigQuery query, CancellationToken ct)
        => Result.Success(await repository.GetAeProjectConfigAsync(query.IdWebsite, ct));
}

public sealed record GetLocationSuggestQuery(string Term, int IdWebsite) : IRequest<Result<IReadOnlyList<LocationSuggestItem>>>;

public sealed class GetLocationSuggestQueryHandler(IStatsRepository repository)
    : IRequestHandler<GetLocationSuggestQuery, Result<IReadOnlyList<LocationSuggestItem>>>
{
    public async Task<Result<IReadOnlyList<LocationSuggestItem>>> Handle(GetLocationSuggestQuery query, CancellationToken ct)
        => Result.Success(await repository.GetLocationSuggestAsync(query.Term, query.IdWebsite, ct));
}

public sealed record GetRegionsByNameWithCountQuery(string? Term, int IdWebsite) : IRequest<Result<IReadOnlyList<RegionWithCount>>>;

public sealed class GetRegionsByNameWithCountQueryHandler(IStatsRepository repository)
    : IRequestHandler<GetRegionsByNameWithCountQuery, Result<IReadOnlyList<RegionWithCount>>>
{
    public async Task<Result<IReadOnlyList<RegionWithCount>>> Handle(GetRegionsByNameWithCountQuery query, CancellationToken ct)
        => Result.Success(await repository.GetRegionsByNameWithCountAsync(query.Term, query.IdWebsite, ct));
}


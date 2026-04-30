using Gabriels.CRM.Application.Behaviors;
using Gabriels.CRM.Domain.Entities.Account;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Results;
using MediatR;

namespace Gabriels.CRM.Application.Queries.Broker;

// â”€â”€ Get offices â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

public sealed record GetBrokerOfficesQuery(int IdWebsite)
    : IRequest<Result<IReadOnlyList<BrokerOffice>>>, ICacheable
{
    public string CacheKey => $"broker-offices:{IdWebsite}";
    public TimeSpan CacheDuration => TimeSpan.FromMinutes(10);
    public TimeSpan? LocalCacheDuration => TimeSpan.FromMinutes(2);
    public IReadOnlyList<string> Tags => [$"broker-offices:{IdWebsite}"];
}

public sealed class GetBrokerOfficesQueryHandler(IBrokerMiscRepository repository)
    : IRequestHandler<GetBrokerOfficesQuery, Result<IReadOnlyList<BrokerOffice>>>
{
    public async Task<Result<IReadOnlyList<BrokerOffice>>> Handle(GetBrokerOfficesQuery query, CancellationToken ct)
    {
        var offices = await repository.GetOfficesAsync(query.IdWebsite, ct);
        return Result.Success(offices);
    }
}

// â”€â”€ Get announcements â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

public sealed record GetBrokerAnnouncementsQuery(int IdWebsite)
    : IRequest<Result<IReadOnlyList<BrokerAnnouncement>>>, ICacheable
{
    public string CacheKey => $"broker-announcements:{IdWebsite}";
    public TimeSpan CacheDuration => TimeSpan.FromMinutes(5);
    public TimeSpan? LocalCacheDuration => TimeSpan.FromMinutes(1);
    public IReadOnlyList<string> Tags => [$"broker-announcements:{IdWebsite}"];
}

public sealed class GetBrokerAnnouncementsQueryHandler(IBrokerMiscRepository repository)
    : IRequestHandler<GetBrokerAnnouncementsQuery, Result<IReadOnlyList<BrokerAnnouncement>>>
{
    public async Task<Result<IReadOnlyList<BrokerAnnouncement>>> Handle(GetBrokerAnnouncementsQuery query, CancellationToken ct)
    {
        var announcements = await repository.GetAnnouncementsAsync(query.IdWebsite, ct);
        return Result.Success(announcements);
    }
}

// â”€â”€ Get documents â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

public sealed record GetBrokerDocumentsQuery(int IdWebsite)
    : IRequest<Result<IReadOnlyList<BrokerDocument>>>, ICacheable
{
    public string CacheKey => $"broker-documents:{IdWebsite}";
    public TimeSpan CacheDuration => TimeSpan.FromMinutes(15);
    public TimeSpan? LocalCacheDuration => TimeSpan.FromMinutes(3);
    public IReadOnlyList<string> Tags => [$"broker-documents:{IdWebsite}"];
}

public sealed class GetBrokerDocumentsQueryHandler(IBrokerMiscRepository repository)
    : IRequestHandler<GetBrokerDocumentsQuery, Result<IReadOnlyList<BrokerDocument>>>
{
    public async Task<Result<IReadOnlyList<BrokerDocument>>> Handle(GetBrokerDocumentsQuery query, CancellationToken ct)
    {
        var documents = await repository.GetDocumentsAsync(query.IdWebsite, ct);
        return Result.Success(documents);
    }
}


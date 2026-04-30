using Gabriels.CRM.Application.Behaviors;
using Gabriels.CRM.Domain.Entities.Dashboard;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Results;
using MediatR;

namespace Gabriels.CRM.Application.Queries.MarketingAutomation;

public sealed record GetMkAutomationSettingsQuery(int IdAppUser)
    : IRequest<Result<MarketingAutomationSettings?>>, ICacheable
{
    public TimeSpan CacheDuration => TimeSpan.FromMinutes(10);
    public TimeSpan? LocalCacheDuration => null;
    public IReadOnlyList<string> Tags => [$"mk-automation:{IdAppUser}"];
}

public sealed class GetMkAutomationSettingsQueryHandler(IMarketingAutomationRepository repository)
    : IRequestHandler<GetMkAutomationSettingsQuery, Result<MarketingAutomationSettings?>>
{
    public async Task<Result<MarketingAutomationSettings?>> Handle(GetMkAutomationSettingsQuery query, CancellationToken ct)
    {
        var settings = await repository.GetSettingsAsync(query.IdAppUser, ct);
        return Result.Success(settings);
    }
}

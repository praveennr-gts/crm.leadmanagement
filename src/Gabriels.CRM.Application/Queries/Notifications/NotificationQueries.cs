using Gabriels.CRM.Application.Behaviors;
using Gabriels.CRM.Domain.Entities.Notifications;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Results;
using MediatR;

namespace Gabriels.CRM.Application.Queries.Notifications;

public sealed record GetLeadRoutingNotificationsQuery(int IdAppUser)
    : IRequest<Result<IReadOnlyList<LeadRoutingNotification>>>, ICacheable
{
    public TimeSpan CacheDuration => TimeSpan.FromMinutes(2);
    public TimeSpan? LocalCacheDuration => null;
    public IReadOnlyList<string> Tags => [$"notifications:{IdAppUser}"];
}

public sealed class GetLeadRoutingNotificationsQueryHandler(INotificationRepository repository)
    : IRequestHandler<GetLeadRoutingNotificationsQuery, Result<IReadOnlyList<LeadRoutingNotification>>>
{
    public async Task<Result<IReadOnlyList<LeadRoutingNotification>>> Handle(
        GetLeadRoutingNotificationsQuery query, CancellationToken ct)
    {
        var notifications = await repository.GetLeadRoutingNotificationsAsync(query.IdAppUser, ct);
        return Result.Success(notifications);
    }
}

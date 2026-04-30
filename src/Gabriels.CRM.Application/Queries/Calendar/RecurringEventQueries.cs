using Gabriels.CRM.Application.Behaviors;
using Gabriels.CRM.Domain.Entities.Calendar;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Results;
using MediatR;

namespace Gabriels.CRM.Application.Queries.Calendar;

public sealed record GetRecurringEventByIdQuery(int IdRecurringEvent)
    : IRequest<Result<RecurringEvent?>>, ICacheable
{
    public TimeSpan CacheDuration => TimeSpan.FromMinutes(10);
    public TimeSpan? LocalCacheDuration => TimeSpan.FromMinutes(2);
    public IReadOnlyList<string> Tags => [$"recurring-event:{IdRecurringEvent}"];
}

public sealed class GetRecurringEventByIdQueryHandler(ICalendarRepository repository)
    : IRequestHandler<GetRecurringEventByIdQuery, Result<RecurringEvent?>>
{
    public async Task<Result<RecurringEvent?>> Handle(GetRecurringEventByIdQuery query, CancellationToken ct)
    {
        var ev = await repository.GetRecurringEventByIdAsync(query.IdRecurringEvent, ct);
        return Result.Success(ev);
    }
}

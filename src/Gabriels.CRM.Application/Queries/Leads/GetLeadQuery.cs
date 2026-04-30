using Gabriels.CRM.Application.Behaviors;
using Gabriels.CRM.Domain.Entities.Leads;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Exceptions;
using Gabriels.CRM.Shared.Results;
using MediatR;

namespace Gabriels.CRM.Application.Queries.Leads;

public sealed record GetLeadQuery(int IdLead) : IRequest<Result<Lead>>, ICacheable
{
    public TimeSpan CacheDuration => TimeSpan.FromMinutes(5);
    public TimeSpan? LocalCacheDuration => TimeSpan.FromMinutes(1);
    public IReadOnlyList<string> Tags => [$"lead:{IdLead}", "leads"];
}

public sealed class GetLeadQueryHandler(ILeadRepository repository)
    : IRequestHandler<GetLeadQuery, Result<Lead>>
{
    public async Task<Result<Lead>> Handle(GetLeadQuery query, CancellationToken ct)
    {
        var lead = await repository.GetByIdAsync(query.IdLead, ct)
            ?? throw new NotFoundException(nameof(Lead), query.IdLead);

        return Result.Success(lead);
    }
}

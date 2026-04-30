using Gabriels.CRM.Domain.Entities.Account;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Results;
using MediatR;

namespace Gabriels.CRM.Application.Queries.Broker;

// ── Get MLS without selected offices ──────────────────────────────────────

public sealed record GetMlsWithoutSelectedOfficesQuery(int IdWebsite)
    : IRequest<Result<IReadOnlyList<MlsBoard>>>;

public sealed class GetMlsWithoutSelectedOfficesQueryHandler(IBrokerMlsRepository repository)
    : IRequestHandler<GetMlsWithoutSelectedOfficesQuery, Result<IReadOnlyList<MlsBoard>>>
{
    public async Task<Result<IReadOnlyList<MlsBoard>>> Handle(GetMlsWithoutSelectedOfficesQuery query, CancellationToken ct)
    {
        var boards = await repository.GetMlsWithoutSelectedOfficesAsync(query.IdWebsite, ct);
        return Result.Success(boards);
    }
}

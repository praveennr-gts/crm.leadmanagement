using Gabriels.CRM.Domain.Entities.PrintOrders;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Results;
using MediatR;

namespace Gabriels.CRM.Application.Queries.PrintOrders;

public sealed record GetPrintOrdersQuery(int IdWebsite) : IRequest<Result<IReadOnlyList<PrintOrder>>>;

internal sealed class GetPrintOrdersHandler(IPrintOrdersRepository repo) : IRequestHandler<GetPrintOrdersQuery, Result<IReadOnlyList<PrintOrder>>>
{
    public async Task<Result<IReadOnlyList<PrintOrder>>> Handle(GetPrintOrdersQuery req, CancellationToken ct)
        => Result<IReadOnlyList<PrintOrder>>.Success(await repo.GetOrdersAsync(req.IdWebsite, ct));
}

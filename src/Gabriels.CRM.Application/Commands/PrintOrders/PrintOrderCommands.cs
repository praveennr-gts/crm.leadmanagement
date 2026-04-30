using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Results;
using MediatR;

namespace Gabriels.CRM.Application.Commands.PrintOrders;

public sealed record UpdatePrintOrderStatusCommand(int IdOrder, int Status) : IRequest<Result>;

internal sealed class UpdatePrintOrderStatusHandler(IPrintOrdersRepository repo) : IRequestHandler<UpdatePrintOrderStatusCommand, Result>
{
    public async Task<Result> Handle(UpdatePrintOrderStatusCommand req, CancellationToken ct)
    {
        await repo.UpdateStatusAsync(req.IdOrder, req.Status, ct);
        return Result.Success();
    }
}

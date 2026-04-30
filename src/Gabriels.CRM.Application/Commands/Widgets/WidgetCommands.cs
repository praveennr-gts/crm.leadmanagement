using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Results;
using MediatR;
using System.Text.Json;

namespace Gabriels.CRM.Application.Commands.Widgets;

public sealed record UpdateCustomWidgetCommand(int IdWidget, int IdWebsite, JsonElement Widget) : IRequest<Result>;

internal sealed class UpdateCustomWidgetHandler(IWidgetsRepository repo) : IRequestHandler<UpdateCustomWidgetCommand, Result>
{
    public async Task<Result> Handle(UpdateCustomWidgetCommand req, CancellationToken ct)
    {
        await repo.UpdateAsync(req.IdWidget, req.IdWebsite, req.Widget.GetRawText(), ct);
        return Result.Success();
    }
}

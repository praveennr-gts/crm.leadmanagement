using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Results;
using MediatR;

namespace Gabriels.CRM.Application.Commands.AgentWebsite;

public sealed record SetColorSetCommand(string ColorSet, int IdAppUser, int IdWebsite) : IRequest<Result>;

internal sealed class SetColorSetHandler(IStyleManagementRepository repo) : IRequestHandler<SetColorSetCommand, Result>
{
    public async Task<Result> Handle(SetColorSetCommand req, CancellationToken ct)
    {
        await repo.SetColorSetAsync(req.ColorSet, req.IdAppUser, req.IdWebsite, ct);
        return Result.Success();
    }
}

public sealed record SetFontsCommand(string? PrimaryFont, string? SecondaryFont, int IdAppUser, int IdWebsite) : IRequest<Result>;

internal sealed class SetFontsHandler(IStyleManagementRepository repo) : IRequestHandler<SetFontsCommand, Result>
{
    public async Task<Result> Handle(SetFontsCommand req, CancellationToken ct)
    {
        await repo.SetFontsAsync(req.PrimaryFont, req.SecondaryFont, req.IdAppUser, req.IdWebsite, ct);
        return Result.Success();
    }
}

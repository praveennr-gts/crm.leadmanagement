using Gabriels.CRM.Application.Behaviors;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Exceptions;
using Gabriels.CRM.Shared.Results;
using MediatR;

namespace Gabriels.CRM.Application.Commands.Leads;

public sealed record DeleteLeadCommand(int IdLead) : IRequest<Result>, ICacheInvalidator
{
    public IReadOnlyList<string> InvalidationTags => [$"lead:{IdLead}", "leads"];
}

public sealed class DeleteLeadCommandHandler(ILeadRepository repository)
    : IRequestHandler<DeleteLeadCommand, Result>
{
    public async Task<Result> Handle(DeleteLeadCommand cmd, CancellationToken ct)
    {
        var existing = await repository.GetByIdAsync(cmd.IdLead, ct)
            ?? throw new NotFoundException(nameof(Domain.Entities.Leads.Lead), cmd.IdLead);

        await repository.DeleteAsync(existing.IdLead, ct);
        return Result.Success();
    }
}

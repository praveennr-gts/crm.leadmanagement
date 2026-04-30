using Gabriels.CRM.Application.Behaviors;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Exceptions;
using Gabriels.CRM.Shared.Results;
using MediatR;

namespace Gabriels.CRM.Application.Commands.Contacts;

public sealed record DeleteContactCommand(int IdContact) : IRequest<Result>, ITransactional, ICacheInvalidator
{
    public IReadOnlyList<string> InvalidationTags => [$"contact:{IdContact}", "contacts"];
}

public sealed class DeleteContactCommandHandler(IContactRepository repository)
    : IRequestHandler<DeleteContactCommand, Result>
{
    public async Task<Result> Handle(DeleteContactCommand cmd, CancellationToken ct)
    {
        var contact = await repository.GetByIdAsync(cmd.IdContact, ct)
            ?? throw new NotFoundException(nameof(Domain.Entities.Contacts.Contact), cmd.IdContact);

        await repository.DeleteAsync(contact.IdContact, ct);
        return Result.Success();
    }
}

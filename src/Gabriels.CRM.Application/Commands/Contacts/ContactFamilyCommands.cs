using Gabriels.CRM.Application.Behaviors;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Results;
using MediatR;

namespace Gabriels.CRM.Application.Commands.Contacts;

public sealed record ConvertFamilyMemberToContactCommand(
    int IdContactFamilyMember,
    int IdContact,
    string FirstName,
    string LastName,
    string Email,
    int[] ContactTypeIds)
    : IRequest<Result>, ITransactional, ICacheInvalidator
{
    public IReadOnlyList<string> InvalidationTags => [$"contact:{IdContact}:family", "contacts"];
}

public sealed class ConvertFamilyMemberToContactCommandHandler(IContactRepository repository)
    : IRequestHandler<ConvertFamilyMemberToContactCommand, Result>
{
    public async Task<Result> Handle(ConvertFamilyMemberToContactCommand cmd, CancellationToken ct)
    {
        await repository.ConvertFamilyMemberToContactAsync(
            cmd.IdContactFamilyMember, cmd.IdContact,
            cmd.FirstName, cmd.LastName, cmd.Email, cmd.ContactTypeIds, ct);
        return Result.Success();
    }
}

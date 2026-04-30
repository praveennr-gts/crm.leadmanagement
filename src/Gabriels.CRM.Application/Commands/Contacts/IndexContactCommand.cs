using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Exceptions;
using Gabriels.CRM.Shared.Results;
using MediatR;

namespace Gabriels.CRM.Application.Commands.Contacts;

/// <summary>
/// Replaces contactsBL.IndexByIdContactAsync() — called by the Monitor worker.
/// Fetches contact from SQL and indexes it into Elasticsearch.
/// </summary>
public sealed record IndexContactCommand(int IdContact) : IRequest<Result>;

public sealed class IndexContactCommandHandler(
    IContactRepository contactRepository,
    IElasticSearchRepository<Domain.Entities.Contacts.Contact> esRepository)
    : IRequestHandler<IndexContactCommand, Result>
{
    public async Task<Result> Handle(IndexContactCommand cmd, CancellationToken ct)
    {
        var contact = await contactRepository.GetByIdAsync(cmd.IdContact, ct)
            ?? throw new NotFoundException(nameof(Domain.Entities.Contacts.Contact), cmd.IdContact);

        await esRepository.IndexAsync(contact, id: contact.IdContact.ToString(), ct: ct);
        return Result.Success();
    }
}

/// <summary>Replaces contactsBL.UpdatePartialByIdContactAsync().</summary>
public sealed record UpdateContactIndexCommand(int IdContact) : IRequest<Result>;

public sealed class UpdateContactIndexCommandHandler(
    IContactRepository contactRepository,
    IElasticSearchRepository<Domain.Entities.Contacts.Contact> esRepository)
    : IRequestHandler<UpdateContactIndexCommand, Result>
{
    public async Task<Result> Handle(UpdateContactIndexCommand cmd, CancellationToken ct)
    {
        var contact = await contactRepository.GetByIdAsync(cmd.IdContact, ct)
            ?? throw new NotFoundException(nameof(Domain.Entities.Contacts.Contact), cmd.IdContact);

        await esRepository.UpdatePartialAsync(contact.IdContact.ToString(), contact, upsert: true, ct: ct);
        return Result.Success();
    }
}

/// <summary>Replaces contactsBL.DeleteContactAsync() from ES index.</summary>
public sealed record DeleteContactIndexCommand(int IdContact) : IRequest<Result>;

public sealed class DeleteContactIndexCommandHandler(
    IElasticSearchRepository<Domain.Entities.Contacts.Contact> esRepository)
    : IRequestHandler<DeleteContactIndexCommand, Result>
{
    public async Task<Result> Handle(DeleteContactIndexCommand cmd, CancellationToken ct)
    {
        await esRepository.DeleteAsync(cmd.IdContact.ToString(), ct);
        return Result.Success();
    }
}

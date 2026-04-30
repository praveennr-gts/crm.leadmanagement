using Gabriels.CRM.Application.Behaviors;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Results;
using MediatR;

namespace Gabriels.CRM.Application.Commands.Contacts;

/// <summary>Replaces ContactsBL.CreateContactAsync() — wraps in MediatR command.</summary>
public sealed record CreateContactCommand : IRequest<Result<int>>, ITransactional, ICacheInvalidator
{
    public IReadOnlyList<string> InvalidationTags => ["contacts"];
    public int IdWebsite { get; init; }
    public int IdContext { get; init; }
    public required string FirstName { get; init; }
    public required string LastName { get; init; }
    public string? Email { get; init; }
    public string? Phone { get; init; }
    public string? MobilePhone { get; init; }
    public string? Address { get; init; }
    public string? City { get; init; }
    public string? State { get; init; }
    public string? Zip { get; init; }
    public int? IdAgent { get; init; }
    public string? Source { get; init; }
    public string? Status { get; init; }
    public string? Type { get; init; }
}

public sealed class CreateContactCommandHandler(IContactRepository repository)
    : IRequestHandler<CreateContactCommand, Result<int>>
{
    public async Task<Result<int>> Handle(CreateContactCommand cmd, CancellationToken ct)
    {
        var contact = new Domain.Entities.Contacts.Contact
        {
            IdWebsite = cmd.IdWebsite,
            IdContext = cmd.IdContext,
            FirstName = cmd.FirstName,
            LastName = cmd.LastName,
            Email = cmd.Email,
            Phone = cmd.Phone,
            MobilePhone = cmd.MobilePhone,
            Address = cmd.Address,
            City = cmd.City,
            State = cmd.State,
            Zip = cmd.Zip,
            IdAgent = cmd.IdAgent,
            Source = cmd.Source,
            Status = cmd.Status,
            Type = cmd.Type,
            CreatedAt = DateTime.UtcNow
        };

        var id = await repository.CreateAsync(contact, ct);
        return Result.Success(id);
    }
}

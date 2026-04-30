using Gabriels.CRM.Application.Behaviors;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Exceptions;
using Gabriels.CRM.Shared.Results;
using MediatR;

namespace Gabriels.CRM.Application.Commands.Contacts;

public sealed record UpdateContactCommand : IRequest<Result>, ICacheInvalidator
{
    public int IdContact { get; init; }
    public IReadOnlyList<string> InvalidationTags => [$"contact:{IdContact}", "contacts"];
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
    public string? Status { get; init; }
    public string? Type { get; init; }
    public string? Notes { get; init; }
}

public sealed class UpdateContactCommandHandler(IContactRepository repository)
    : IRequestHandler<UpdateContactCommand, Result>
{
    public async Task<Result> Handle(UpdateContactCommand cmd, CancellationToken ct)
    {
        var existing = await repository.GetByIdAsync(cmd.IdContact, ct)
            ?? throw new NotFoundException(nameof(Domain.Entities.Contacts.Contact), cmd.IdContact);

        var updated = new Domain.Entities.Contacts.Contact
        {
            IdContact = existing.IdContact,
            IdWebsite = existing.IdWebsite,
            IdContext = existing.IdContext,
            FirstName = cmd.FirstName,
            LastName = cmd.LastName,
            Email = cmd.Email,
            Phone = cmd.Phone,
            MobilePhone = cmd.MobilePhone,
            Address = cmd.Address,
            City = cmd.City,
            State = cmd.State,
            Zip = cmd.Zip,
            Country = existing.Country,
            IdAgent = cmd.IdAgent,
            Source = existing.Source,
            Status = cmd.Status,
            Type = cmd.Type,
            Notes = cmd.Notes,
            IsDeleted = existing.IsDeleted,
            CreatedAt = existing.CreatedAt,
            UpdatedAt = DateTime.UtcNow,
            Emails = existing.Emails,
            Phones = existing.Phones,
            CustomFields = existing.CustomFields
        };

        await repository.UpdateAsync(updated, ct);
        return Result.Success();
    }
}

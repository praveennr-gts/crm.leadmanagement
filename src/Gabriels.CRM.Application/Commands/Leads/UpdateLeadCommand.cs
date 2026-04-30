using Gabriels.CRM.Application.Behaviors;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Exceptions;
using Gabriels.CRM.Shared.Results;
using MediatR;

namespace Gabriels.CRM.Application.Commands.Leads;

public sealed record UpdateLeadCommand : IRequest<Result>, ICacheInvalidator
{
    public int IdLead { get; init; }
    public IReadOnlyList<string> InvalidationTags => [$"lead:{IdLead}", "leads"];
    public int? IdContact { get; init; }
    public int? IdAgent { get; init; }
    public string? Status { get; init; }
    public string? Type { get; init; }
    public string? Notes { get; init; }
    public decimal? Budget { get; init; }
    public string? PropertyType { get; init; }
    public string? SearchArea { get; init; }
}

public sealed class UpdateLeadCommandHandler(ILeadRepository repository)
    : IRequestHandler<UpdateLeadCommand, Result>
{
    public async Task<Result> Handle(UpdateLeadCommand cmd, CancellationToken ct)
    {
        var existing = await repository.GetByIdAsync(cmd.IdLead, ct)
            ?? throw new NotFoundException(nameof(Domain.Entities.Leads.Lead), cmd.IdLead);

        var updated = new Domain.Entities.Leads.Lead
        {
            IdLead = existing.IdLead,
            IdWebsite = existing.IdWebsite,
            IdContext = existing.IdContext,
            IdContact = cmd.IdContact,
            IdAgent = cmd.IdAgent,
            FirstName = existing.FirstName,
            LastName = existing.LastName,
            Email = existing.Email,
            Phone = existing.Phone,
            Source = existing.Source,
            Status = cmd.Status,
            Type = cmd.Type,
            Notes = cmd.Notes,
            Budget = cmd.Budget,
            PropertyType = cmd.PropertyType,
            SearchArea = cmd.SearchArea,
            IsDeleted = existing.IsDeleted,
            CreatedAt = existing.CreatedAt,
            UpdatedAt = DateTime.UtcNow,
            CustomFields = existing.CustomFields
        };

        await repository.UpdateAsync(updated, ct);
        return Result.Success();
    }
}

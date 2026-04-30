using Gabriels.CRM.Application.Behaviors;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Results;
using MediatR;

namespace Gabriels.CRM.Application.Commands.Leads;

public sealed record CreateLeadCommand : IRequest<Result<int>>, ICacheInvalidator
{
    public IReadOnlyList<string> InvalidationTags => ["leads"];
    public int IdWebsite { get; init; }
    public int IdContext { get; init; }
    public int? IdContact { get; init; }
    public int? IdAgent { get; init; }
    public required string FirstName { get; init; }
    public required string LastName { get; init; }
    public string? Email { get; init; }
    public string? Phone { get; init; }
    public string? Source { get; init; }
    public string? Status { get; init; }
    public string? Type { get; init; }
    public string? Notes { get; init; }
    public decimal? Budget { get; init; }
    public string? PropertyType { get; init; }
    public string? SearchArea { get; init; }
}

public sealed class CreateLeadCommandHandler(ILeadRepository repository)
    : IRequestHandler<CreateLeadCommand, Result<int>>
{
    public async Task<Result<int>> Handle(CreateLeadCommand cmd, CancellationToken ct)
    {
        var lead = new Domain.Entities.Leads.Lead
        {
            IdWebsite = cmd.IdWebsite,
            IdContext = cmd.IdContext,
            IdContact = cmd.IdContact,
            IdAgent = cmd.IdAgent,
            FirstName = cmd.FirstName,
            LastName = cmd.LastName,
            Email = cmd.Email,
            Phone = cmd.Phone,
            Source = cmd.Source,
            Status = cmd.Status,
            Type = cmd.Type,
            Notes = cmd.Notes,
            Budget = cmd.Budget,
            PropertyType = cmd.PropertyType,
            SearchArea = cmd.SearchArea,
            CreatedAt = DateTime.UtcNow
        };

        var id = await repository.CreateAsync(lead, ct);
        return Result.Success(id);
    }
}

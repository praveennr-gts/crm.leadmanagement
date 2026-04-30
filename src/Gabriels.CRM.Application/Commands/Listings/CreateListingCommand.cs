using Gabriels.CRM.Application.Behaviors;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Results;
using MediatR;

namespace Gabriels.CRM.Application.Commands.Listings;

public sealed record CreateListingCommand : IRequest<Result<int>>, ICacheInvalidator
{
    public IReadOnlyList<string> InvalidationTags => ["listings"];
    public int IdWebsite { get; init; }
    public required string MlsNumber { get; init; }
    public string? Address { get; init; }
    public string? City { get; init; }
    public string? State { get; init; }
    public string? Zip { get; init; }
    public decimal? ListPrice { get; init; }
    public int? Bedrooms { get; init; }
    public decimal? Bathrooms { get; init; }
    public int? SqFt { get; init; }
    public string? PropertyType { get; init; }
    public string? Status { get; init; }
    public string? Channel { get; init; }
    public int? IdAgent { get; init; }
    public DateTime? ListDate { get; init; }
}

public sealed class CreateListingCommandHandler(IListingRepository repository)
    : IRequestHandler<CreateListingCommand, Result<int>>
{
    public async Task<Result<int>> Handle(CreateListingCommand cmd, CancellationToken ct)
    {
        var listing = new Domain.Entities.Listings.Listing
        {
            IdWebsite = cmd.IdWebsite,
            MlsNumber = cmd.MlsNumber,
            Address = cmd.Address,
            City = cmd.City,
            State = cmd.State,
            Zip = cmd.Zip,
            ListPrice = cmd.ListPrice,
            Bedrooms = cmd.Bedrooms,
            Bathrooms = cmd.Bathrooms,
            SqFt = cmd.SqFt,
            PropertyType = cmd.PropertyType,
            Status = cmd.Status,
            Channel = cmd.Channel,
            IdAgent = cmd.IdAgent,
            ListDate = cmd.ListDate,
            CreatedAt = DateTime.UtcNow
        };

        var id = await repository.CreateAsync(listing, ct);
        return Result.Success(id);
    }
}

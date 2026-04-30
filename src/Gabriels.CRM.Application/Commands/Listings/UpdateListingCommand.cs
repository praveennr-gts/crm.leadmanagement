using Gabriels.CRM.Application.Behaviors;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Exceptions;
using Gabriels.CRM.Shared.Results;
using MediatR;

namespace Gabriels.CRM.Application.Commands.Listings;

public sealed record UpdateListingCommand : IRequest<Result>, ICacheInvalidator
{
    public int IdListing { get; init; }
    public IReadOnlyList<string> InvalidationTags => [$"listing:{IdListing}", "listings"];
    public decimal? ListPrice { get; init; }
    public decimal? SoldPrice { get; init; }
    public string? Status { get; init; }
    public string? Channel { get; init; }
    public int? IdAgent { get; init; }
    public DateTime? SoldDate { get; init; }
}

public sealed class UpdateListingCommandHandler(IListingRepository repository)
    : IRequestHandler<UpdateListingCommand, Result>
{
    public async Task<Result> Handle(UpdateListingCommand cmd, CancellationToken ct)
    {
        var existing = await repository.GetByIdAsync(cmd.IdListing, ct)
            ?? throw new NotFoundException(nameof(Domain.Entities.Listings.Listing), cmd.IdListing);

        var updated = new Domain.Entities.Listings.Listing
        {
            IdListing = existing.IdListing,
            IdWebsite = existing.IdWebsite,
            MlsNumber = existing.MlsNumber,
            Address = existing.Address,
            City = existing.City,
            State = existing.State,
            Zip = existing.Zip,
            ListPrice = cmd.ListPrice,
            SoldPrice = cmd.SoldPrice,
            Bedrooms = existing.Bedrooms,
            Bathrooms = existing.Bathrooms,
            SqFt = existing.SqFt,
            LotSize = existing.LotSize,
            Acreage = existing.Acreage,
            PropertyType = existing.PropertyType,
            Status = cmd.Status,
            Channel = cmd.Channel,
            IdAgent = cmd.IdAgent,
            ListDate = existing.ListDate,
            SoldDate = cmd.SoldDate,
            CreatedAt = existing.CreatedAt,
            UpdatedAt = DateTime.UtcNow,
            ImageUrls = existing.ImageUrls
        };

        await repository.UpdateAsync(updated, ct);
        return Result.Success();
    }
}

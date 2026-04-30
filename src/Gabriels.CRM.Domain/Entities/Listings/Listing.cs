namespace Gabriels.CRM.Domain.Entities.Listings;

public sealed class Listing
{
    public int IdListing { get; init; }
    public int IdWebsite { get; init; }
    public string MlsNumber { get; init; } = string.Empty;
    public string? Address { get; init; }
    public string? City { get; init; }
    public string? State { get; init; }
    public string? Zip { get; init; }
    public decimal? ListPrice { get; init; }
    public decimal? SoldPrice { get; init; }
    public int? Bedrooms { get; init; }
    public decimal? Bathrooms { get; init; }
    public int? SqFt { get; init; }
    public decimal? LotSize { get; init; }
    public decimal? Acreage { get; init; }
    public string? PropertyType { get; init; }
    public string? Status { get; init; }
    public string? Channel { get; init; }
    public int? IdAgent { get; init; }
    public DateTime? ListDate { get; init; }
    public DateTime? SoldDate { get; init; }
    public DateTime CreatedAt { get; init; }
    public DateTime? UpdatedAt { get; init; }
    public IReadOnlyList<string> ImageUrls { get; init; } = [];
}

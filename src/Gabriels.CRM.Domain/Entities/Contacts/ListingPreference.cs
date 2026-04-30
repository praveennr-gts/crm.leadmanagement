namespace Gabriels.CRM.Domain.Entities.Contacts;

public class ListingPreference
{
    public string IdListing { get; set; } = string.Empty;
    public string Address1 { get; set; } = string.Empty;
    public string? Address2 { get; set; }
    public string Country { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string Zip { get; set; } = string.Empty;
    public int? Bedrooms { get; set; }
    public int? Bathrooms { get; set; }
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
    public int IdListingPreference { get; set; }
    public bool Active { get; set; }
    public string Action { get; set; } = string.Empty;
    public decimal CityRegionId { get; set; }
}

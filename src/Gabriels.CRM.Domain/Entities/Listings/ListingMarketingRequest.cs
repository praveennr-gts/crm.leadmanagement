namespace Gabriels.CRM.Domain.Entities.Listings;

public class ListingMarketingRequest
{
    public int IdListingMarketingRequest { get; set; }
    public string IdListing { get; set; } = string.Empty;
    public string? MarketingRequestData { get; set; }
    public string DateCreated { get; set; } = string.Empty;
    public int CreatedBy { get; set; }
    public int Designer { get; set; }
    public string? Comments { get; set; }
    public int ProcessStatus { get; set; }
}

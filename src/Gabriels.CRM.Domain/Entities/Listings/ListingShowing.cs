namespace Gabriels.CRM.Domain.Entities.Listings;

public class ListingShowing
{
    public string IdListingAgent { get; set; } = string.Empty;
    public int IdShowingType { get; set; }
    public int IdShowing { get; set; }
    public string IdListing { get; set; } = string.Empty;
    public string StartDate { get; set; } = string.Empty;
    public string EndDate { get; set; } = string.Empty;
    public double? UnixStartDate { get; set; }
    public double? UnixEndDate { get; set; }
    public string? Buyer { get; set; }
    public int IdShowingStatusOption { get; set; }
    public string? Note { get; set; }
    public int IdContactShowingAgent { get; set; }
    public string? ShowingAgentName { get; set; }
    public string? ShowingAgentEmail { get; set; }
    public string? ShowingAgentPhone { get; set; }
    public string? ShowingAgentCompany { get; set; }
    public string? ListingTitle { get; set; }
}

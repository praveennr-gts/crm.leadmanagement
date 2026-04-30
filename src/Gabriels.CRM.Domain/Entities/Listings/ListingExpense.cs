namespace Gabriels.CRM.Domain.Entities.Listings;

public class ListingExpense
{
    public string Category { get; set; } = string.Empty;
    public double Amount { get; set; }
    public string Date { get; set; } = string.Empty;
    public string? Comments { get; set; }
    public string IdListing { get; set; } = string.Empty;
    public string? Attachments { get; set; }
    public int IdListingExpense { get; set; }
}

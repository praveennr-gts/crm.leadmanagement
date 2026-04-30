namespace Gabriels.CRM.Domain.Entities.Listings.ListingsES;

public class ListingData
{
    public int IdAccountGroup { get; set; }
    public int IdAccount { get; set; }
    public string IdListing { get; set; } = string.Empty;
    public string? SearchLastUpdate { get; set; }
    public string? CommentsLong { get; set; }
    public string? CommentsShort { get; set; }
}

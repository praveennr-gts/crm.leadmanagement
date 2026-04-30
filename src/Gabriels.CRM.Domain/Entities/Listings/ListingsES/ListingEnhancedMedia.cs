namespace Gabriels.CRM.Domain.Entities.Listings.ListingsES;

public class ListingEnhancedMedia
{
    public int IdAccountGroup { get; set; }
    public int IdAccount { get; set; }
    public string IdListing { get; set; } = string.Empty;
    public string Path { get; set; } = string.Empty;
    public int? OrderNo { get; set; }
    public string? Caption { get; set; }
    public int? Type { get; set; }
    public int UploaderAppUserId { get; set; }
    public string? UploaderAppUserName { get; set; }
    public string? Title { get; set; }
    public DateTime? UploadedDate { get; set; }
}

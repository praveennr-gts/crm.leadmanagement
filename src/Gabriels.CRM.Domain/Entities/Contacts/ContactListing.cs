namespace Gabriels.CRM.Domain.Entities.Contacts;

public class ContactListing
{
    public string Action { get; set; } = string.Empty;
    public string IdListing { get; set; } = string.Empty;
    public string ListingAddress { get; set; } = string.Empty;
    public string Address1 { get; set; } = string.Empty;
    public string? Address2 { get; set; }
    public string City { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public string Zip { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public int IdEntryType { get; set; }
    public string Channel { get; set; } = string.Empty;
}

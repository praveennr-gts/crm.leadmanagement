namespace Gabriels.CRM.Domain.Entities.Listings;

public class ListingInstruction
{
    public string IdListing { get; set; } = string.Empty;
    public string? IfActive { get; set; }
    public string? IfVacant { get; set; }
    public string? ShowingInstruct { get; set; }
    public string? EntryInstruct { get; set; }
    public string? InstructDetails { get; set; }
    public string? Note { get; set; }
}

namespace Gabriels.CRM.Domain.Entities.Listings;

public class SavedSearch
{
    public string Channel { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public bool IsSaved { get; set; }
    public bool IsAlert { get; set; }
    public string? SeoURL { get; set; }
    public string DateCreated { get; set; } = string.Empty;
    public string? SearchLocation { get; set; }
    public string DisplayTitle { get; set; } = string.Empty;
}

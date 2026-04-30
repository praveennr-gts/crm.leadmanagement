namespace Gabriels.CRM.Domain.Entities.Listings;

public class RecordData
{
    public string Channel { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string PropertyType { get; set; } = string.Empty;
    public string? PropertyThumbnail { get; set; }
    public double Price { get; set; }
    public string? Bedrooms { get; set; }
    public string? Baths { get; set; }
    public string? AgentName { get; set; }
    public string? AdvertiserName { get; set; }
}

namespace Gabriels.CRM.Domain.Entities.Contacts;

public class ActivityType
{
    public bool EnableStats { get; set; }
    public string Description { get; set; } = string.Empty;
    public int Type { get; set; }
    public int IdCategory { get; set; }
    public string CategoryName { get; set; } = string.Empty;
}

namespace Gabriels.CRM.Domain.Entities.Contacts;

public class ActivityQuestion
{
    public int IdActivityTypeQuestion { get; set; }
    public string Question { get; set; } = string.Empty;
    public int ActivityType { get; set; }
    public bool Enabled { get; set; }
}

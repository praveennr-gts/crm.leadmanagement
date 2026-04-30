namespace Gabriels.CRM.Domain.Entities.Dashboard;

public class MarketingAutomationSettings
{
    public int IdAppUser { get; set; }
    public bool Enabled { get; set; }
    public string? SettingsJson { get; set; }
    public DateTime? UpdatedAt { get; set; }
}

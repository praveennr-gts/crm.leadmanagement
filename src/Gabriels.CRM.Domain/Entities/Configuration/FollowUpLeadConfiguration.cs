namespace Gabriels.CRM.Domain.Entities.Configuration;

public class FollowUpLeadConfiguration
{
    public int IdWebsite { get; set; }
    public string Rules { get; set; } = string.Empty;
    public TimeSpan DailyRunTime { get; set; }
    public TimeSpan WeeklyRunTime { get; set; }
    public TimeSpan MonthlyRunTime { get; set; }
    public string Configuration { get; set; } = string.Empty;
}

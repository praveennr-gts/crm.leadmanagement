namespace Gabriels.CRM.Domain.Entities.Contacts;

public class WidgetsStats
{
    public int NewLeadsCount { get; set; }
    public string LatestNews { get; set; } = string.Empty;
    public int NewInquiriesCount { get; set; }
    public int NewExclusiveListingsCount { get; set; }
    public int UpcomingEventsCount { get; set; }
    public int SalesCount { get; set; }
}

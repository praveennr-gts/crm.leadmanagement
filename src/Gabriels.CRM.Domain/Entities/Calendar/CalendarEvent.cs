namespace Gabriels.CRM.Domain.Entities.Calendar;

public sealed class CalendarEvent
{
    public int IdCalendarEvent { get; init; }
    public int IdLead { get; init; }
    public int IdAppUser { get; init; }
    public string CreatedBy { get; init; } = string.Empty;
    public string LeadName { get; init; } = string.Empty;
    public int IdContact { get; init; }
    public int IdEventType { get; init; }
    public string Title { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public string IdAgent { get; init; } = string.Empty;
    public string AgentName { get; init; } = string.Empty;
    public DateTime DateCreated { get; init; }
    public DateTime StartDate { get; init; }
    public DateTime EndDate { get; init; }
    public bool IsPrivate { get; init; }
    public bool IsAllDay { get; init; }
    public int IdEventStatus { get; init; }
    public bool AllowUpdate { get; init; }
    public int IdRecurringEvent { get; init; }
    public string ListingTitle { get; init; } = string.Empty;
    public string IdListing { get; init; } = string.Empty;
}

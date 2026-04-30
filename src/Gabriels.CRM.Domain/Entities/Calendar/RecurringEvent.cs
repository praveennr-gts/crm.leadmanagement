namespace Gabriels.CRM.Domain.Entities.Calendar;

public sealed class RecurringEvent
{
    public int IdRecurringEvent { get; init; }
    public int IdEventType { get; init; }
    public string IdAgent { get; init; } = string.Empty;
    public string AgentName { get; init; } = string.Empty;
    public string Title { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public bool IsPrivate { get; init; }
    public bool IsAllDay { get; init; }
    public bool IsRepeating { get; init; }
    public int IdLead { get; init; }
    public string LeadName { get; init; } = string.Empty;
    public string RepeatDays { get; init; } = string.Empty;
    public string RepeatType { get; init; } = string.Empty;
    public DateTime DateCreated { get; init; }
    public DateTime StartDate { get; init; }
    public DateTime EndDate { get; init; }
    public string StartTime { get; init; } = string.Empty;
    public string EndTime { get; init; } = string.Empty;
    public bool AllowUpdate { get; init; }
}

namespace Gabriels.CRM.Domain.Entities.Sync;

/// <summary>
/// CRM calendar events ready to be pushed to an external provider (Exchange or Google).
/// Returned by usp_Utility_ProcessExchangeCalendarEvent.
/// IdEventStatus: &gt; 0 = active, &lt; 0 = deleted (legacy convention from EWS sync).
/// </summary>
public sealed class SyncCalendarEvent
{
    public int IdCalendarEvent { get; init; }
    public string Title { get; init; } = string.Empty;
    public string? Description { get; init; }
    public string IdAgent { get; init; } = string.Empty;
    public DateTime StartDate { get; init; }
    public DateTime EndDate { get; init; }
    public bool IsAllDay { get; init; }
    public bool IsPrivate { get; init; }
    public int IdEventStatus { get; init; }
    public string? ExternalSyncId { get; init; }
    public DateTime DateModified { get; init; }
}

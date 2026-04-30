namespace Gabriels.CRM.Domain.Entities.Calendar;

public sealed class RsvpEvent
{
    public int IdRSVPEvent { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public DateTime DateCreated { get; init; }
    public DateTime StartDate { get; init; }
    public DateTime EndDate { get; init; }
    public bool IsAllDay { get; init; }
    public int ParticipantLimit { get; init; }
    public string IsConfirmed { get; init; } = string.Empty;
    public int ConfirmedParticipantCount { get; init; }
}

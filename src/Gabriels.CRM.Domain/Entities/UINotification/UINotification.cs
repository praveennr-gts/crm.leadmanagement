namespace Gabriels.CRM.Domain.Entities.UINotification;

public class UINotification
{
    public int IdUINotificationType { get; set; }
    public string UINotificationName { get; set; } = string.Empty;
    public string UINotificationData { get; set; } = string.Empty;
    public bool IsDefaultNotification { get; set; }
    public int Status { get; set; }
    public DateTime DateAdded { get; set; }
    public DateTime DateUpdated { get; set; }
    public bool AllowRead { get; set; }
    public bool AllowRemove { get; set; }
}

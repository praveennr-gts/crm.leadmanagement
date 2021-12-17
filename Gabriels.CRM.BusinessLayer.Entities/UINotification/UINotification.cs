using System;

namespace Gabriels.CRM.BusinessLayer.Entities.UINotifications
{
	public class UINotification
	{
        public int IdUINotificationType { get; set; }
        public string UINotificationName { get; set; }
        public string UINotificationData { get; set; }
        public bool IsDefaultNotification { get; set; }
        public int Status { get; set; }
        public DateTime DateAdded { get; set; }
        public DateTime DateUpdated { get; set; }
        public bool AllowRead { get; set; }
        public bool AllowRemove { get; set; }
    }
}

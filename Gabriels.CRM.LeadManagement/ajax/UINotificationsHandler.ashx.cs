using Gabriels.CRM.BusinessLayer.UINotifications;
using Gabriels.CRM.LeadManagement;
using System;
using System.Threading.Tasks;
using System.Web.SessionState;

namespace LeadManagement.ajax
{
	/// <summary>
	/// Summary description for UINotificationsHandler
	/// </summary>
	public class UINotificationsHandler : AjaxHandler, IReadOnlySessionState
	{
		private const string ViewAll = "ViewAll";
		private const string UpdateStatus = "UpdateStatus";

		public IUINotificationBL UINotificationBL { get; set; }

		public override async Task<ProcessActionResult> GetActionResult(string action)
		{
			switch (action)
			{
				case ViewAll:
					{
						var updateNewToUnread = ActionParameters.GetBoolOrNull("clickedIcon") ?? false;
						var notifications = await UINotificationBL.GetUINotificationsAsync(updateNewToUnread);

						return new ProcessActionResult
						{
							Status = true,
							Data = new { notifications }
						};
					}

				case UpdateStatus:
					{
						var status = Enum.GetName(typeof(UINotificationStatus), ActionParameters.GetInt("status"));
						if (status != null)
						{
							var updated = await UINotificationBL.UpdateUINotificationStatusAsync(ActionParameters.GetInt("idUINotificationType"), ActionParameters.GetInt("status"));
							return new ProcessActionResult
							{
								Status = updated,
								Message = updated ? "Notification status updated" : "Error updating notification status",
								Data = null
							};
						}
						else
						{
							return new ProcessActionResult
							{
								Status = false,
								Message = "Invalid Status",
								Data = null
							};
						}
					}

				default:
					{
						throw new Exception($"Action implementation is missing for {action}.");
					}
			}
		}
	}
}
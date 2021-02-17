using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.LeadManagement;
using System;
using System.Net;
using System.Threading.Tasks;
using System.Web;
using System.Web.SessionState;

namespace LeadManagement.ajax
{
	/// <summary>
	/// Summary description for NotificationsHandler
	/// </summary>
	public class NotificationsHandler : AjaxHandler, IReadOnlySessionState
	{
		private const string ViewAllNotifications = "ViewAllNotifications";
		private const string AcknowledgeLeadRouting = "AcknowledgeLeadRouting";

		/// <inheritdoc />
#pragma warning disable 1998
		public override async Task<ProcessActionResult> GetActionResult(string action)
#pragma warning restore 1998
		{
			switch (action)
			{
				case ViewAllNotifications:
				{
					if (!AuthorizationManager.IsUserAuthorized(PermissionKey.RouteLead))
					{
						HandleError((int) HttpStatusCode.InternalServerError, "Not supported");
						break;
					}

					var notification = NotificationController.GetLeadRoutingList();
					return new ProcessActionResult
					{
						Status = notification.Status,
						Message = string.Empty,
						Data = new {notification}
					};
				}

				case AcknowledgeLeadRouting:
				{
					if (!AuthorizationManager.IsUserAuthorized(PermissionKey.RouteLead))
					{
						HandleError((int) HttpStatusCode.InternalServerError, "Not supported");
						break;
					}

					var idLead = NotificationController.AcknowledgeLeadRouting(
						ActionParameters.GetString("verificationcode"));
					var result = idLead > -1;

					return new ProcessActionResult
					{
						Status = result,
						Message = result ? string.Empty : "Error Acknowledging LeadRouting",
						Data = new {IdLead = idLead}
					};
				}

				default:
				{
					throw new Exception($"Action implementation is missing for {action}.");
				}
			}

			if (!HttpContext.Current.Response.IsClientConnected)
			{
				return new ProcessActionResult
				{
					Status = false,
					Message = "Error Processing Notifications - Client is not connected."
				};
			}

			return new ProcessActionResult
			{
				Status = false,
				Message = "Error Processing Notifications."
			};
		}
	}
}
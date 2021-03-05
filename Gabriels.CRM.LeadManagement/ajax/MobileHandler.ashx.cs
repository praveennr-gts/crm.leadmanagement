using Gabriels.CRM.LeadManagement;
using System;
using System.Threading.Tasks;
using System.Web.SessionState;

namespace LeadManagement.ajax
{
	/// <summary>
	/// Summary description for MobileHandler
	/// </summary>
	public class MobileHandler : AjaxHandler, IReadOnlySessionState
	{
		private const string RegisterPushNotification = "RegisterPushNotification";
		private const string UnRegisterPushNotification = "UnRegisterPushNotification";

		/// <inheritdoc />
#pragma warning disable 1998
		public override async Task<ProcessActionResult> GetActionResult(string action)
#pragma warning restore 1998
		{
			var currentUser = AuthenticationManager.CurrentUser;

			switch (action)
			{
				case RegisterPushNotification:
				{
					return LeadManagementHelper.RegisterPushNotification(currentUser, ActionParameters);
				}

				case UnRegisterPushNotification:
				{
					return LeadManagementHelper.UnRegisterPushNotification(currentUser, ActionParameters);
				}

				default:
				{
					throw new Exception($"Action implementation is missing for {action}.");
				}
			}
		}
	}
}
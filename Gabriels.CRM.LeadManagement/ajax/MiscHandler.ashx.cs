using Gabriels.CRM.LeadManagement;
using System;
using System.Net;
using System.Threading.Tasks;
using System.Web;
using System.Web.SessionState;

namespace LeadManagement.ajax
{
	/// <summary>
	/// Summary description for MiscHandler
	/// </summary>
	public class MiscHandler : AjaxHandler, IReadOnlySessionState
	{
		private const string GetAccounts = "GetAccounts";

#pragma warning disable 1998
		public override async Task<ProcessActionResult> GetActionResult(string action)
#pragma warning restore 1998
		{
			switch (action)
			{
				case GetAccounts:
				{
					try
					{
						var hostName = ActionParameters.GetString("hostname");
						var accounts = LeadManagementHelper.GetActiveAccountGroups(hostName);
						return new ProcessActionResult
						{
							Status = true,
							Data = new {accounts = accounts.ToArray()}
						};
					}
					catch (Exception)
					{
						HandleError((int) HttpStatusCode.InternalServerError, "Error Getting Account");
						break;
					}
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
					Message = "Error Processing Misc - Client is not connected."
				};
			}

			return new ProcessActionResult
			{
				Status = false,
				Message = "Error Processing Misc."
			};
		}
	}
}
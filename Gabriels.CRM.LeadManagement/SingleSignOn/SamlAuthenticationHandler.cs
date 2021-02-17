using LeadManagement.ajax;
using System;
using System.Net;
using System.Threading.Tasks;
using System.Web;
using System.Web.SessionState;

namespace Gabriels.CRM.LeadManagement.SingleSignOn
{
	/// <summary>
	/// Summary description for SamlAuthentication Handler
	/// </summary>
	public class SamlAuthenticationHandler : AjaxHandler, IReadOnlySessionState
	{

		private const string Login = "login";

#pragma warning disable 1998
		public override async Task<ProcessActionResult> GetActionResult(string action)
#pragma warning restore 1998
		{
			switch (action)
			{
				case Login:
					{
						if (ActionParameters.GetInt("IdCustomWidgetTemplate") == 0)
						{
							HandleError((int)HttpStatusCode.InternalServerError, "Invalid parameters");
							break;
						}

						var widget = CustomWidgetController.GetCustomWidgetByIdWidgetTemplate(
							ActionParameters.GetInt("IdCustomWidgetTemplate"));

						return new ProcessActionResult
						{
							Status = widget != null,
							Data = new { widget }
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
					Message = "Error Processing SAML2 Authentication - Client is not connected."
				};
			}

			return new ProcessActionResult
			{
				Status = false,
				Message = "Error Processing SAML2 Authentication."
			};
		}
	}
}
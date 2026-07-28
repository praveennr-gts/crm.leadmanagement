using Gabriels.CRM.BusinessLayer.BrokerWebsite;
using LeadManagement.ajax;
using System;
using System.Threading.Tasks;
using System.Web.SessionState;

namespace Gabriels.CRM.LeadManagement.ajax.broker
{
    /// <summary>
    /// Summary description for BrokerWebsiteNavigationHandler
    /// </summary>
    public class BrokerWebsiteNavigationHandler :AjaxHandler, IReadOnlySessionState
    {
        private const string GetNavigation = "getNavigation";
        private const string SaveNavigation = "saveNavigation";

        public IBrokerWebsiteNavigationBL BrokerWebsiteNavigationBL { get; set; }

        public override async Task<ProcessActionResult> GetActionResult(string action)
        {
            switch (action)
			{
				case GetNavigation:
				{
					var currentPages = await BrokerWebsiteNavigationBL.GetNavigationAsync();

					return new ProcessActionResult
					{
						Status = !string.IsNullOrWhiteSpace(currentPages),
						Data = !string.IsNullOrWhiteSpace(currentPages)
							? new { currentPages }
							: null,
						Message = !string.IsNullOrWhiteSpace(currentPages)
							? string.Empty
							: "The navigation retrieval, with its current pages, was not successful. Please try again or contact support."
					};
				}

				case SaveNavigation:
				{
					var currentPages = ActionParameters.GetString("currentPages");
					if (string.IsNullOrWhiteSpace(currentPages))
					{
						return new ProcessActionResult()
						{
							Status = false,
							Message =
								"The currentPages object provided is not valid. Please try again or contact support."
						};
					}

					var response = await BrokerWebsiteNavigationBL.SaveNavigationAsync(currentPages);
					return new ProcessActionResult
					{
						Status = response,
						Message = response
							? string.Empty
							: "The currentPages provided couldn't be save correctly. Please try again or contact support."
					};
				}

				default:
				{
					throw new Exception($"Action implementation is missing for {action}.");
				}
			}
        }
    }
}
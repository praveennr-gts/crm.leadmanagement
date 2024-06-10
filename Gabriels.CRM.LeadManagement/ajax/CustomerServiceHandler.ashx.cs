using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.LeadManagement;
using Gabriels.CRM.BusinessLayer.EnvironmentVariables;
using System;
using System.Threading.Tasks;
using Gabriels.CRM.Common.Logging;

namespace LeadManagement.ajax
{
	public class CustomerServiceHandler : AjaxHandler
	{
		public IEnvironmentVariablesBL EnvironmentVariablesBL { get; set; }
		public IApplicationUserProvider ApplicationUserProvider { get; set; }

		private const string GetCustomerServiceReportUrl = "GetCustomerServiceReportUrl";

		public override async Task<ProcessActionResult> GetActionResult(string action)
		{

			var user = ApplicationUserProvider.GetApplicationUser();

			switch (action)
			{
				case GetCustomerServiceReportUrl:
				{
					if (!user.Configuration.Current.ContainsKey("enableCustomerServiceReport") ||
						!Convert.ToBoolean(user.Configuration.Current["enableCustomerServiceReport"]))
					{
						throw new AuthorizationException();
					}

					return new ProcessActionResult
					{
						Status = true,
						Data = new
						{
							customerServiceReportUrl =
								await EnvironmentVariablesBL.GetEnvironmentVariableAsync("CustomerServiceReportUrl")
						}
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
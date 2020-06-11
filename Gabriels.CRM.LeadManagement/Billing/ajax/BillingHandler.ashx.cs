using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.LeadManagement;
using LeadManagement.ajax;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.SessionState;

namespace LeadManagement.Billing.ajax
{
	/// <summary>
	/// Summary description for BillingHandler
	/// </summary>
	public class BillingHandler : AjaxHandler, IReadOnlySessionState
	{
		/// <inheritdoc />
		public override async Task<ProcessActionResult> GetActionResult(string action)
		{
			try
			{
				var items = (List<BillingItem>) new JavaScriptSerializer().Deserialize(
					HttpContext.Current.Request["params"], typeof(List<BillingItem>));

				if (!HttpContext.Current.Response.IsClientConnected)
				{
					return new ProcessActionResult
					{
						Status = false,
						Message = "Error Processing Billing - Client is not connected."
					};
				}
				else
				{
					return new ProcessActionResult()
					{
						Status = BillingController.AppendBillingItems(items)
					};
				}
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException("Error Processing Billing", ex));
				return new ProcessActionResult
				{
					Status = false,
					Message = "Error Processing Billing."
				};
			}
		}
	}
}
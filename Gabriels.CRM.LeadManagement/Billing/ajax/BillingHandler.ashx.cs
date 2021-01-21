using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.SessionState;
using Gabriels.CRM.BusinessLayer.Billings;
using Gabriels.CRM.BusinessLayer.Contacts;
using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.LeadManagement;
using LeadManagement.ajax;

namespace LeadManagement.Billing.ajax
{
	/// <summary>
	/// Summary description for BillingHandler
	/// </summary>
	public class BillingHandler : AjaxHandler, IReadOnlySessionState
	{
		public IBillingBL BillingBL { get; set; }
		public IContactsBL ContactsBL { get; set; }


		/// <inheritdoc />
		public override async Task<ProcessActionResult> GetActionResult(string action)
		{
			try
			{
				var items = (List<Gabriels.CRM.BusinessLayer.Entities.Billings.Billing>) new JavaScriptSerializer().Deserialize(
					HttpContext.Current.Request["params"], typeof(List<Gabriels.CRM.BusinessLayer.Entities.Billings.Billing>));

				int idLead = 0;
				var lastItems = items.LastOrDefault();
				if (lastItems != null)
				{
					idLead = lastItems.IdLead;
				}

				var lead = await ContactsBL.GetContactByIdLeadAsync(idLead);
				
				if (!HttpContext.Current.Response.IsClientConnected)
				{
					return new ProcessActionResult
					{
						Status = false,
						Message = "Error Processing Billing - Client is not connected."
					};
				}

				return new ProcessActionResult()
				{
					Status = await BillingBL.SetCustomerBillingAsync(lead.IdContact, items)
				};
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
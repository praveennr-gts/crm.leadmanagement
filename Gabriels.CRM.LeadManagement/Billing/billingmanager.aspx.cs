using System;
using System.Web.UI;
using Gabriels.CRM.BusinessLayer.Billings;
using Gabriels.CRM.BusinessLayer.Contacts;
using Gabriels.CRM.Common.Utilities;

namespace Gabriels.CRM.LeadManagement.Billing
{
	public class BillingManager : BaseAjaxPage
	{
		protected string CustomerName { get; set; }
		protected int IdLead { get; set; }
		protected string JsBillingItems { get; set; }

		public IContactsBL ContactsBL { get; set; }
		public IBillingBL BillingBL { get; set; }

		protected void Page_Load(object sender, EventArgs e)
		{
			RegisterAsyncTask(new PageAsyncTask(async cancellationToken =>
			{
				IdLead = Convert.ToInt32(Request.QueryString["id"]);
				var lead = await ContactsBL.GetContactByIdLeadAsync(IdLead);
				if (lead != null)
				{
					CustomerName = StringFormatters.JoinStrings(new[]
					{
						lead.FirstName, lead.LastName
					});
					var billingTerms = await BillingBL.GetCustomerBillingAsync(lead.IdContact);

					JsBillingItems = LeadManagementHelper.Serialize(billingTerms);
					JsBillingItems = JsBillingItems.Trim();
				}
				else
				{
					//redirect - the lead is invalid...
				}
			}));
		}
	}
}
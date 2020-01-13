using Gabriels.CRM.BusinessLayer.Contacts;
using Gabriels.CRM.Common.Utilities;
using Gabriels.CRM.LeadManagement;
using System;
using System.Web.UI;

namespace LeadManagement.Billing
{
	public partial class BillingManager : BaseAjaxPage
	{
		protected string CustomerName { get; set; }
		protected int IdLead { get; set; }
		protected string JsBillingItems { get; set; }

		public IContactsBL ContactsBL { get; set; }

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
					var billingTerms = BillingController.GetBillingTerms(IdLead);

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
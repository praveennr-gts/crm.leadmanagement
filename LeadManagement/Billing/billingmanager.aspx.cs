using System;
using System.Collections.Generic;
using System.Web.UI;
using Gabriels.CRM.BusinessLayer.Contacts;
using Gabriels.CRM.Common.Utilities;
using Gabriels.CRM.LeadManagement;


namespace LeadManagement.Billing
{
	public partial class BillingManager : BaseAjaxPage
	{
		protected string CustomerName { get; set; }
		protected int IdLead { get; set; }
		protected string JSBillingItems { get; set; }

		public IContactsBL ContactsBL { get; set; }

		protected void Page_Load(object sender, EventArgs e)
		{
			RegisterAsyncTask(new PageAsyncTask(async cancellationToken =>
				{
					IdLead = Convert.ToInt32(Request.QueryString["id"]);
					var lead = await ContactsBL.GetContactByIdLeadAsync(IdLead);
					if (lead != null)
					{
						CustomerName = StringFormatters.JoinStrings(new[] { lead.FirstName, lead.LastName });
						List<BillingItem> billingTerms = BillingController.GetBillingTerms(IdLead);

						JSBillingItems = LeadManagementHelper.Serialize(billingTerms);
						JSBillingItems = JSBillingItems.Trim();


					}
					else
					{
						//redirect - the lead is invalid...
					}
				}));

		}
	}
}
using System;
using System.Collections.Generic;
using Gabriels.CRM.LeadManagement;


namespace LeadManagement.Billing
{
    public partial class BillingManager : BaseAjaxPage
    {
        protected string CustomerName { get; set; }
        protected int IdLead { get; set; }
        protected string JSBillingItems { get; set; }

        protected void Page_Load(object sender, EventArgs e)
        {
            IdLead = Convert.ToInt32(Request.QueryString["id"]);
            Lead lead = LeadController.GetLead(IdLead);
            if(lead!=null)
            {
                CustomerName = lead.Name;
                List<BillingItem> billingTerms = BillingController.GetBillingTerms(IdLead);

                JSBillingItems = LeadManagementHelper.Serialize(billingTerms);
                JSBillingItems = JSBillingItems.Trim();


            }
            else
            {
                //redirect - the lead is invalid...
            }

        }
    }
}
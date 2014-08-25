using System;
using Gabriels.CRM.LeadManagement;

namespace LeadManagement.Billing
{
    public class BillingManager : BaseAjaxPage
    {
        protected string CustomerName { get; set; }
       
        protected void Page_Load(object Sender, EventArgs E)
        {
            Lead lead = curLoginUser.GetLead(Convert.ToInt32(Request.QueryString["id"]));
            CustomerName = lead.Name;
        }
        
       
    }
}
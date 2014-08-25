using System;
using Gabriels.CRM.LeadManagement;

namespace LeadManagement.Billing
{
    public partial class BillingManager : BaseAjaxPage
    {
        protected string CustomerName { get; set; }


        protected void Page_Load(object sender, EventArgs e)
        {
            int idLead = Convert.ToInt32(Request.QueryString["id"]);
            Lead lead = curLoginUser.GetLead(idLead);
            if(lead.Valid)
            {
                CustomerName = lead.Name;

            }
            else
            {
                //redirect - the lead is invalid...
            }

        }
    }
}
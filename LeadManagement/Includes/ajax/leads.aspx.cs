using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Gabriels.CRM.LeadManagement;

namespace LeadManagement.Includes.ajax
{
    public partial class agentleads : BaseAjaxPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            String returnValue = "";

            if(HttpContext.Current.Request["id"] != null)
            {
                Lead lead = LeadController.GetLead(Convert.ToInt32(HttpContext.Current.Request["id"]));
                //we are looking at the lead details
                lead.SetContactListings();
                lead.SetSavedEntries(EntryType.Listing, curLoginUser.WebsiteUrl);
                lead.SetSavedEntries(EntryType.Search, curLoginUser.WebsiteUrl);
                
                returnValue = LeadManagementHelper.Serialize(lead);
                
            }
            else
            {
                List<Lead> myleads = curLoginUser.GetLeads();
                returnValue = LeadManagementHelper.Serialize(myleads.ToArray());
            }

            if (Response.IsClientConnected)
            {
                returnValue = returnValue.Trim();
                Response.Write(returnValue);
            }

        }
    }
}
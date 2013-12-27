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

            //the leads ajax page will return serialized lead or leads object for current logged user(agent or broker)
            //action enum GetLead
            //GetLeadDetails
            //GetRegisteredUserSearches
            //GetRegisteredUserListings

            if(HttpContext.Current.Request["id"] != null)
            {
                Lead lead = LeadController.GetLead(Convert.ToInt32(HttpContext.Current.Request["leadid"]));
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
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Gabriels.CRM.LeadManagement;

namespace LeadManagement.Includes.ajax
{
    public partial class agentleads : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            //Agent agent = null;
            //if (HttpContext.Current.Session["CRM_LoginUser"] != null && HttpContext.Current.Session["CRM_LoginUser"] is Agent)
            //{
            //    agent = (HttpContext.Current.Session["CRM_LoginUser"] as Agent);
            //}
            //else
            //{
            //    Response.Redirect("/home.aspx");
            //}
            //if (agent == null) return;
            //if (!agent.Exists()) return;

            
            String returnValue = "";

            //if id lead is provided we are trying to get details for lead 
            if(HttpContext.Current.Request["leadid"] != null)
            {
                Lead lead = LeadController.GetLead(Convert.ToInt32(HttpContext.Current.Request["leadid"]));
                returnValue = LeadManagementHelper.Serialize(lead);
                
            }
            else
            {
                //List<Lead> myleads = LeadController.GetLeadsByAgentId(agent.IdAgent, agent.IdAccountGroup); 
                List<Lead> myleads = LeadController.GetLeadsByAgentId("660-4015149", 10);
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
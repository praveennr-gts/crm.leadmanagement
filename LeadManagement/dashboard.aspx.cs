using System;
using System.Collections.Generic;
using System.Web;

using Gabriels.CRM.LeadManagement;

namespace LeadManagement
{
    public partial class dashboard : System.Web.UI.Page
    {
        public int TotalLeads = 0;
        public List<Lead> leads;
        public string AgentName;

        protected void Page_Load(object sender, EventArgs e)
        {
            Agent agent = null;

            if (HttpContext.Current.Session["CRM_LoginUser"] != null && HttpContext.Current.Session["CRM_LoginUser"] is Agent)
            {
                agent = (HttpContext.Current.Session["CRM_LoginUser"] as Agent);
            }
            else
            {
                Response.Redirect("/home.aspx");
            }
            if (agent == null) return;
            leads = LeadController.GetLeadsByAgentId(agent.IdAgent, agent.IdAccountGroup);
            AgentName = agent.AgentName;
            TotalLeads = leads.Count;
           
        }
    }


}
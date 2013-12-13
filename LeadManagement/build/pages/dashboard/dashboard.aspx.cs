using System;
using System.Collections.Generic;
using System.Web;

using Gabriels.CRM.LeadManagement;

namespace LeadManagement.build.pages.dashboard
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
                Response.Redirect("/build/pages/other/home.aspx");
            }
            if (agent == null) return;
            leads = agent.GetAgentLeads();
            AgentName = agent.AgentName;
            TotalLeads = leads.Count;
        }
    }


}
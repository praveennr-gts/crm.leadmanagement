using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Gabriels.CRM.LeadManagement;

namespace LeadManagement
{
    public partial class About : System.Web.UI.Page
    {
        public string AgentData = "";
        protected void Page_Load(object sender, EventArgs e)
        {
            Agent agent = new Agent("180-a-1179-7909");
            if(agent.Exists())
            {
                List<Lead> leads = agent.GetAgentLeads();
                foreach(Lead lead in leads)
                {
                    AgentData += (String.Format("Name: {0}---Email: {1}---Phone: {2}---Last Active: {3}---ContactListingsCount: {4}---Saved Listings: {5}---SavedSearchesCount: {6}", lead.Name, lead.Email, lead.Phone, lead.LastActive, lead.ContactListingsCount, lead.SavedListingsCount, lead.SavedSearchesCount));
                    AgentData += "<br/>";
                }
            }

        }
    }
}

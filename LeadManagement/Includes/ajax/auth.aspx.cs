using System;
using System.Web;
using Gabriels.CRM.LeadManagement;
using Gabriels.CRM.LeadCore.Utilities;

namespace LeadManagement.Includes.ajax
{
    public partial class auth : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            bool result = false;

            try
            {
                int idAccountGroup = int.Parse(Request["account"].ToString());
                string username = Request["username"].ToString().ToLower();
                string password = Request["password"].ToString();

                int idAccount = int.Parse(username.Split('-')[0]);

                Website website = LeadManagementHelper.GetAccountWebsite(idAccountGroup, idAccount);

                if (website != null)
                {
                    if (username.Split('-')[1] == "admin")
                    {
                        Broker broker = new Broker(idAccount, website);
                        if (broker.Exists())
                        {
                            Session["CRM_LoginUser"] = broker;
                            Session["CRM_LoginUser_Agents"] = broker.GetAgents();
                            result = true;
                        }
                    }
                    else
                    {
                        Agent agent = new Agent(username, website);
                        if (agent.Exists())
                        {
                            Session["CRM_LoginUser"] = agent;
                            Session["CRM_LoginUser_Agents"] = agent.GetAgents();
                            result = true;
                        }
                    }
                }

            }catch(Exception ex)
            {

            }

            Response.Write(string.Format("{{ \"success\" : {0} }}", (result)?"true":"false"));
        }
    }
}
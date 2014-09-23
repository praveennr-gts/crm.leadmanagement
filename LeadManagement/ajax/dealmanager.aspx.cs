using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Gabriels.CRM.LeadManagement;

namespace LeadManagement.ajax
{
    public class DealManager : BaseAjaxPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            String returnValue = "";
            bool result = false;

            switch (Action)
            {
                case PageAction.ViewAll:
                    {
                        List<Deal> deals = curLoginUser.GetDeals();
                        //populate the names
                        foreach(Deal d in deals)
                        {
                            d.NameAgentBuy = "";
                            if(!String.IsNullOrEmpty(d.IdAgentBuy))
                            {
                                AgentInfo agentInfo =
                                   LeadManagementHelper.AgentLookupById(curLoginUser.Agents, d.IdAgentBuy);
                                d.NameAgentBuy = agentInfo.AgentName;
                            }
                            d.NameAgentList = "";
                            if (!String.IsNullOrEmpty(d.IdAgentList))
                            {
                                AgentInfo agentInfo =
                                   LeadManagementHelper.AgentLookupById(curLoginUser.Agents, d.IdAgentList);
                                d.NameAgentList = agentInfo.AgentName;
                            }
                            Lead lead = curLoginUser.GetLead(d.IdLead);
                            d.LeadName = lead.Name;

                        }

                        returnValue = LeadManagementHelper.Serialize(deals);
                        break;
                    }
                case PageAction.Detail:
                {
                    List<Deal> deals = curLoginUser.GetDeals();
                    Deal d = deals.FirstOrDefault(D => D.IdDeal == ActionParameters.GetInt("idDeal"));
                    if(!object.Equals(d, default(Deal)))
                    {
                        d.NameAgentBuy = "";
                        if (!String.IsNullOrEmpty(d.IdAgentBuy))
                        {
                            AgentInfo agentInfo =
                               LeadManagementHelper.AgentLookupById(curLoginUser.Agents, d.IdAgentBuy);
                            d.NameAgentBuy = agentInfo.AgentName;
                        }
                        d.NameAgentList = "";
                        if (!String.IsNullOrEmpty(d.IdAgentList))
                        {
                            AgentInfo agentInfo =
                               LeadManagementHelper.AgentLookupById(curLoginUser.Agents, d.IdAgentList);
                            d.NameAgentList = agentInfo.AgentName;
                        }
                        Lead lead = curLoginUser.GetLead(d.IdLead);
                        d.LeadName = lead.Name;
                    }
                    else
                    {
                        d = null;
                    }
                    returnValue = LeadManagementHelper.Serialize(d);
                    break;
                }
                case PageAction.AddDeal:
                case PageAction.UpdateDeal:
                    {
                        ProcessActionResult actionResult = curLoginUser.ProcessAction(Action, ActionParameters);
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;
                    }
            }

            if (!Response.IsClientConnected) return;
            // TODO: enable for loader testing and then remove it!
            // Thread.Sleep((int)TimeSpan.FromSeconds(3).TotalMilliseconds);
            returnValue = returnValue.Trim();
            Response.Write(returnValue);
        }
    }
}
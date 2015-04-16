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
            ProcessActionResult actionResult;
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
                            if(lead!=null)
                            {
                                d.LeadName = lead.Name;
                            }
                            
                            

                        }
                        actionResult = new ProcessActionResult {Status = true, Data = new {deals = deals}};
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;
                    }
                case PageAction.Detail:
                {
                    //TODO: refactor to return ProcessActionResult
                    Deal d = curLoginUser.GetDeal(ActionParameters.GetInt("idDeal"));
                    if(d!=null)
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
                        if(lead!=null)
                            d.LeadName = lead.Name;
                    }

                    actionResult = new ProcessActionResult { Status = true, Data = new { deal = d } };
                    returnValue = LeadManagementHelper.Serialize(actionResult);
                    break;
                }
                case PageAction.AddDeal:
                case PageAction.UpdateDeal:
                case PageAction.DeleteDeal:
                    {
                        actionResult = curLoginUser.ProcessAction(Action, ActionParameters);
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
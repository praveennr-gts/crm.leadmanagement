using System;
using System.Collections.Generic;
using System.Linq;
using Gabriels.CRM.LeadCore.Utilities;
using Gabriels.CRM.LeadManagement;

namespace LeadManagement.Includes.ajax
{
    public class Stats : BaseAjaxPage
    {
        
        protected void Page_Load(object Sender, EventArgs E)
        {
            String returnValue = "";
            switch (Action)
            {
                case PageAction.GetLeadMessage:
                    {
                        int recordCount = (ActionParameters.GetInt("count") == 0) ? 10 : ActionParameters.GetInt("count");
                        List<LatestLeadMessage> latestLeadMessage = curLoginUser.GetLatestLeadMessage(recordCount);
                        returnValue = LeadManagementHelper.Serialize(latestLeadMessage.ToArray());
                        break;
                    }
                    case PageAction.GetLeadCount:
                    {
                        List<KeyValuePair<string, int>> latestLeadCount = curLoginUser.GetLatestLeadCount(ActionParameters.GetInt("mode"), ActionParameters.GetString("IdAgent"));
                        returnValue = LeadManagementHelper.Serialize(latestLeadCount.ToArray());
                        break;
                    }
                    case PageAction.GetActivityCount:
                    {
                        string [] idActivities = ActionParameters.GetString("IdActivityType").Split(',');
                        List<KeyValuePair<string, int>> lookup = curLoginUser.GetActivityType();
                        Dictionary<string, List<KeyValuePair<string, int>>> latestActivityCount =
                            new Dictionary<string, List<KeyValuePair<string, int>>>();
                        foreach (string id in idActivities)
                        {
                            KeyValuePair<string, int> activity =
                                lookup.FirstOrDefault(A => A.Value == Convert.ToInt32(id));

                            List<KeyValuePair<string, int>> activityCount = curLoginUser.GetLatestActivityCount(ActionParameters.GetInt("mode"), activity.Value, ActionParameters.GetString("IdAgent"));
                            latestActivityCount.Add(activity.Key, activityCount);
                        }
                        
                        returnValue = LeadManagementHelper.Serialize(latestActivityCount);
                        break;
                    }
                    case PageAction.GetAgentActivitySummary:
                    {
                        int timeUnit = ActionParameters.GetInt("TimeUnit");
                        List<ActivitySummary> summary = curLoginUser.GetAgentActivitySummary(timeUnit);

                        returnValue = LeadManagementHelper.Serialize(summary);
                        break;
                    }
                case PageAction.GetLeadStatusCount:
                    {
                        List<KeyValuePair<string, int>> leadStatusCount = curLoginUser.GetLeadStatusCount(ActionParameters.GetString("IdAgent"));
                        var result = leadStatusCount.Select(Kvp => new
                                                                                {
                                                                                    name = Kvp.Key, count = Kvp.Value
                                                                                }).ToList();
                        returnValue = LeadManagementHelper.Serialize(result.ToArray());
                        break;
                    }
                case PageAction.GetLeadStatus:
                    {
                        //gets the enum values for lead status
                        List<KeyValuePair<string, int>> leadStatus = curLoginUser.GetLeadStatus();
                        returnValue = LeadManagementHelper.Serialize(leadStatus.ToArray());
                        break;
                    }
                case PageAction.GetLeadType:
                    {
                        //gets the enum values for lead type
                        List<KeyValuePair<string, int>> leadType = curLoginUser.GetLeadType();
                        returnValue = LeadManagementHelper.Serialize(leadType.ToArray());
                        break;
                    }
                case PageAction.GetActivityType:
                    {
                        //gets the enum values for lead type
                        List<KeyValuePair<string, int>> activityType = curLoginUser.GetActivityType();
                        returnValue = LeadManagementHelper.Serialize(activityType.ToArray());
                        break;
                    }
                case PageAction.GetSuggest:
                    {
                        EndecaUtility.SetConnection(curLoginUser.Website.IdWebsite);
                        List<KeyValuePair<string, string>> suggest = EndecaUtility.GetSuggestList(ActionParameters.GetString("keyword"), new List<int> { 1, 3, 4 }, curLoginUser.Country.Value);
                        returnValue = LeadManagementHelper.Serialize(suggest.ToArray());
                        break;

                    }
                case PageAction.GetLaunchAllStatus:
                    {
                        List<KeyValuePair<string, int>> customerstatus = curLoginUser.GetCustomerAllStatus();
                        returnValue = LeadManagementHelper.Serialize(customerstatus.ToArray());
                        break;
                    }
                case PageAction.GetLaunchStatusById:
                    {
                        List<GTSCustomerLaunchStatus> customerstatus =
                        curLoginUser.GetCustomerStatusById(ActionParameters.GetInt("IdLead"));
                        returnValue = LeadManagementHelper.Serialize(customerstatus.ToArray());
                        break;
                    }
                case PageAction.UpdateLaunchStatus:
                    {
                        ProcessActionResult actionResult = curLoginUser.ProcessAction(Action, ActionParameters);
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;   
                    }
                case PageAction.GetMassEmailStats:
                    {
                        returnValue = LeadManagementHelper.Serialize(curLoginUser.GetMassEmailUserStatusDetail(ActionParameters.GetInt("IdCampaign")));
                        break;
                    }
            }
            if (!Response.IsClientConnected) return;
            returnValue = returnValue.Trim();
            Response.Write(returnValue);
        }
    }
}



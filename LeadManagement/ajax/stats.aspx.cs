using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Gabriels.CRM.LeadCore.Utilities;
using Gabriels.CRM.LeadManagement;
using LeadManagement.InternalClasses;
using LeadManagement.Utilities;

namespace LeadManagement.Includes.ajax
{
    public class Stats : BaseAjaxPage
    {
        
        protected void Page_Load(object Sender, EventArgs E)
        {
			var currentUser = AuthenticationManager.CurrentUser;

			String returnValue = "";
            ProcessActionResult actionResult;
            bool status = false;
            switch (Action)
            {
                #region GetLeadMessage
                case PageAction.GetLeadMessage:
                    {
                        int recordCount = (ActionParameters.GetInt("count") == 0) ? 10 : ActionParameters.GetInt("count");
                        actionResult = LeadController.GetLatestLeadMessage(recordCount);
                        //List<LatestLeadMessage> latestLeadMessage = currentUser.GetLatestLeadMessage(recordCount);
                        //actionResult = new ProcessActionResult
                        //                   {Status = true, Data = new {leadMessage = latestLeadMessage.ToArray()}};
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;
                    }
                #endregion
                #region GetLeadCount
                case PageAction.GetLeadCount:
                    {
                        //TODO: should we modify here as well to load the data by team - that requires changes from Brians side
                        List<KeyValuePair<string, int>> latestLeadCount = LeadController.GetLatestLeadCount(ActionParameters.GetInt("mode"), ActionParameters.GetString("IdAgent"));
                        actionResult = new ProcessActionResult { Status = true, Data = new { leadCount = latestLeadCount.ToArray() } };
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;
                    }
                #endregion
                #region GetActivityCount
                    //TODO:are we using this - maybe we should remove it?
                case PageAction.GetActivityCount:
                    {
                        string [] idActivities = ActionParameters.GetString("IdActivityType").Split(',');
                        List<KeyValuePair<string, int>> lookup = LeadController.GetActivityType();
                        Dictionary<string, List<KeyValuePair<string, int>>> latestActivityCount =
                            new Dictionary<string, List<KeyValuePair<string, int>>>();
                        foreach (string id in idActivities)
                        {
                            KeyValuePair<string, int> activity =
                                lookup.FirstOrDefault(A => A.Value == Convert.ToInt32(id));

                            List<KeyValuePair<string, int>> activityCount = LeadController.GetLatestActivityCount(ActionParameters.GetInt("mode"), activity.Value, ActionParameters.GetString("IdAgent"));
                            latestActivityCount.Add(activity.Key, activityCount);
                        }
                        actionResult = new ProcessActionResult
                                           {Status = true, Data = new {activityCount = latestActivityCount}};
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;
                    }
                #endregion
                #region GetAllActivityType
                case PageAction.GetAllActivityType:
                    List<ActivityType> actTypes = LeadController.GetAllActivityType(ActionParameters.GetIntOrNull("IdTeam"));
                    List<KeyValuePair<string,int> > statsActivityTypes = 
                    actTypes.Where(A => A.EnableStats).Select(
                    A => new KeyValuePair<string, int>(A.Description, A.Type)).ToList();
                    actionResult = new ProcessActionResult { Status = true, Data = new { activityType = statsActivityTypes.ToArray() } };
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                    break;
                #endregion
                #region GetAgentActivitySummary
                case PageAction.GetAgentActivitySummary:
                    {
                        int timeUnit = ActionParameters.GetInt("TimeUnit");
                        string idTeam = ActionParameters.GetString("IdTeam");
                        int idLeadStatus = ActionParameters.GetInt("IdLeadStatus");
                        List<ActivitySummary> summary = LeadController.GetAgentActivitySummary(timeUnit, idTeam, idLeadStatus);
                        actionResult = new ProcessActionResult {Status = true, Data = new {activitySummary = summary}};
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;
                    }
                #endregion
                #region AEConfiguration
                case PageAction.AEConfiguration:
	            {
		            var aeconfig = AEProjectController.GetAEProjectConfig();
					var result = aeconfig.GroupBy(p => p.GroupName,
                            p => new { Key = p.Name, Value = p.IdaeProject },
                            (key, g) => new {
                                group = key,
                                type = g.ToList()
                            }
                            );
                    actionResult = new ProcessActionResult { Status = true, Data = new { config = result } };
                    returnValue = LeadManagementHelper.Serialize(actionResult);
                    break;
                }
                #endregion
                #region AppendAEProjectLog
                case PageAction.AppendAEProjectLog:
                    {

                        var appended = AEProjectController.AppendAEProjectLog(ActionParameters.GetInt("IdAEProject"),
                            ActionParameters.GetString("Description"),
                            ActionParameters.GetInt("TimeSpent"),
                            ActionParameters.GetString("InteractionVia"),
                            ActionParameters.GetInt("ProjectValue"),
                            ActionParameters.GetString("ProjectFiles"),
                            ActionParameters.GetString("ProjectUrls"),
                            ActionParameters.GetString("Category"),
                            ActionParameters.GetString("IdAgents"),
                            ActionParameters.GetString("IdListing"),
                            ActionParameters.GetInt("Rating"),
                            ActionParameters.GetString("Comments"),
                            ActionParameters.Exists("IsCharged") ? "Y" : "N",
                            ActionParameters.Exists("ShowOnListingReport") ? "Y" : "N");

                        actionResult  =  new ProcessActionResult
                        {
                            Status = appended,
                            Message = appended ? "AE Project Log Success" : "Error logging AE Project"
                        };                        
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;
                    }
                #endregion
                #region GetLeadStatusCount
                case PageAction.GetLeadStatusCount:
                    {
                        //TODO: should we modify here as well to load the data by team - that requires changes from Brians side
                        List<KeyValuePair<string, int>> leadStatusCount = LeadController.GetLeadStatusCount(ActionParameters.GetString("IdAgent"));
                        var result = leadStatusCount.Select(Kvp => new
                                                                                {
                                                                                    name = Kvp.Key, count = Kvp.Value
                                                                                }).ToList();
                        actionResult = new ProcessActionResult
                                           {Status = true, Data = new {leadStatusCount = result.ToArray()}};
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;
                    }
                #endregion
                #region GetTagCount
                case PageAction.GetTagCount:
                    {
                        //TODO: if we return same structure for tags as leadstatuscount the ui is hooked...
                        List<KeyValuePair<string, int>> leadStatusCount = ContactController.GetContactTagsCount();
                        var result = leadStatusCount.Select(Kvp => new
                        {
                            name = Kvp.Key,
                            count = Kvp.Value
                        }).ToList();

                       
                        actionResult = new ProcessActionResult { Status = true, Data = new { tagSummaryCount = result.ToArray() } };
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;
                    }
                #endregion
                #region GetActivityType
                case PageAction.GetActivityType:
                    {
                        //gets the enum values for lead type
                        List<KeyValuePair<string, int>> activityType = LeadController.GetActivityType();
                        actionResult = new ProcessActionResult { Status = true, Data = new { activityType = activityType.ToArray() } };
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;
                    }
                #endregion
                #region GetSuggest
                case PageAction.GetSuggest:
                    {
                        List<KeyValuePair<string, string>> suggest = EndecaUtility.GetSuggestList(currentUser.Website.IdWebsite, ActionParameters.GetString("keyword"), new List<int> { 1, 3, 4 });

                        actionResult = new ProcessActionResult { Status = true, Data = new { suggest = suggest.ToArray() } };
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        
                        break;

                    }
                #endregion
                #region GetLaunchAllStatus
                case PageAction.GetLaunchAllStatus:
                    {
                        List<KeyValuePair<string, int>> customerAllStatus = LeadController.GetCustomerAllStatus();
                        actionResult = new ProcessActionResult { Status = true, Data = new { lauchAllStatus = customerAllStatus.ToArray() } };
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        
                        break;
                    }
                #endregion
                #region GetLaunchStatusById
                case PageAction.GetLaunchStatusById:
	            {
		            List<GTSCustomerLaunchStatus> customerstatus =
			            LeadController.GetCustomerStatusById(ActionParameters.GetInt("IdLead"));
                        actionResult = new ProcessActionResult { Status = true, Data = new { customerStatus = customerstatus.ToArray() } };
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;
                    }
                #endregion
                #region UpdateLaunchStatus
                case PageAction.UpdateLaunchStatus:
                    {
                        status = LeadController.UpdateLaunchStatus(ActionParameters.GetInt("IdLead"),
                            ActionParameters.GetInt("IdLaunchStatus"),
                            ActionParameters.GetString("date"));

                        actionResult = new ProcessActionResult
                        {
                            Status = status,
                            Message =
                                status ? "Success updating launch status" : "Error updating lunch status"
                        };
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;
                    }
                #endregion 
                #region GetMassEmailStats
                case PageAction.GetMassEmailStats:
                    {
                        List<CampaignStats> massEmailStats =
                        CampaignController.GetMassEmailUserStatusDetail(ActionParameters.GetInt("IdCampaign"));
                        DataRowCollection impressions = CampaignController.GetCampaignEmailImpressions(ActionParameters.GetInt("idcampaign"));
                        List<DataRow> impressionsData = impressions.OfType<DataRow>().ToList();
                        //1 -- is opened
                        //10-- is clicked

                        var rowsOpened = impressionsData.Where(R => Convert.ToInt32(R["ValidationStatus"]) == 1).Select(
                           R =>
                           new
                           {
                               IdContact = Convert.ToInt32(R["IdContact"]),
                               Name = Convert.ToString(R["Name"])
                           }).ToList();

                        var rows = impressionsData.Where(R => Convert.ToInt32(R["ValidationStatus"]) == 10).Select(
                            R =>
                            new
                                {
                                    IdContact = Convert.ToInt32(R["IdContact"]),
                                    Name = Convert.ToString(R["Name"]),
                                    Link = Convert.ToString(R["ClickThroughURL"])
                                }).ToList();

                        List<string> urls =  impressionsData.Select(R => Convert.ToString(R["ClickThroughURL"])).Distinct().ToList();
                        List<int> contacts =  impressionsData.Select(R => Convert.ToInt32(R["IdContact"])).Distinct().ToList();

                       

                        actionResult = new ProcessActionResult { Status = true, Data = new
                                                                                           {
                                                                                               massEmailStats = massEmailStats.ToArray(),
                                                                                               impressions = rows,
                                                                                               impressionlinks = urls,
                                                                                               impressioncontacts = contacts,
                                                                                               opened = rowsOpened
                                                                                               }
                                                                                            };
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        
                        break;
                    }
                #endregion
                #region GetDealStatus
                case PageAction.GetDealStatus:
                    {
                        List<KeyValuePair<string, int>> dealStatus = DealController.GetAllDealStatus();
                        actionResult = new ProcessActionResult { Status = true, Data = new { dealStatus = dealStatus } };
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;
                    }
                #endregion
                #region GetPredefinedTagValues
                case PageAction.GetPredefinedTagValues:
                    {
                        actionResult = new ProcessActionResult { Status = true, Data = new { predefinedTags = ContactController.GetPredefinedTagValues().ToArray() } };
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;
                    }
                #endregion                
                #region GetFollowUps
                case PageAction.GetFollowUps:
                    {
                        List<FollowUpLead> followUps = LeadController.GetFollowUpLeads(); 
                        actionResult = new ProcessActionResult { Status = true, Data = new { followUps = followUps.ToArray() } };
                        returnValue = LeadManagementHelper.Serialize(actionResult);

                        break;
                    }
                #endregion


            }
            if (!Response.IsClientConnected) return;
            returnValue = returnValue.Trim();
            Response.Write(returnValue);
        }
    }
}



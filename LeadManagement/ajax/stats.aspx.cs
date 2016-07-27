using System;
using System.Collections.Generic;
using System.Data;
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
            ProcessActionResult actionResult;
            switch (Action)
            {
                #region GetLeadMessage
                case PageAction.GetLeadMessage:
                    {
                        int recordCount = (ActionParameters.GetInt("count") == 0) ? 10 : ActionParameters.GetInt("count");
                        actionResult = curLoginUser.GetLatestLeadMessage(recordCount);
                        //List<LatestLeadMessage> latestLeadMessage = curLoginUser.GetLatestLeadMessage(recordCount);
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
                        List<KeyValuePair<string, int>> latestLeadCount = curLoginUser.GetLatestLeadCount(ActionParameters.GetInt("mode"), ActionParameters.GetString("IdAgent"));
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
                        actionResult = new ProcessActionResult
                                           {Status = true, Data = new {activityCount = latestActivityCount}};
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;
                    }
                #endregion
                #region GetAllActivityType
                case PageAction.GetAllActivityType:
                    List<ActivityType> actTypes = curLoginUser.GetAllActivityType(ActionParameters.GetIntOrNull("IdTeam"));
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
                        List<ActivitySummary> summary = curLoginUser.GetAgentActivitySummary(timeUnit, idTeam, idLeadStatus);
                        actionResult = new ProcessActionResult {Status = true, Data = new {activitySummary = summary}};
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;
                    }
                #endregion
                #region GetLeadStatusCount
                case PageAction.GetLeadStatusCount:
                    {
                        //TODO: should we modify here as well to load the data by team - that requires changes from Brians side
                        List<KeyValuePair<string, int>> leadStatusCount = curLoginUser.GetLeadStatusCount(ActionParameters.GetString("IdAgent"));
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
                        List<KeyValuePair<string, int>> leadStatusCount = curLoginUser.GetTagCount();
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
                #region GetLeadStatus
                case PageAction.GetLeadStatus:
                    {
                        //gets the enum values for lead status
                        List<KeyValuePair<string, int>> leadStatus = curLoginUser.GetLeadStatus();
                        actionResult = new ProcessActionResult { Status = true, Data = new { leadStatus = leadStatus.ToArray() } };
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;
                    }
                #endregion
                #region GetLeadStatusTypeAndFlag
                case PageAction.GetStaticConfigurations:
                    {
                        //gets the enum values for lead status
                        List<KeyValuePair<string, int>> leadStatus = curLoginUser.GetLeadStatus();
                        List<KeyValuePair<string, int>> leadType = curLoginUser.GetLeadType();
                        List<KeyValuePair<string, string>> leadFlag = curLoginUser.GetLeadFlag();


                        actionResult = new ProcessActionResult { Status = true, 
                            Data = new { 
                                leadStatus = leadStatus.ToArray(), 
                                leadType = leadType.ToArray(), 
                                leadFlag = leadFlag.ToArray() 
                            } };

                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;
                    }
                #endregion
                #region GetLeadType 
                //case PageAction.GetLeadType:
                //    {
                //        //gets the enum values for lead type
                //        List<KeyValuePair<string, int>> leadType = curLoginUser.GetLeadType();
                //        actionResult = new ProcessActionResult { Status = true, Data = new { leadType = leadType.ToArray() } };
                //        returnValue = LeadManagementHelper.Serialize(actionResult);
                       
                //        break;
                //    }
                #endregion
                #region GetLeadFlag
                //case PageAction.GetLeadFlag:
                //    {
                //        //gets the enum values for lead type
                //        List<KeyValuePair<string, string>> leadType = curLoginUser.GetLeadFlag();
                //        actionResult = new ProcessActionResult { Status = true, Data = new { leadFlag = leadType.ToArray() } };
                //        returnValue = LeadManagementHelper.Serialize(actionResult);

                //        break;
                //    }
                #endregion
                #region GetActivityType
                case PageAction.GetActivityType:
                    {
                        //gets the enum values for lead type
                        List<KeyValuePair<string, int>> activityType = curLoginUser.GetActivityType();
                        actionResult = new ProcessActionResult { Status = true, Data = new { activityType = activityType.ToArray() } };
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;
                    }
                #endregion
                #region GetSuggest
                case PageAction.GetSuggest:
                    {
                        List<KeyValuePair<string, string>> suggest = EndecaUtility.GetSuggestList(curLoginUser.Website.IdWebsite, ActionParameters.GetString("keyword"), new List<int> { 1, 3, 4 });

                        actionResult = new ProcessActionResult { Status = true, Data = new { suggest = suggest.ToArray() } };
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        
                        break;

                    }
                #endregion
                #region GetLaunchAllStatus
                case PageAction.GetLaunchAllStatus:
                    {
                        List<KeyValuePair<string, int>> customerAllStatus = curLoginUser.GetCustomerAllStatus();
                        actionResult = new ProcessActionResult { Status = true, Data = new { lauchAllStatus = customerAllStatus.ToArray() } };
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        
                        break;
                    }
                #endregion
                #region GetLaunchStatusById
                case PageAction.GetLaunchStatusById:
                    {
                        List<GTSCustomerLaunchStatus> customerstatus =
                        curLoginUser.GetCustomerStatusById(ActionParameters.GetInt("IdLead"));
                        actionResult = new ProcessActionResult { Status = true, Data = new { customerStatus = customerstatus.ToArray() } };
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;
                    }
                #endregion
                #region UpdateLaunchStatus
                case PageAction.UpdateLaunchStatus:
                    {
                        actionResult = curLoginUser.ProcessAction(Action, ActionParameters);
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;
                    }
                #endregion 
                #region GetMassEmailStats
                case PageAction.GetMassEmailStats:
                    {
                        List<CampaignStats> massEmailStats =
                        curLoginUser.GetMassEmailUserStatusDetail(ActionParameters.GetInt("IdCampaign"));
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
                        List<KeyValuePair<string, int>> dealStatus = curLoginUser.GetDealStatus();
                        actionResult = new ProcessActionResult { Status = true, Data = new { dealStatus = dealStatus } };
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;
                    }
                #endregion
                #region GetPredefinedTagValues
                case PageAction.GetPredefinedTagValues:
                    {
                        actionResult = new ProcessActionResult { Status = true, Data = new { predefinedTags = curLoginUser.GetPredefinedTagValues().ToArray() } };
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;
                    }

                #endregion
                
                #region GetFollowUps
                case PageAction.GetFollowUps:
                    {
                        List<FollowUpLead> followUps = curLoginUser.GetFollowUpLeads(); 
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



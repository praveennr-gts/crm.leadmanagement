using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Gabriels.CRM.LeadManagement;
using System.Web.UI;
using Gabriels.CRM.BusinessLayer.Contacts;
using Gabriels.CRM.BusinessLayer.DXServiceProxy;
using Gabriels.CRM.BusinessLayer.MassEmail;
using AuthenticationManager = Gabriels.CRM.LeadManagement.AuthenticationManager;

namespace LeadManagement.Includes.ajax
{
    public class Stats : BaseAjaxPage
    {
        public IContactsBL ContactsBL { get; set; }
		public IDXServiceProxyBL DXServiceProxyBL { get; set; }
		public IMassEmailBL MassEmailBL { get; set; }

		protected void Page_Load(object Sender, EventArgs E)
        {
            RegisterAsyncTask(new PageAsyncTask(async cancellationToken =>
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
                            int recordCount = (ActionParameters.GetInt("count") == 0)
                                ? 10
                                : ActionParameters.GetInt("count");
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
                            List<KeyValuePair<string, int>> latestLeadCount =
                                LeadController.GetLatestLeadCount(ActionParameters.GetInt("mode"),
                                    ActionParameters.GetString("IdAgent"));
                            actionResult = new ProcessActionResult
                            {
                                Status = true,
                                Data = new { leadCount = latestLeadCount.ToArray() }
                            };
                            returnValue = LeadManagementHelper.Serialize(actionResult);
                            break;
                        }

                    #endregion

                    #region GetAllActivityType

                    case PageAction.GetAllActivityType:
                        List<ActivityType> actTypes =
                            LeadController.GetAllActivityType(ActionParameters.GetIntOrNull("IdTeam"));
                        List<KeyValuePair<string, int>> statsActivityTypes =
                            actTypes.Where(A => A.EnableStats).Select(
                                A => new KeyValuePair<string, int>(A.Description, A.Type)).ToList();
                        actionResult = new ProcessActionResult
                        {
                            Status = true,
                            Data = new { activityType = statsActivityTypes.ToArray() }
                        };
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;

                    #endregion

                    #region GetAgentActivitySummary

                    case PageAction.GetAgentActivitySummary:
                        {
                            int timeUnit = ActionParameters.GetInt("TimeUnit");
                            string idTeam = ActionParameters.GetString("IdTeam");
                            int idLeadStatus = ActionParameters.GetInt("IdLeadStatus");
                            List<ActivitySummary> summary = LeadController.GetAgentActivitySummary(timeUnit, idTeam,
                                idLeadStatus);
                            actionResult = new ProcessActionResult { Status = true, Data = new { activitySummary = summary } };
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
                                (key, g) => new
                                {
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

                            actionResult = new ProcessActionResult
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
                            List<KeyValuePair<string, int>> leadStatusCount =
                                LeadController.GetLeadStatusCount(ActionParameters.GetString("IdAgent"));
                            var result = leadStatusCount.Select(Kvp => new
                            {
                                name = Kvp.Key,
                                count = Kvp.Value
                            }).ToList();
                            actionResult = new ProcessActionResult
                            { Status = true, Data = new { leadStatusCount = result.ToArray() } };
                            returnValue = LeadManagementHelper.Serialize(actionResult);
                            break;
                        }

                    #endregion

                    #region GetTagCount

                    case PageAction.GetTagCount:
                        {
                            //TODO: if we return same structure for tags as leadstatuscount the ui is hooked...

                            // question to praveeen previously used List<KeyValuePair<string, int>> leadStatusCount = ContactController.GetContactTagsCount();
                            // return different result 
                            // 

                            var tags = await ContactsBL.GetContactTagsAsync();
                            var result = tags.Select(t => new {name = t.Name, count = t.NumberOfContacts});
                            actionResult = new ProcessActionResult
                            {
                                Status = true,
                                Data = new { tagSummaryCount = result.Take(12).ToArray() }
                            };
                            returnValue = LeadManagementHelper.Serialize(actionResult);
                            break;
                            
                        }

                    #endregion

                    #region GetActivityType

                    case PageAction.GetActivityType:
                        {
                            //gets the enum values for lead type
                            List<KeyValuePair<string, int>> activityType = LeadController.GetActivityType();
                            actionResult = new ProcessActionResult
                            {
                                Status = true,
                                Data = new { activityType = activityType.ToArray() }
                            };
                            returnValue = LeadManagementHelper.Serialize(actionResult);
                            break;
                        }

                    #endregion

                    #region GetSuggest

                    case PageAction.GetSuggest:
                        {
							List<int> regionLevels = new List<int> { 30, 70, 80 };
                            string levels = ActionParameters.GetString("levels");
                            if (!string.IsNullOrEmpty(levels) &&
                                levels.Split(',').All(l =>
                                {
                                    var level = 0;
                                    return int.TryParse(l, out level) && regionLevels.Contains(level);
                                }
                                    ))
                            {

                                regionLevels = levels.Split(',').Select(int.Parse).ToList();
                            }

							var results = await DXServiceProxyBL.GetLocationSuggestResult(ActionParameters.GetString("keyword"), "sales", regionLevels);
							var suggest =
								results.Select(
									result =>
										new KeyValuePair<String, String>(result.SuggestFull,
											String.Format("{0}:{1}", result.DimValId, result.IdRegion)));

							actionResult = new ProcessActionResult { Status = true, Data = new { suggest = suggest.ToArray() } };
							returnValue = LeadManagementHelper.Serialize(actionResult);

                            break;

                        }

                    #endregion

                    #region GetLaunchAllStatus

                    case PageAction.GetLaunchAllStatus:
                        {
                            List<KeyValuePair<string, int>> customerAllStatus = LeadController.GetCustomerAllStatus();
                            actionResult = new ProcessActionResult
                            {
                                Status = true,
                                Data = new { lauchAllStatus = customerAllStatus.ToArray() }
                            };
                            returnValue = LeadManagementHelper.Serialize(actionResult);

                            break;
                        }

                    #endregion

                    #region GetLaunchStatusById

                    case PageAction.GetLaunchStatusById:
                        {
                            List<GTSCustomerLaunchStatus> customerstatus =
                                LeadController.GetCustomerStatusById(ActionParameters.GetInt("IdLead"));
                            actionResult = new ProcessActionResult
                            {
                                Status = true,
                                Data = new { customerStatus = customerstatus.ToArray() }
                            };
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
		                var massEmailStats = MassEmailBL.GetMassEmailStatsAsync(ActionParameters.GetInt("IdCampaign"));
						actionResult = new ProcessActionResult
							{
								Status = true,
								Data = new
								{
									massEmailStats
								}
							};
						returnValue = LeadManagementHelper.Serialize(actionResult);
						break;
	                }

					case PageAction.GetMassEmailClickThroughUrlStats:
						{
							var clickThroughUrlStats = MassEmailBL.GetMassEmailClickThroughUrlStatsAsync(ActionParameters.GetInt("IdCampaign"));
							actionResult = new ProcessActionResult
							{
								Status = true,
								Data = new
								{
									clickThroughUrlStats
								}
							};
							returnValue = LeadManagementHelper.Serialize(actionResult);
							break;
						}
					case PageAction.GetMassEmailContactStats:
						{
							var clickThroughUrlStats = MassEmailBL.GetMassEmailContactStatsAsync(
							idCampaign:ActionParameters.GetInt("IdCampaign"),
							clickThroughUrl:ActionParameters.GetString("clickThroughUrl"),
							validationStatus: ActionParameters.GetIntOrNull("validationStatus"),
							recordsFrom: ActionParameters.GetIntOrNull("recordsFrom") ?? 0,
							recordsTo: ActionParameters.GetIntOrNull("recordsTo")?? 100,
							orderBy: ActionParameters.GetString("orderBy") ?? "name",
							orderAscending: ActionParameters.GetBoolorNull("orderAscending") ?? false
							);
							actionResult = new ProcessActionResult
							{
								Status = true,
								Data = new
								{
									clickThroughUrlStats
								}
							};
							returnValue = LeadManagementHelper.Serialize(actionResult);
							break;
						}


					//case PageAction.GetMassEmailStats:
					//	{
					//        List<CampaignStats> massEmailStats =
					//            CampaignController.GetMassEmailUserStatusDetail(ActionParameters.GetInt("IdCampaign"));
					//        DataRowCollection impressions =
					//            CampaignController.GetCampaignEmailImpressions(ActionParameters.GetInt("idcampaign"));
					//        List<DataRow> impressionsData = impressions.OfType<DataRow>().ToList();
					//        //1 -- is opened
					//        //10-- is clicked

					//        var rowsOpened = impressionsData.Where(R => Convert.ToInt32(R["ValidationStatus"]) == 1).Select(
					//            R =>
					//                new
					//                {
					//                    IdContact = Convert.ToInt32(R["IdContact"]),
					//                    Name = Convert.ToString(R["Name"])
					//                }).ToList();

					//        var rows = impressionsData.Where(R => Convert.ToInt32(R["ValidationStatus"]) == 10).Select(
					//            R =>
					//                new
					//                {
					//                    IdContact = Convert.ToInt32(R["IdContact"]),
					//                    Name = Convert.ToString(R["Name"]),
					//                    Link = Convert.ToString(R["ClickThroughURL"])
					//                }).ToList();

					//        List<string> urls =
					//            impressionsData.Select(R => Convert.ToString(R["ClickThroughURL"])).Distinct().ToList();
					//        List<int> contacts =
					//            impressionsData.Select(R => Convert.ToInt32(R["IdContact"])).Distinct().ToList();



					//        actionResult = new ProcessActionResult
					//        {
					//            Status = true,
					//            Data = new
					//            {
					//                massEmailStats = massEmailStats.ToArray(),
					//                impressions = rows,
					//                impressionlinks = urls,
					//                impressioncontacts = contacts,
					//                opened = rowsOpened
					//            }
					//        };
					//        returnValue = LeadManagementHelper.Serialize(actionResult);

					//        break;
					//    }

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
                            var contactTags = await ContactsBL.GetContactTagsAsync();
                           
                            actionResult = new ProcessActionResult
                            {
                                Status = true,
                                Data = new { predefinedTags = contactTags.Where(c => c.IsPredefined).ToArray() }
                            };
                            returnValue = LeadManagementHelper.Serialize(actionResult);
                            break;
                        }

                    #endregion

                    #region GetFollowUps

                    case PageAction.GetFollowUps:
                        {
                            List<FollowUpLead> followUps = LeadController.GetFollowUpLeads();
                            actionResult = new ProcessActionResult
                            {
                                Status = true,
                                Data = new { followUps = followUps.ToArray() }
                            };
                            returnValue = LeadManagementHelper.Serialize(actionResult);

                            break;
                        }

                        #endregion


                }
                if (!Response.IsClientConnected) return;
                returnValue = returnValue.Trim();
                Response.Write(returnValue);
            }));
        }
    }
}



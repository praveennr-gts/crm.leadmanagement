using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Contacts;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.LeadManagement;
using System.Text.RegularExpressions;
using FizzWare.NBuilder;
using Gabriels.CRM.BusinessLayer.Entities.Common;
using Gabriels.CRM.BusinessLayer.Entities.Contacts;
using Gabriels.CRM.BusinessLayer.Entities.Enums;
namespace LeadManagement.ajax
{
	public class ContactsHandler : AjaxHandler
	{
		private const string GetContactsAssignmentInfoAction = "GetContactsAssignmentInfo";
		private const string GetActivityQuestionsByTypeAction = "GetActivityQuestionsByType";
		private const string AddLeadActivityAction = "AddLeadActivity";
		private const string GetFollowUpContactsInfoAction = "GetFollowUpContactsInfo";
        private const string GetContactTagsForDrip = "GetContactTagsForDrip";
        private const string GetShowingAgents = "GetShowingAgents";
        private const string GetWidgetsStatsInfo = "GetWidgetsStats";        

        public IContactsBL ContactsBL { get; set; }
		public IApplicationUserProvider ApplicationUserProvider { get; set; }

		public override async Task<ProcessActionResult> GetActionResult(string action)
		{
			var user = ApplicationUserProvider.GetApplicationUser();

			switch (action)
			{
                case GetShowingAgents:
			    {
                        var recordsTo = ActionParameters.GetIntOrNull("to") ?? 10000;
                        var includeCompanyDetails = ActionParameters.GetBoolorNull("includeCompanyDetails") ?? true;
                        var showingAgentContactType =
			            new Gabriels.CRM.BusinessLayer.Entities.Contacts.ContactType
			            {
			                IdContactType = (int) ContactTypes.ShowingAgent
			            };

			        var contactTypes = new List<Gabriels.CRM.BusinessLayer.Entities.Contacts.ContactType> { showingAgentContactType };

						var contacts = await ContactsBL.SearchContactsAsync(recordsTo: recordsTo, contactTypes: contactTypes);
                                                                                   
                        return new ProcessActionResult
                            {
                                Status = true,
                                Message = "",
                                Data = new { contacts }
                            };

                    }
                case GetContactTagsForDrip:
                    {
                        var idAgents =
                                (List<StringValue>)
                                    LeadManagementHelper.Deserialize(ActionParameters.GetString("idAgent", "[]"),
                                        typeof(List<StringValue>)) ?? null;
                        var contactTags = await ContactsBL.GetContactTagsForDripAsync(idAgents);
                        return new ProcessActionResult
                        {
                            Status = true,
                            Message = "",
                            Data = new { contactTags }
                        };
                    }
                
                case AddLeadActivityAction:
				{
						

					var lead = await ContactsBL.GetContactByIdLeadAsync(ActionParameters.GetInt("idlead"));
					if (lead == null || ActionParameters.GetInt("activitytype") == 0)
					{
						return new ProcessActionResult
						{
							Status = false,
							Message = "InvalidParameters"
						};
					}
							
					var activityTypeQuestionAnswers = (List<Gabriels.CRM.BusinessLayer.Entities.Contacts.ActivityTypeQuestionAnswer>)LeadManagementHelper.Deserialize(ActionParameters.GetString("ActivityTypeQuestionAnswers", "[]"), typeof(List<Gabriels.CRM.BusinessLayer.Entities.Contacts.ActivityTypeQuestionAnswer>));
					string lineBreak = "(\\r\\n)+";
					Regex reg = new Regex(lineBreak);
					string comments = string.IsNullOrEmpty(ActionParameters.GetString("comments"))
						? ""
						: ActionParameters.GetString("comments");
					comments = reg.Replace(comments, "--");

					bool addLeadActStatus = await ContactsBL.AddLeadActivityAsync(
						ActionParameters.Exists("idcontact")
							? ActionParameters.GetInt("IdContact")
							: -1,
						ActionParameters.GetInt("idlead"),
						ActionParameters.GetInt("activitytype"),
						comments,
						ActionParameters.GetString("idrecord"),
						ActionParameters.GetString("idagent"),
						activityTypeQuestionAnswers);

					return new ProcessActionResult
						{
							Status = addLeadActStatus,
							Message = !addLeadActStatus ? "Error Adding Lead Activity" : "",
							Data = new { lead = await ContactsBL.GetContactByIdLeadAsync(ActionParameters.GetInt("idlead")) }
						};

						
					}
				case GetActivityQuestionsByTypeAction:
					{
						var activityQuestions = ShouldMockData
						? new List<ActivityQuestion>(Builder<ActivityQuestion>.CreateListOfSize(10).Build())
						: await ContactsBL.GetActivityQuestionsByTypeAsync(ActionParameters.GetInt("ActivityType"));

						return new ProcessActionResult
						{
							Status = true,
							Message = "",
							Data = new { activityQuestions }
						};
						
					}
				
				case GetContactsAssignmentInfoAction:
					{
						var idAgent = ActionParameters.GetString("idAgent");
						var startAssignedDate = ActionParameters.GetDateTimeOrNull("startDate");
						if (startAssignedDate == null)
						{
							startAssignedDate = DateTime.Now.AddDays(-30);
						}
						var endAssignedDate = ActionParameters.GetDateTimeOrNull("endDate");
						if (endAssignedDate == null)
						{
							endAssignedDate = DateTime.Now;
						}
						var recordsFrom = ActionParameters.GetInt("from");
						var recordsTo = ActionParameters.GetIntOrNull("to");
						var orderBy = ActionParameters.GetString("orderBy");
						var orderAscending = ActionParameters.GetBoolorNull("orderAscending") ?? false;

						var result = await ContactsBL.SearchContactsByAgentAndDateAssignedAsync(
														idAgent,
														(DateTime)startAssignedDate,
														(DateTime)endAssignedDate,
														recordsFrom,
														recordsTo,
														orderBy,
														orderAscending);
						return new ProcessActionResult
						{
							Status = true,
							Data = new
							{
								contacts = result.Item1,
								totalResults = result.Item2
							}
						};
					}
				case GetFollowUpContactsInfoAction:
					{
						var status = ActionParameters.GetString("status");
						var followUpToday = ActionParameters.GetBoolorNull("followUpToday") ?? true;
						var recordsFrom = ActionParameters.GetInt("from");
						var recordsTo = ActionParameters.GetIntOrNull("to");
						var orderBy = ActionParameters.GetString("orderBy");
						var orderAscending = ActionParameters.GetBoolorNull("orderAscending") ?? false;

						var result = ShouldMockData ? new Tuple<IEnumerable<ContactFollowUp>, int>(Builder<ContactFollowUp>.CreateListOfSize(10).Build(), 10)
													: await ContactsBL.SearchFollowUpContactsAsync(
																					status,
																					followUpToday,
																					recordsFrom,
																					recordsTo,
																					orderBy,
																					orderAscending);
						return new ProcessActionResult
						{
							Status = true,
							Data = new
							{
								contacts = result.Item1,
								totalResults = result.Item2
							}
						};
					}
                case GetWidgetsStatsInfo:
                    {
                        var result = ShouldMockData ? Builder<WidgetsStats>.CreateNew().Build()
                                                     : await ContactsBL.GetWidgetsStatsAsync();
                        return new ProcessActionResult
                        {
                            Status = true,
                            Data = new
                            {
                                widgetsStats = result
                            }
                        };

                    }
                default:
					throw new Exception($"Action implementation is missing for {action}.");
			}
		}
	}
}
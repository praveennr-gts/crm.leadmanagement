using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Entities.Common;
using Gabriels.CRM.BusinessLayer.Entities.Enums;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.LeadCore.Utilities;
using Gabriels.CRM.LeadManagement;
using Gabriels.CRM.ModuleContainer;
using LeadManagement.Utilities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using System.Web;
using System.Web.SessionState;
using Gabriels.CRM.BusinessLayer.Templates;
using Gabriels.CRM.BusinessLayer.Account;
using AuthenticationManager = Gabriels.CRM.LeadManagement.AuthenticationManager;
using Gabriels.CRM.BusinessLayer.Configuration;

namespace LeadManagement.ajax
{
	/// <summary>
	/// Summary description for EmailHandler
	/// </summary>
	public class EmailHandler : AjaxHandler, IReadOnlySessionState
	{
		private const string Email = "Email";
		private const string AddApprovalTaskEmail = "AddApprovalTaskEmail";
		private const string UpdateApprovalTaskEmail = "UpdateApprovalTaskEmail";
		private const string SaveCustomerAccountHealthSurvey = "SaveCustomerAccountHealthSurvey";
		private const string CreateDripMarketingWorkflowTask = "CreateDripMarketingWorkflowTask";
		private const string UpdateDripMarketingWorkflowTask = "UpdateDripMarketingWorkflowTask";
		private const string UpdateQueueDripEmail = "UpdateQueueDripEmail";
		public ITemplatesBL TemplatesBL { get; set; }
		public IAccountBL AccountBL { get; set; }
		
		/// <inheritdoc />
		public override async Task<ProcessActionResult> GetActionResult(string action)
		{
			var currentUser = AuthenticationManager.CurrentUser;
			var childContactsOnly = false;
			bool status;
			switch (action)
			{
				//TODO Confirm: are AddApprovalTaskEmail & UpdateApprovalTaskEmail being used anymore or could be removed?
				case Email:
				case AddApprovalTaskEmail:
				case UpdateApprovalTaskEmail:
				{
					var idAgents = (List<StringValue>) LeadManagementHelper.Deserialize(
										ActionParameters.GetString("idAgent", "[]"),
										typeof(List<StringValue>)) ?? new List<StringValue>();

					if (!AuthorizationManager.IsUserAuthorized(PermissionKey.SendEblastOnBehalfOfMultipleAgents)
						&& idAgents.Count > 1)
					{
						throw new AuthorizationException();
					}

					var authToken = currentUser.Token;
					if (idAgents.Count == 1 && currentUser.RecordType != RecordType.Agent)
					{
						var agentSelected = (await AccountBL.GetAgentsWithOrWithoutUserAccountsByAccountDataAsync(currentUser.IdAccount, idAgents[0].Value, null, 1)).Item1;

						if (agentSelected != null && agentSelected.Any())
						{
							authToken = agentSelected.FirstOrDefault().AuthenticationToken;
						}
					}

					var isQuickMessage = ActionParameters.GetBoolorNull("isQuickMessage") ?? false;
					var sendForApproval = !isQuickMessage &&
										(AuthorizationManager.IsUserAuthorized(PermissionKey.AqApprovalEmail) &&
										FeatureConfiguration.IsFeatureEnabled("enableApprovalQueue") ||
										string.Equals(action, AddApprovalTaskEmail,
											StringComparison.OrdinalIgnoreCase));
					var updateApprovalRequest = ActionParameters.GetInt("IdTask") > 0 &&
												FeatureConfiguration.IsFeatureEnabled("enableApprovalQueue") ||
												string.Equals(action, UpdateApprovalTaskEmail,
													StringComparison.OrdinalIgnoreCase);
					if (updateApprovalRequest)
					{
						sendForApproval = false;
					}

					if (ActionParameters.GetBoolorNull("isCrossMarketing") == true)
					{
						sendForApproval = false;
					}

					if ((string.IsNullOrEmpty(ActionParameters.GetString("idcontacts")) &&
						string.IsNullOrEmpty(ActionParameters.GetString("idstatusgroups")) &&
						string.IsNullOrEmpty(ActionParameters.GetString("idtaggroups")) &&
						string.IsNullOrEmpty(ActionParameters.GetString("idleadtypegroups")) &&
						string.IsNullOrEmpty(ActionParameters.GetString("idcontacttypegroups"))))
					{
						HandleError((int) HttpStatusCode.InternalServerError, "Invalid call");
						break;
					}

					string scheduledDateTime = null;
					if (ActionParameters.Exists("schedulecalendar") &&
						!string.IsNullOrEmpty(ActionParameters.GetString("calendardate")))
					{
						scheduledDateTime = string.Format("{0} {1}",
							ActionParameters.GetString("calendardate"),
							ActionParameters.GetString("calendartime"));
					}

					var bodyNoContactRender = string.IsNullOrEmpty(ActionParameters.GetString("body"))
						? string.Empty
						: ActionParameters.GetString("body");
					var idRecords = string.IsNullOrEmpty(ActionParameters.GetString("idRecords"))
						? string.Empty
						: ActionParameters.GetString("idRecords");
					var numberOfRecipients = ActionParameters.GetIntOrNull("numberofrecipients") == null
						? 0
						: ActionParameters.GetInt("numberofrecipients");
					if (ActionParameters.Exists("childContactsOnly"))
					{
						childContactsOnly = ActionParameters.GetBool("childContactsOnly");
					}

					var subject = string.IsNullOrEmpty(ActionParameters.GetString("Subject"))
						? "No Subject"
						: ActionParameters.GetString("Subject");
					var cc = ActionParameters.GetString("DefaultCC");
					var bcc = ActionParameters.GetString("DefaultBCC");
					var from = string.Empty;
					var idEmailTemplate = -1;
					if (ActionParameters.Exists("idtemplate"))
					{
						idEmailTemplate = ActionParameters.GetInt("idtemplate");

						var emailTemplate = await TemplatesBL.GetEmailTemplateByIdAsync(ActionParameters.GetInt("idtemplate"));
						var dbTemplate = emailTemplate != null ? new Template(emailTemplate) : null;
						if (dbTemplate != null)
						{
							from = dbTemplate.DefaultFrom;
						}
					}

					var activityComments = string.Format("Subject: [{0}]{1}", subject,
						string.IsNullOrEmpty(ActionParameters.GetString("idlistings"))
							? string.Empty
							: $" --- Listings: [{ActionParameters.GetString("idlistings")}]");

					var postToYapmo = FeatureConfiguration.IsFeatureEnabled("enableYapmoIntegration") &&
									ActionParameters.Exists("postToYapmo") &&
									ActionParameters.GetBool("postToYapmo");
					var campaignName = ActionParameters.GetString("campaignname");
					if (string.IsNullOrEmpty(campaignName))
					{
						var timezoneBL = Container.Resolve<ITimeZoneBL>();
						campaignName = string.Format("[{0}]{1}", subject,
							timezoneBL.ConvertDateTimeToString(
								timezoneBL.ConvertToLocalDateTime(DateTime.Now,
									AuthenticationManager.CurrentUser.UTCOffsetMinutes),
								"M/d/yyyy"));
					}

					var campaignId = CampaignController.AddMassEmailCampaign(
						campaignName, idEmailTemplate, bodyNoContactRender, subject, postToYapmo);
					var totalRecipientsCount = ActionParameters.GetIntOrNull("totalRecipientsCount");

						var result = new ProcessActionResult()
					{
						Status = false
					};

					
					if (sendForApproval)
					{
						var idTask = ProjectTaskController.AddApprovalTaskEmail(
							ActionParameters.GetString("idcontacts", string.Empty),
							idEmailTemplate,
							ActionParameters.GetString("idstatusgroups", string.Empty),
							ActionParameters.GetString("idtaggroups", string.Empty),
							ActionParameters.GetString("idleadtypegroups", string.Empty),
							ActionParameters.GetString("idcontacttypegroups", string.Empty),
							authToken,
							campaignId,
							activityComments,
							bodyNoContactRender,
							subject,
							from,
							cc,
							bcc,
							idRecords,
							childContactsOnly);
						if (idTask > 0)
						{
							result.Status = true;
							result.Data = new {idTask};
						}
					}
					else if (updateApprovalRequest)
					{
						//call procedure to save existing approval request
						result.Status = ProjectTaskController.UpdateApprovalTaskEmail(
							currentUser.IdAppUser,
							ActionParameters.GetInt("idtask"),
							ActionParameters.GetString("idcontacts", string.Empty),
							ActionParameters.GetString("idstatusgroups", string.Empty),
							ActionParameters.GetString("idtaggroups", string.Empty),
							ActionParameters.GetString("idleadtypegroups", string.Empty),
							ActionParameters.GetString("idcontacttypegroups", string.Empty),
							bodyNoContactRender,
							subject,
							from,
							cc,
							bcc);
					}
					else
					{
						PushDripCampaignQueue(currentUser,
							totalRecipientsCount,
							ActionParameters.GetString("idcontacts", string.Empty),
							idEmailTemplate,
							ActionParameters.GetString("idstatusgroups", string.Empty),
							ActionParameters.GetString("idtaggroups", string.Empty),
							ActionParameters.GetString("idleadtypegroups", string.Empty),
							ActionParameters.GetString("idcontacttypegroups", string.Empty),
							campaignId,
							activityComments,
							bodyNoContactRender,
							subject,
							from,
							cc,
							bcc,
							idRecords,
							scheduledDateTime,
							numberOfRecipients,
							idAgents,
							childContactsOnly,
							authToken,
							ActionParameters.GetBoolorNull("excludeUnengagedContacts"));
						result.Status = true;
					}

					return result;
				}

				case SaveCustomerAccountHealthSurvey:
				{
					var surveyTemplate = new Template(await TemplatesBL.GetEmailTemplateByIdAsync(188)); //SPECIAL 
					PushDripCampaignQueue(currentUser,
					0,
					ActionParameters.GetString("IdContact"),
						188,
						string.Empty,
						string.Empty,
						string.Empty,
						string.Empty,
						0,
						ActionParameters.GetString("SurveyResponse"),
						surveyTemplate.Body.Replace("{{SurveyResponse}}",
							ActionParameters.GetString("SurveyResponse")),
						surveyTemplate.Subject,
						surveyTemplate.DefaultFrom,
						surveyTemplate.DefaultCC,
						surveyTemplate.DefaultBCC,
						string.Empty,
						string.Empty,
						0,
						new List<StringValue>(),
						true);
					status = LeadController.SaveCustomerAccountHealthSurvey(ActionParameters.GetInt("IdLead"),
						ActionParameters.GetInt("RatingOverall"),
						ActionParameters.GetString("CommentsOverall"),
						ActionParameters.GetInt("RatingAffinity"),
						ActionParameters.GetString("CommentsAffinity"),
						ActionParameters.GetInt("RatingXcelerate"),
						ActionParameters.GetString("CommentsXcelerate"),
						ActionParameters.GetInt("RatingCustomerService"),
						ActionParameters.GetString("CommentsCustomerService")
					);

					return new ProcessActionResult
					{
						Status = status,
						Message = status ? string.Empty : "Error Saving Customer Account Health Survey",
						Data = null
					};
				}

				case CreateDripMarketingWorkflowTask:
				{
					var idDripMarketingWorkflowTask = CampaignController.CreateDripMarketingWorkflowTask(
						ActionParameters.GetInt("IdDripMarketingWorkflow"),
						ActionParameters.GetInt("TaskType"),
						ActionParameters.Exists("DelayUnit") ? ActionParameters.GetInt("DelayUnit") : -1,
						ActionParameters.Exists("DelayValue") ? ActionParameters.GetInt("DelayValue") : -1,
						ActionParameters.GetString("ScheduledDate"),
						ActionParameters.GetString("WorkflowTaskDescription"),
						ActionParameters.GetString("Email_Subject"),
						ActionParameters.GetString("Email_Body"),
						ActionParameters.GetString("CalendarEvent_Title"),
						ActionParameters.GetString("CalendarEvent_Description"));

					return new ProcessActionResult
					{
						Status = idDripMarketingWorkflowTask > 0,
						Data = new {id = idDripMarketingWorkflowTask},
						Message =
							idDripMarketingWorkflowTask > 0
								? "Success Creating Drip Workflow Task"
								: "Error Creating Drip Workflow Task"
					};
				}

				case UpdateDripMarketingWorkflowTask:
				{
					var statusUpdateTask = CampaignController.UpdateDripMarketingWorkflowTask(
						ActionParameters.GetInt("IdDripMarketingWorkflow"),
						ActionParameters.GetInt("IdDripMarketingWorkflowTask"),
						ActionParameters.GetInt("TaskType"),
						ActionParameters.Exists("DelayUnit") ? ActionParameters.GetInt("DelayUnit") : -1,
						ActionParameters.Exists("DelayValue") ? ActionParameters.GetInt("DelayValue") : -1,
						ActionParameters.GetString("ScheduledDate"),
						ActionParameters.GetString("WorkflowTaskDescription"),
						ActionParameters.GetString("Email_Subject"),
						ActionParameters.GetString("Email_Body"),
						ActionParameters.GetString("CalendarEvent_Title"),
						ActionParameters.GetString("CalendarEvent_Description"));

					return new ProcessActionResult
					{
						Status = statusUpdateTask,
						Data = null,
						Message = statusUpdateTask
							? "Success Updating Drip Workflow Task"
							: "Error Updating Drip Workflow Task"
					};
				}

				case UpdateQueueDripEmail:
				{
					status = CampaignController.UpdateQueueDripEmail(ActionParameters.GetInt("IdDripEmail"),
						ActionParameters.GetString("Subject"), ActionParameters.GetString("Body"));

					return new ProcessActionResult
					{
						Status = status,
						Message = status ? string.Empty : "Error updating pending drip email",
						Data = null
					};
				}

				default:
				{
					throw new Exception($"Action implementation is missing for {action}.");
				}
			}

			if (!HttpContext.Current.Response.IsClientConnected)
			{
				return new ProcessActionResult
				{
					Status = false,
					Message = "Error Processing Email - Client is not connected."
				};
			}

			return new ProcessActionResult
			{
				Status = false,
				Message = "Error Processing Email."
			};
		}

		private void PushDripCampaignQueue(ApplicationUser currentUser,
			int? totalRecipientsCount,
			string idContacts,
			int idEmailTemplate,
			string idStatusGroups,
			string idTagGroups,
			string idLeadTypeGroups,
			string idContactTypeGroups,
			int idCampaign,
			string activityComments,
			string body, string subject, string from, string cc, string bcc,
			string idRecords, string scheduledDateTime, int numberOfRecipients,
			List<StringValue> idAgents,
			bool includeChildrenContactsOnly = false,
			string agentAuthenticationToken = null,
			bool? excludeUnengagedContacts = null)
		{
			var parameters = new List<SqlParameter>
			{
				new SqlParameter("@IdAppUser", currentUser.IdAppUser),
				new SqlParameter("@TotalRecipientsCount", totalRecipientsCount),
				new SqlParameter("@IdContacts", idContacts),
				new SqlParameter("@IdStatusGroups", idStatusGroups),
				new SqlParameter("@IdTagGroups", idTagGroups),
				new SqlParameter("@IdLeadTypeGroups", idLeadTypeGroups),
				new SqlParameter("@idContactTypeGroups", idContactTypeGroups),
				new SqlParameter("@AuthenticationToken", string.IsNullOrEmpty(agentAuthenticationToken)
					? currentUser.Token
					: agentAuthenticationToken),
				new SqlParameter("@IdCampaign", Convert.ToInt32(idCampaign)),
				new SqlParameter("@ActivityComments", activityComments),
				new SqlParameter("@Body", body),
				new SqlParameter("@BCCAddress", bcc),
				new SqlParameter("@Subject", subject),
				new SqlParameter("@FromAddress", from),
				new SqlParameter("@CCAddress", cc),
				new SqlParameter("@IdRecords", idRecords),
				new SqlParameter("@IncludeChildrenContactsOnly", includeChildrenContactsOnly ? "Y" : "N")
			};


			if (idAgents != null && idAgents.Count > 0)
			{
				var dtIdAgents = LeadManagementHelper.ConvertToDataTable(idAgents);
				var agentsParameter = new SqlParameter("@IdAgent", dtIdAgents) {SqlDbType = SqlDbType.Structured};
				parameters.Add(agentsParameter);
			}

			if (!string.IsNullOrEmpty(scheduledDateTime))
			{
				var timezoneBL = Container.Resolve<ITimeZoneBL>();
				parameters.Add(new SqlParameter("@ScheduledDateTime",
					timezoneBL.ConvertToServerTimeZone(timezoneBL.ConvertStringToDateTime(scheduledDateTime),
						currentUser.UTCOffsetMinutes)));
			}

			if (numberOfRecipients > 5 && Convert.ToInt32(idCampaign) > 0 &&
				FeatureConfiguration.IsFeatureEnabled("enableMassEmailAudit"))
			{
				parameters.Add(new SqlParameter("@ProcessStatus", 100));
			}

			if (idEmailTemplate > 0)
			{
				parameters.Add(new SqlParameter("@IdEmailTemplate", idEmailTemplate));
			}

			if (excludeUnengagedContacts.HasValue && excludeUnengagedContacts.Value)
			{
				parameters.Add(new SqlParameter("@ExcludeUnengagedContacts", excludeUnengagedContacts));
			}

			var parametersValues = string.Join(",", parameters.Select(sqlParameter =>
					string.Format("{0}='{1}',", sqlParameter.ParameterName,
						(sqlParameter.Value != null) ? sqlParameter.Value.ToString() : "null"))
				.ToArray());

			try
			{
				int rowsAffected;
				//TODO Check: Co-variant array conversion from SqlParameter[] to IDataParameter[] can cause run-time exception on write operation.
				DbHelperSQL.RunProcedure("usp_Utility_PushDripCampaignQueue", parameters.ToArray(), out rowsAffected);
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException($"QueueDripCampaignQueue [{parametersValues}] ", ex));
			}
		}
	}
}
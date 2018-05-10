using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Net;
using Gabriels.CRM.LeadCore.Utilities;
using Gabriels.CRM.LeadManagement;
using System.Linq;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Entities.Enums;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.ModuleContainer;
using LeadManagement.Utilities;
using Template = Gabriels.CRM.LeadManagement.Template;
using AuthenticationManager = Gabriels.CRM.LeadManagement.AuthenticationManager;

namespace LeadManagement.Includes.ajax
{
    public class email : BaseAjaxPage
    {

        protected void Page_Load(object Sender, EventArgs E)
        {
	        var currentUser = AuthenticationManager.CurrentUser;

			bool childContactsOnly = false;
            bool status = false; 
            switch (Action)
            {
                #region XcelerateConnectSendLink
                case PageAction.XcelerateConnectSendLink:
                    {
                        int idlead = ActionParameters.GetInt("idlead");

                        Lead lead = LeadController.GetLead(idlead);
                        if (lead != null)
                        {
                            string connectUrl = LeadManagementHelper.XcelerateConnectUrl + "?token=" + lead.RecommendedLeadToken;

                            Template dbtemplate = TemplateController.GetNotificationTemplate(30);
                            string body = dbtemplate.Body.Replace("@XcelerateConnectUrl@", connectUrl);

                            PushDripCampaignQueue(currentUser,
                                 Convert.ToString(lead.IdContact),
                                 30,
                                 "",
                                 "",
                                 "",
                                 "",
                                 0,
                                 "XcelerateConnect link has been sent",
                                 body,
                                 "XcelerateConnect - Recommended Listings",
                                 "",
                                 "",
                                 "",
                                 "",
                                 "",
                                 0,
                                 false);
                            ProcessActionResult result = new ProcessActionResult() { Status = true };
                            Response.Write(LeadManagementHelper.Serialize(result));

                        }
                        else
                        {
                            //set error 500
                            HandleError((int)HttpStatusCode.InternalServerError, "Unauthorized lead");
                        }

                        break;
                    }
                #endregion
                #region Email
                case PageAction.Email:
                case PageAction.AddApprovalTaskEmail:
                    {
                        bool sendForApproval = (AuthorizationManager.IsUserAuthorized(PermissionKey.AqApproval) &&
                            FeatureConfiguration.IsFeatureEnabled("enableApprovalQueue")) ||
                            Action == PageAction.AddApprovalTaskEmail;

                        bool updateApprovalRequest = (ActionParameters.GetInt("IdTask") > 0
							&& FeatureConfiguration.IsFeatureEnabled("enableApprovalQueue")) ||
                            Action == PageAction.UpdateApprovalTaskEmail;

                        if (updateApprovalRequest) sendForApproval = false;

                        if ((String.IsNullOrEmpty(ActionParameters.GetString("idcontacts")) &&
                               String.IsNullOrEmpty(ActionParameters.GetString("idstatusgroups")) &&
                               String.IsNullOrEmpty(ActionParameters.GetString("idtaggroups")) &&
                               String.IsNullOrEmpty(ActionParameters.GetString("idleadtypegroups")) &&
                               String.IsNullOrEmpty(ActionParameters.GetString("idgroups"))))
                        {
                            HandleError((int)HttpStatusCode.InternalServerError, "Invalid call");
                            return;
                        }
                        string scheduledDateTime = null;
                        if (ActionParameters.Exists("schedulecalendar") && !String.IsNullOrEmpty(ActionParameters.GetString("calendardate")))
                        {

                            scheduledDateTime = ActionParameters.GetString("calendardate") + " " + ActionParameters.GetString("calendartime");
                        }

                        string bodyNoContactRender = String.IsNullOrEmpty(ActionParameters.GetString("body"))
                                                     ? ""
                                                     : ActionParameters.GetString("body");
                        string idRecords = String.IsNullOrEmpty(ActionParameters.GetString("idRecords"))
                                                     ? ""
                                                     : ActionParameters.GetString("idRecords");
                        int numberofrecipients = ActionParameters.GetIntOrNull("numberofrecipients") == null
                                                      ? 0
                                                      : ActionParameters.GetInt("numberofrecipients");
                        if (ActionParameters.Exists("childContactsOnly"))
                            childContactsOnly = ActionParameters.GetBool("childContactsOnly");


                        string subject = String.IsNullOrEmpty(ActionParameters.GetString("Subject")) ? "No Subject" : ActionParameters.GetString("Subject");
                        string cc = ActionParameters.GetString("DefaultCC");
                        string bcc = ActionParameters.GetString("DefaultBCC");
                        string from = "";
                        int idtemplate = -1;
                        if (ActionParameters.Exists("idtemplate"))
                        {
                            idtemplate = ActionParameters.GetInt("idtemplate");
                            Template dbtemplate = TemplateController.GetTemplate(ActionParameters.GetInt("idtemplate"));

                            if (dbtemplate != null)
                            {
                                from = dbtemplate.DefaultFrom;
                            }
                        }
                        string activityComments = String.Format("Subject: [{0}]{1}",
                                                                    subject,
                                                                    String.IsNullOrEmpty(
                                                                        ActionParameters.GetString("idlistings"))
                                                                        ? ""
                                                                        : String.Format(" --- Listings: [{0}]",
                                                                                        ActionParameters.GetString(
                                                                                            "idlistings")));

                        int campaignId = 0;
						bool postToYapmo = FeatureConfiguration.IsFeatureEnabled("enableYapmoIntegration") && ActionParameters.GetBool("postToYapmo");
                        if (ActionParameters.Exists("savecampaign") &&
                            ActionParameters.GetString("savecampaign") == "on" &&
                            !String.IsNullOrEmpty(ActionParameters.GetString("campaignname")))
                        {
                            campaignId =
							CampaignController.AddMassEmailCampaign(ActionParameters.GetString("campaignname"), idtemplate, bodyNoContactRender, subject, postToYapmo);
                        }
                        else if (numberofrecipients > 5 && FeatureConfiguration.IsFeatureEnabled("enableMassEmailAudit"))
                        {
							var timezoneBL = Container.Resolve<ITimeZoneBL>();
							string campaignName = "[" + subject + "]" + timezoneBL.ConvertDateTimeToString(timezoneBL.ConvertToLocalDateTime(DateTime.Now, AuthenticationManager.CurrentUser.UTCOffsetMinutes), "M/d/yyyy");
                            campaignId =
							CampaignController.AddMassEmailCampaign(campaignName, idtemplate, bodyNoContactRender, subject, postToYapmo);
                        }
                        string auth_token = currentUser.Token;



                        if (!String.IsNullOrEmpty(ActionParameters.GetString("idagent")) &&
                            currentUser.RecordType != RecordType.Agent)
                        {
                            AgentInfo agentSelected =
                                UserController.GetRegisteredAgents().FirstOrDefault(A => A.AgentId == ActionParameters.GetString("idagent"));

                            if (agentSelected != null)
                            {
                                auth_token = agentSelected.Token;
                            }
                        }

                        ProcessActionResult result = new ProcessActionResult() { Status = false };
                       
                        if (sendForApproval)
                        {
                            int idTask = ProjectTaskController.AddApprovalTaskEmail(
                                   ActionParameters.GetString("idcontacts", ""),
                                   idtemplate,
                                    ActionParameters.GetString("idstatusgroups", ""),
                                    ActionParameters.GetString("idgroups", ""),
                                    ActionParameters.GetString("idtaggroups", ""),
                                    ActionParameters.GetString("idleadtypegroups", ""),
                                    auth_token,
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
                                result.Data = new { idTask };

                            }

                        }
                        else if (updateApprovalRequest)
                        {
                            //call procedure to save existion approval request
                            result.Status = ProjectTaskController.UpdateApprovalTaskEmail(
                                    currentUser.IdAppUser,
                                    ActionParameters.GetInt("idtask"),
                                    ActionParameters.GetString("idcontacts", ""),
                                    ActionParameters.GetString("idstatusgroups", ""),
                                    ActionParameters.GetString("idgroups", ""),
                                    ActionParameters.GetString("idtaggroups", ""),
                                    ActionParameters.GetString("idleadtypegroups", ""),
                                    bodyNoContactRender,
                                    subject,
                                    from,
                                    cc,
                                    bcc);
                        }
                        else
                        {
                            PushDripCampaignQueue(currentUser,
                                   ActionParameters.GetString("idcontacts", ""),
                                   idtemplate,
                                    ActionParameters.GetString("idstatusgroups", ""),
                                    ActionParameters.GetString("idgroups", ""),
                                    ActionParameters.GetString("idtaggroups", ""),
                                    ActionParameters.GetString("idleadtypegroups", ""),
                                    campaignId,
                                    activityComments,
                                    bodyNoContactRender,
                                    subject,
                                    from,
                                    cc,
                                    bcc,
                                    idRecords,
                                    scheduledDateTime,
                                    numberofrecipients,
                                    childContactsOnly,
                                    auth_token);

                            result.Status = true;
                           
                        }
                        Response.Write(LeadManagementHelper.Serialize(result));
                        break;
                    }
                #endregion
                #region SaveCustomerAccountHealthSurvey
                //Template surveyTemplate = GetTemplate(188); //hardcoded special template both the dev and gts have the same id for the template

                //    List<SqlParameter> parameters = new List<SqlParameter>
                //                        {
                //                            new SqlParameter("@IdContacts", Parameters.GetInt("IdContact")),
                //                            new SqlParameter("@IdStatusGroups", ""),
                //                            new SqlParameter("@IdContactGroups", ""),
                //                            new SqlParameter("@IdTagGroups", ""),
                //                            new SqlParameter("@IdLeadTypeGroups", ""),
                //                            new SqlParameter("@AuthenticationToken", this.Token),
                //                            new SqlParameter("@Body", surveyTemplate.Body.Replace("{{SurveyResponse}}",Parameters.GetString("SurveyResponse"))),
                //                            new SqlParameter("@BCCAddress", surveyTemplate.DefaultBCC),
                //                            new SqlParameter("@Subject", surveyTemplate.Subject),
                //                            new SqlParameter("@FromAddress", surveyTemplate.DefaultFrom),
                //                            new SqlParameter("@CCAddress", surveyTemplate.DefaultCC ),
                //                            new SqlParameter("@IncludeChildrenContactsOnly", "Y")
                //                        };
                //    string parametersValues = String.Join(",", parameters.Select(P => String.Format("{0}='{1}',", P.ParameterName, (P.Value != null) ? P.Value.ToString() : "null")).ToArray());

                //    try
                //    {
                //        int rowsAffected = 0;
                //        DbHelperSQL.RunProcedure("usp_Utility_PushDripCampaignQueue", parameters.ToArray(), out rowsAffected);
                //    }
                //    catch (Exception ex)
                //    {
                //        ExceptionLogger.LogException(new CRMException(String.Format("Survey Drip Email  [{0}] ", parametersValues), ex));
                //    }

                case PageAction.SaveCustomerAccountHealthSurvey:
                    {

                        Template surveyTemplate = TemplateController.GetTemplate(188); //SPECIAL 
                        Lead lead = LeadController.GetLead(ActionParameters.GetInt("idlead"));
                        PushDripCampaignQueue(currentUser, ActionParameters.GetString("IdContact"),
                                                188,
                                                "",
                                                "",
                                                "",
                                                "",
                                                0,
                                                ActionParameters.GetString("SurveyResponse"),
                                                surveyTemplate.Body.Replace("{{SurveyResponse}}",
                                                ActionParameters.GetString("SurveyResponse")),
                                                surveyTemplate.Subject,
                                                surveyTemplate.DefaultFrom,
                                                surveyTemplate.DefaultCC,
                                                surveyTemplate.DefaultBCC,
                                                "",
                                                "",
                                                0,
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

                        ProcessActionResult actionResult   = new ProcessActionResult
						{
							Status = status,
							Message = status ? "" : "Error Saving Customer Account Health Survey",
							Data = null
						};
                        
                        Response.Write(LeadManagementHelper.Serialize(actionResult));
                        break;
                    }

                #endregion
                #region CreateDripMarketingWorkflowTask and UpdateDripMarketingWorkflowTask
                case PageAction.CreateDripMarketingWorkflowTask:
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

                        ProcessActionResult actionResult =  new ProcessActionResult
                        {
                            Status = idDripMarketingWorkflowTask > 0,
                            Data = new { id = idDripMarketingWorkflowTask },
                            Message =
                                idDripMarketingWorkflowTask > 0 ? "Success Creating Drip Workflow Task" : "Error Creating Drip Workflow Task"
                        };
                        
                        Response.Write(LeadManagementHelper.Serialize(actionResult));
                        break;
                    }
                case PageAction.UpdateDripMarketingWorkflowTask:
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

                        ProcessActionResult actionResult = new ProcessActionResult
                        {
                            Status = statusUpdateTask,
                            Data = null,
                            Message = statusUpdateTask ? "Success Updating Drip Workflow Task" : "Error Updating Drip Workflow Task"
                        };
                        Response.Write(LeadManagementHelper.Serialize(actionResult));
                        break;

                    }
                case PageAction.UpdateQueueDripEmail:
                    {
                        status = CampaignController.UpdateQueueDripEmail(ActionParameters.GetInt("IdDripEmail"),
                            ActionParameters.GetString("Subject"), ActionParameters.GetString("Body"));

                        ProcessActionResult actionResult  = new ProcessActionResult
                        {
                            Status = status,
                            Message = status ? "" : "Error updating pending drip email",
                            Data = null
                        };
                        
                        String returnValue = LeadManagementHelper.Serialize(actionResult);
                        returnValue = returnValue.Trim();
                        Response.Write(returnValue);
                        break;
                    }

                    #endregion

            }
        }

        private void PushDripCampaignQueue(ApplicationUser currentUser,
                                            string IdContacts,
                                            int IdEmailTemplate,
                                            string IdStatusGroups,
                                            string IdContactGroups,
                                            string IdTagGroups,
                                            string IdLeadTypeGroups,
                                            int IdCampaign,
                                            string ActivityComments,
                                            string Body,
                                            string Subject,
                                            string From,
                                            string CC,
                                            string BCC,
                                            string IdRecords,
                                            string ScheduledDateTime,
                                            int NumberOfReciepients,
                                            bool IncludeChildrenContactsOnly = false,
                                            string AgentAuthenticationToken = null)
        {
            List<SqlParameter> parameters = new List<SqlParameter>
                                            {
                                                new SqlParameter("@IdAppUser", currentUser.IdAppUser),
                                                new SqlParameter("@IdContacts", IdContacts),
                                                new SqlParameter("@IdStatusGroups", IdStatusGroups),
                                                new SqlParameter("@IdContactGroups", IdContactGroups),
                                                new SqlParameter("@IdTagGroups", IdTagGroups),
                                                new SqlParameter("@IdLeadTypeGroups", IdLeadTypeGroups),
                                                new SqlParameter("@AuthenticationToken", String.IsNullOrEmpty(AgentAuthenticationToken)?currentUser.Token:AgentAuthenticationToken),
                                                new SqlParameter("@IdCampaign", Convert.ToInt32(IdCampaign)),
                                                new SqlParameter("@ActivityComments", ActivityComments),
                                                new SqlParameter("@Body", Body),
                                                new SqlParameter("@BCCAddress", BCC),
                                                new SqlParameter("@Subject", Subject),
                                                new SqlParameter("@FromAddress", From),
                                                new SqlParameter("@CCAddress", CC ),
                                                new SqlParameter("@IdRecords", IdRecords),
                                                new SqlParameter("@IncludeChildrenContactsOnly", IncludeChildrenContactsOnly? "Y":"N")
                                            };
            if (!String.IsNullOrEmpty(ScheduledDateTime))
            {
				var timezoneBL = Container.Resolve<ITimeZoneBL>();
				parameters.Add(new SqlParameter("@ScheduledDateTime", timezoneBL.ConvertToServerTimeZone(timezoneBL.ConvertStringToDateTime(ScheduledDateTime), currentUser.UTCOffsetMinutes)));
            }
            if (NumberOfReciepients > 5 && FeatureConfiguration.IsFeatureEnabled("enableMassEmailAudit") && Convert.ToInt32(IdCampaign) > 0)
            {
                parameters.Add(new SqlParameter("@ProcessStatus", 100));
            }
            if (IdEmailTemplate > 0)
            {
                parameters.Add(new SqlParameter("@IdEmailTemplate", IdEmailTemplate));
            }

            string parametersValues = String.Join(",", parameters.Select(P => String.Format("{0}='{1}',", P.ParameterName, (P.Value != null) ? P.Value.ToString() : "null")).ToArray());
            try
            {
                int rowsAffected = 0;
                DbHelperSQL.RunProcedure("usp_Utility_PushDripCampaignQueue", parameters.ToArray(), out rowsAffected);

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("QueueDripCampaignQueue [{0}] ", parametersValues), ex));
            }
        }


    }


}






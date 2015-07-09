using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Net;
using System.Net.Mail;
using System.Text.RegularExpressions;
using Gabriels.CRM.LeadCore.Exceptions;
using Gabriels.CRM.LeadCore.Utilities;
using Gabriels.CRM.LeadManagement;
using System.Linq;
using Template = Gabriels.CRM.LeadManagement.Template;

namespace LeadManagement.Includes.ajax
{
    public class email : BaseAjaxPage
    {
        protected void Page_Load(object Sender, EventArgs E)
        {
            bool childContactsOnly = false;
            switch (Action)
            {
              #region XcelerateConnectSendLink
                case PageAction.XcelerateConnectSendLink:
                    {
                       int idlead = ActionParameters.GetInt("idlead");
                       
                       Lead lead = curLoginUser.GetLead(idlead);
                       if (lead != null)
                       {
                           string connectUrl = LeadManagementHelper.XcelerateConnectUrl + "?token=" + lead.RecommendedLeadToken;
                           
                           Template dbtemplate = TemplateController.GetNotificationTemplate(30);
                           string body = dbtemplate.Body.Replace("@XcelerateConnectUrl@", connectUrl);
                           
                           PushDripCampaignQueue(
                                Convert.ToString(lead.IdContact),
                                "",
                                "",
                                "",
                                "",
                                curLoginUser.Token,
                                0,
                                "XcelerateConnect link has been sent",
                                body,
                                "XcelerateConnect - Recommended Listings",
                                "",
                                "", 
                                "",
                                "",
                                "",
                                false);
                           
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
                {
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

                    string body = String.IsNullOrEmpty(ActionParameters.GetString("body"))
                                                 ? ""
                                                 : ActionParameters.GetString("body");
                    string bodyNoContactRender = String.IsNullOrEmpty(ActionParameters.GetString("bodyNoContactRender"))
                                                 ? ""
                                                 : ActionParameters.GetString("bodyNoContactRender");
                    string idRecords = String.IsNullOrEmpty(ActionParameters.GetString("idRecords"))
                                                 ? ""
                                                 : ActionParameters.GetString("idRecords");

                    if (ActionParameters.Exists("childContactsOnly"))
                            childContactsOnly = ActionParameters.GetBool("childContactsOnly");
                        
                    
                        string subject = ActionParameters.GetString("Subject");
                        string cc = ActionParameters.GetString("DefaultCC");
                        string bcc = ActionParameters.GetString("DefaultBCC");

                        string templateName = "[Blank]";
                        Template dbtemplate = curLoginUser.GetTemplate(ActionParameters.GetInt("idtemplate"));
                        string from = "";
                        if (dbtemplate != null)
                        {
                            templateName = dbtemplate.Name;
                            from = dbtemplate.DefaultFrom;
                        }

                        string activityComments = String.Format("Template: [{0}]{1}",
                                                                templateName,
                                                                String.IsNullOrEmpty(
                                                                    ActionParameters.GetString("idlistings"))
                                                                    ? ""
                                                                    : String.Format(" --- Listings: [{0}]",
                                                                                    ActionParameters.GetString(
                                                                                        "idlistings")));


                        int campaignId = 0;
                        if (!String.IsNullOrEmpty(ActionParameters.GetString("campaignname")))
                        {
                            campaignId =
                            curLoginUser.AddMassEmailCampaign(ActionParameters.GetString("campaignname"), body, subject);
                        }
                    string auth_token = curLoginUser.Token;

                    if (String.IsNullOrEmpty(ActionParameters.GetString("idcontacts")) && 
                        !String.IsNullOrEmpty(ActionParameters.GetString("idagent")) &&
                        curLoginUser.UserType == UserType.Broker )
                    {
                        AgentInfo agentSelected =
                            curLoginUser.GetRegisteredAgents().FirstOrDefault(A => A.AgentId == ActionParameters.GetString("idagent"));
                        //ask Brian

                        if(agentSelected != null)
                        {
                            auth_token = agentSelected.Token; 
                        }
                    }
                    PushDripCampaignQueue(
                                ActionParameters.GetString("idcontacts"),
                                ActionParameters.GetString("idstatusgroups"),
                                ActionParameters.GetString("idgroups"),
                                ActionParameters.GetString("idtaggroups"),
                                ActionParameters.GetString("idleadtypegroups"),
                                auth_token,
                                campaignId,
                                activityComments,
                                bodyNoContactRender,
                                subject,
                                from,
                                cc, 
                                bcc,
                                idRecords,
                                scheduledDateTime,
                                childContactsOnly);
                       
                        break;
                }
                #endregion
            }
            
        }
        private void PushDripCampaignQueue( string IdContacts,
                                            string IdStatusGroups,
                                            string IdContactGroups,
                                            string IdTagGroups,
                                            string IdLeadTypeGroups,
                                            string AuthenticationToken,
                                            int IdCampaign,
                                            string ActivityComments,
                                            string Body,
                                            string Subject,
                                            string From,
                                            string CC,
                                            string BCC,
                                            string IdRecords,
                                            string ScheduledDateTime, 
                                            bool IncludeChildrenContactsOnly = false)
        {
            if(!String.IsNullOrEmpty(ScheduledDateTime))
            {
                try
                {
                    DateTime scheduled = Convert.ToDateTime(ScheduledDateTime);
                }
                catch (Exception ex)
                {
                    ScheduledDateTime = null;
                }
            }
            
            
            List<SqlParameter> parameters = new List<SqlParameter>
                                            {
                                                new SqlParameter("@IdContacts", IdContacts),
                                                new SqlParameter("@IdStatusGroups", IdStatusGroups),
                                                new SqlParameter("@IdContactGroups", IdContactGroups),
                                                new SqlParameter("@IdTagGroups", IdTagGroups),
                                                new SqlParameter("@IdLeadTypeGroups", IdLeadTypeGroups),
                                                new SqlParameter("@AuthenticationToken", AuthenticationToken),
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
            if(!String.IsNullOrEmpty(ScheduledDateTime))
            {
                parameters.Add(new SqlParameter("@ScheduledDateTime", ScheduledDateTime));
            }
            string parametersValues = String.Join(",", parameters.Select(P => String.Format("{0}='{1}',", P.ParameterName, (P.Value!=null)?P.Value.ToString():"null")).ToArray());
            try
            {
                int rowsAffected = 0;
                DbHelperSQL.RunProcedure("usp_Utility_PushDripCampaignQueue", parameters.ToArray(), out rowsAffected);

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("QueueDripCampaignQueue [{0}] ", parametersValues), ex));
            }

            ProcessActionResult result = new ProcessActionResult() { Status = true };
            Response.Write(LeadManagementHelper.Serialize(result));

        }
       

    }
    
   
} 






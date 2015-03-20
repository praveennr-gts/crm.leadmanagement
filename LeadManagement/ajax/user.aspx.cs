using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Mail;
using Gabriels.CRM.LeadCore.Exceptions;
using Gabriels.CRM.LeadCore.Utilities;
using Gabriels.CRM.LeadManagement;

namespace LeadManagement.Includes.ajax
{
    public class user : BaseAjaxPage
    {
        protected void Page_Load(object Sender, EventArgs E)
        {
            String returnValue = "";
            ProcessActionResult actionResult;
            switch (Action)
            {
                case PageAction.GetAgentContactInfo:
                    {
                        actionResult = new ProcessActionResult { Status = true, Data = new { agentContactInfo = curLoginUser.RenderContext } };
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;
                    }
                case PageAction.ViewAll:
                    {
                        
                        actionResult = new ProcessActionResult {Status = true, Data = new {agents = curLoginUser.Agents.Select(A => new {Key=A.AgentId, Value=A.AgentName, IdTeam=A.IdTeam}).ToArray()}};
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;
                    }
                case PageAction.GetBrokerAgents:
                    {
                        List<KeyValuePair<string, string>> myagents = curLoginUser.BrokerAgents.Select(A => new KeyValuePair<string, string>(A.AgentId, A.AgentName)).ToList();
                        actionResult = new ProcessActionResult { Status = true, Data = new { brokerAgents = myagents.ToArray() } };
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;
                    }
                case PageAction.GetTeams:
                    {
                        List<Team> teams = curLoginUser.Teams;
                        
                        actionResult = new ProcessActionResult { Status = true, Data = new { teams = teams.ToArray() } };
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;
                    }
                case PageAction.Detail:
                    {
                        var currUserDetailDataObject =
                            new
                            {
                                IdAccount = curLoginUser.IdAccount,
                                IdUser = curLoginUser.IdUser,
                                UserType = Enum.GetName(typeof(UserType), curLoginUser.UserType),
                                Name = curLoginUser.Name,
                                Email = curLoginUser.Email,
                                TwitterUrl = curLoginUser.TwitterUrl,
                                FacebookUrl = curLoginUser.FacebookUrl,
                                LinkedInUrl = curLoginUser.LinkedInUrl,
                                GoogleSyncEnabled = curLoginUser.GoogleSyncEnabled,
                                LeadRoutingEnabled = curLoginUser.LeadRoutingEnabled
                            };
                        actionResult = new ProcessActionResult { Status = true, Data = new { user = currUserDetailDataObject } };
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;
                    }

                case PageAction.UpdateProfile:
                    {

                        actionResult = curLoginUser.ProcessAction(PageAction.UpdateProfile, ActionParameters);
                        var currUserDetailDataObject =
                            new
                            {
                                IdAccount = curLoginUser.IdAccount,
                                IdUser = curLoginUser.IdUser,
                                UserType = Enum.GetName(typeof(UserType), curLoginUser.UserType),
                                Name = curLoginUser.Name,
                                Email = curLoginUser.Email,
                                TwitterUrl = curLoginUser.TwitterUrl,
                                FacebookUrl = curLoginUser.FacebookUrl,
                                LinkedInUrl = curLoginUser.LinkedInUrl,
                                LeadRoutingEnabled = curLoginUser.LeadRoutingEnabled
                            };

                        actionResult.Data = new {user = currUserDetailDataObject};
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;
                    }

                #region GetUtilityServiceContext
                case PageAction.GetUtilityServiceContext: 
                    {
                        //TODO: once we need more broad usage we can change the name as well as what we return
                        //TODO: right now we are using it only in upload-protected-manager and upload-manager module only 
                        string fileServiceUrl = LeadManagementHelper.FileServiceUrl;
                        string emailServiceUrl = LeadManagementHelper.EmailServiceUrl;
                        var uploadsettings =
                            new
                            {
                                Token = curLoginUser.Token,
                                ServiceUrl = fileServiceUrl,
                                EmailServiceUrl = emailServiceUrl
                            };
                        actionResult = new ProcessActionResult
                                           {Status = true, Data = new {utilityServiceSettings = uploadsettings}};
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;
                    }
                #endregion

                case PageAction.GetProtectedFiles:
                    {
                        List<UploadedProtectedFile> result = curLoginUser.GetProtectedFiles(ActionParameters.GetString("idsource"), ActionParameters.GetInt("IdFileType"));
                        actionResult = new ProcessActionResult {Status = true, Data = new {files = result}};
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;
                    }
                case PageAction.GetFiles:
                    {
                        List<UploadedFile> result = curLoginUser.GetFiles(ActionParameters.GetInt("IdFileType"));
                        actionResult = new ProcessActionResult { Status = true, Data = new { files = result } };
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;
                    }
                case PageAction.DeleteFile:
                case PageAction.UpdateFile:
                case PageAction.DeleteProtectedFile:
                    {
                        actionResult = curLoginUser.ProcessAction(Action, ActionParameters);
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;
                    }
                case PageAction.CreateFolder:
                    {
                        ProcessActionResult result = curLoginUser.ProcessAction(Action, ActionParameters);
                        returnValue = LeadManagementHelper.Serialize(result);
                        break;
                    }
                case PageAction.SendFeedback:
                    {
                        if (!String.IsNullOrEmpty(ActionParameters.GetString("comments")))
                        {
                            //lets send the email with either fileurl or/and comments
                            try
                            {
                                Dictionary<string, object> renderData = new Dictionary<string, object>();
                                renderData.Add("Feedback", true);
                                renderData.Add("User", curLoginUser.IdUser);
                                renderData.Add("Email",  curLoginUser.Email);
                                renderData.Add("Comments", ActionParameters.GetString("comments"));
                            
                                 //0 For Reassign, 1/2 for Sign Up/Register, 3 for Support
                                Template dbtemplate = TemplateController.GetNotificationTemplate(3);
                                string message =
                                Nustache.Core.Render.StringToString(dbtemplate.Body, renderData);

                                    SmtpClient smtpClient = MailUtility.GetSmtpClient(BaseConfiguration.SmtpPort, BaseConfiguration.SmtpHost);
                                    MailMessage mailMessage = MailUtility.GetMailMessage("crm@gabriels.net", BaseConfiguration.GTSSupportEmail, BaseConfiguration.SmtpSenderEmail,dbtemplate.Subject , message);
                                    smtpClient.Send(mailMessage);
                                returnValue =
                                    LeadManagementHelper.Serialize(new ProcessActionResult()
                                                                       {
                                                                           Status = true,
                                                                           Message = "Your feedback has been sent."
                                                                       });

                            }
                            catch (Exception ex)
                            {
                                ExceptionLogger.LogException(new CRMException(String.Format("Send Feedback account: {0} user:{1}, comments:{2}", curLoginUser.IdAccount, curLoginUser.UserType==UserType.Agent?curLoginUser.IdUser:"", ActionParameters.GetString("comments")), ex));
                                returnValue =
                                    LeadManagementHelper.Serialize(new ProcessActionResult()
                                    {
                                        Status = false,
                                        Message = "Error sending feedback."
                                    });

                            }
                            
                        }
                        break;

                    }
                case PageAction.GetCustomerDocumentTypes:
                    {
                        List<KeyValuePair<string, int>> types = curLoginUser.GetCustomerDocumentTypes();
                        returnValue = LeadManagementHelper.Serialize(new ProcessActionResult { Status = true, Data = new { customerDocumentTypes = types.ToArray() } });
                        break;
                    }
                    

            }
            if (!Response.IsClientConnected) return;
            returnValue = returnValue.Trim();
            Response.Write(returnValue);
        }
    }
}
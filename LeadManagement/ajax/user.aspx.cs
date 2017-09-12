using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using Gabriels.CRM.LeadCore;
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
                
                #region Users
                case PageAction.GetStaticPage:
                    {
                        int IdPage = ActionParameters.GetInt("id");
                        string content = curLoginUser.GetPageContent(IdPage);
                        actionResult = new ProcessActionResult { Status = (content != null), Data = new { PageContent = content } };
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;
                    }
                case PageAction.ViewAllMessages:
                    {
                        int filterMonthLimit = 2;
                        if (ActionParameters.GetBool("showall"))
                            filterMonthLimit = 0;
                        List<MessageQueueItem> messages = curLoginUser.GetAllMessageQueueItem(filterMonthLimit);
                        actionResult = new ProcessActionResult { Status = (messages!=null), Data = new {messages = messages} };
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;
                    }

                case PageAction.PushLeadSMSMessage:
                    {
                        bool status = curLoginUser.PushLeadSMSMessage(ActionParameters.GetInt("IdLead"), ActionParameters.GetString("SmsMessageBody"), ActionParameters.GetString("ToPhoneNumber"));
                        actionResult = new ProcessActionResult { Status = status, Message = status?"":"Error sending SML" };
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;
                    }
                case PageAction.PushMessage:
                    {
                        bool status = curLoginUser.PushMessage(ActionParameters.GetString("IdAgents"), ActionParameters.GetString("Body"), ActionParameters.GetInt("MessageVia"));
                        actionResult = new ProcessActionResult {Status = status};
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;
                    }
           
                case PageAction.GetTempAuthenticationToken:
                    {
                        int idAppUser = ActionParameters.GetInt("idAppUser");
                        string tempAuthToken = curLoginUser.GetTempAuthenticationToken(idAppUser);
                        actionResult = !String.IsNullOrEmpty(tempAuthToken ) ? 
                            new ProcessActionResult { Status = true, Data = new { url = "Impersonate.aspx?token=" + tempAuthToken } } :
                            new ProcessActionResult { Status = false, Data = null, Message="Error" };
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;
                    }
                case PageAction.UpdateAppUser:
                    {
                        actionResult = curLoginUser.ProcessAction(Action, ActionParameters);
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;
                    }
                case PageAction.GetPermissionGroupsLookup:
                    {
                        //gets permission groups lookup
                        actionResult = new ProcessActionResult { Status = true, Data = new { permissionGroupsLookup = curLoginUser.GetPermissionGroupsLookup().ToArray() } };
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;

                    }
                case PageAction.ViewAllUsers:
                    {
                        //gets the app users
                        List<AppUserInfo> users = curLoginUser.GetAppUsers();
                        List<KeyValuePair<int, string>> groupLookup = curLoginUser.GetPermissionGroupsLookup();

                        foreach (AppUserInfo u in users)
                        {
                          
                            KeyValuePair<int, string> group =
                                groupLookup.FirstOrDefault(G => G.Key == u.IdPermissionGroup);
                            u.PermissionGroupName = group.Value;
                            u.RecordTypeDisplay = (u.RecordType == 3) ? "Administrator" : "Agent";
                        }
                        users = users.Where(U => (U.RecordType < (Int32)curLoginUser.RecordType) || (U.RecordType == (Int32)curLoginUser.RecordType) && U.IdPermissionGroup < curLoginUser.IdPermissionGroup ).ToList();
                        actionResult = new ProcessActionResult { Status = true, Data = new { users = users.ToArray()} };
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;
                    }
                #endregion
                #region Offices
                case PageAction.GetOffices:
                    {
                       
                        actionResult = new ProcessActionResult { Status = true, Data = new { offices = curLoginUser.Offices.ToArray() } };
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;
                    }
                #endregion
                #region Agents
                case PageAction.GetAgentContactInfo:
                    {
                        actionResult = new ProcessActionResult { Status = true, Data = new { agentContactInfo = curLoginUser.RenderContext } };
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;
                    }
                case PageAction.ViewAll: 
                    {
                        //gets the agent registred...
                        actionResult = new ProcessActionResult {Status = true, Data = new {agents = curLoginUser.Agents.Select(A => new {Key=A.AgentId, Value=A.AgentName, IdTeam=A.IdTeam}).ToArray()}};
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;
                    }
                case PageAction.GetReferralAgents:
                    {
                        actionResult = new ProcessActionResult { Status = true, Data = new { referralAgents = curLoginUser.GetReferralAgents().ToArray() } };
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
                #endregion
                #region Teams
                case PageAction.AllowSiteSetup:
                    Lead lead = curLoginUser.GetLead(ActionParameters.GetInt("idlead"));
                    List<AgentInfo> agents = curLoginUser.GetTeamAgentsByTeamId(2);
                    AgentInfo a = agents.FirstOrDefault(A => A.AgentId == curLoginUser.IdUser);

                    actionResult = new ProcessActionResult { Status = true, Data = new { allowSiteSetup = (lead.LeadStatus == 1200 && ((a != null) || (curLoginUser.UserType == UserType.Broker)) )} };
                    returnValue = LeadManagementHelper.Serialize(actionResult);
                    break;

                case PageAction.GetTeamAgentsByTeamId:
                    var idTeam = ActionParameters.GetInt("idTeam");
                    List<AgentInfo> teamAgents = curLoginUser.GetTeamAgentsByTeamId(idTeam);
                    //actionResult = new ProcessActionResult { Status = true, Data = new { teamAgents = teamAgents.Select(A => A.AgentId).ToArray() } };
                    actionResult = new ProcessActionResult { Status = true, Data = new { teamAgents = teamAgents.ToArray()  } };
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;
                case PageAction.GetTeams:
                    {
                        List<Team> teams = curLoginUser.GetAgentTeams();
                        actionResult = new ProcessActionResult { Status = true, Data = new { teams = teams.ToArray() } };
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;
                    }
                case PageAction.CreateTeam:
                case PageAction.UpdateTeam:
                case PageAction.DeleteTeam:
                        returnValue = LeadManagementHelper.Serialize(curLoginUser.ProcessAction(Action, ActionParameters));
                        break;
                #endregion
                #region User
                case PageAction.GetCMSWebsiteRedirect:
                    {
                        string websiteUrl = curLoginUser.GetAgentCMSWebsiteUrl();
                        actionResult = new ProcessActionResult { Status = !String.IsNullOrEmpty(websiteUrl), Data = new { websiteURL = websiteUrl } };
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;
                    }
                case PageAction.Detail:
                    {
                        var currUserDetailDataObject =
                            new
                            {
                                IdAccount = curLoginUser.IdAccount,
                                IdAccountGrop = curLoginUser.IdAccountGroup,
                                IdUser = curLoginUser.IdUser,
                                IdAppUser = curLoginUser.IdAppUser,
                                AppUserName = curLoginUser.AppUserName,
                                ProfileImageUrl = curLoginUser.ProfileImageUrl,
                                UserType = Enum.GetName(typeof(UserType), curLoginUser.UserType),
                                RecordType = Enum.GetName(typeof(RecordType), curLoginUser.RecordType),
                                IdPermissionGroup = curLoginUser.IdPermissionGroup,
                                Name = curLoginUser.Name,
                                LastName = curLoginUser.LastName,
                                FirstName = curLoginUser.FirstName,
                                Email = curLoginUser.Email,
                                PhotoUrl = curLoginUser.PhotoUrl,
                                TwitterUrl = curLoginUser.TwitterUrl,
                                FacebookUrl = curLoginUser.FacebookUrl,
                                LinkedInUrl = curLoginUser.LinkedInUrl,
                                RealtorProfileUrl = curLoginUser.RealtorProfileUrl,
                                GoogleSyncEnabled = curLoginUser.GoogleSyncEnabled,
                                InstagramUrl = curLoginUser.InstagramUrl,
                                ContactEmail = curLoginUser.ContactEmail,
                                ContactMobile = curLoginUser.ContactMobile,
                                ContactWebsite = curLoginUser.ContactWebsite,
                                LeadRoutingEnabled = curLoginUser.LeadRoutingEnabled,
                                IdWebsite = curLoginUser.Website.IdWebsite,
                                TemplateHeaderLogo = curLoginUser.HeaderLogo,
                                IdNotificationPreference = curLoginUser.IdNotificationPreference,
                                AgentDecodeSpokenLanguages = curLoginUser.AgentDecodeSpokenLanguages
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
                                IdAccountGrop = curLoginUser.IdAccountGroup,
                                IdUser = curLoginUser.IdUser,
                                IdAppUser = curLoginUser.IdAppUser,
                                AppUserName = curLoginUser.AppUserName,
                                ProfileImageUrl = curLoginUser.ProfileImageUrl,
                                UserType = Enum.GetName(typeof(UserType), curLoginUser.UserType),
                                RecordType = Enum.GetName(typeof(RecordType), curLoginUser.RecordType),
                                IdPermissionGroup = curLoginUser.IdPermissionGroup,
                                Name = curLoginUser.Name,
                                LastName = curLoginUser.LastName,
                                FirstName = curLoginUser.FirstName,
                                Email = curLoginUser.Email,
                                PhotoUrl = curLoginUser.PhotoUrl,
                                TwitterUrl = curLoginUser.TwitterUrl,
                                FacebookUrl = curLoginUser.FacebookUrl,
                                LinkedInUrl = curLoginUser.LinkedInUrl,
                                RealtorProfileUrl = curLoginUser.RealtorProfileUrl,
                                GoogleSyncEnabled = curLoginUser.GoogleSyncEnabled,
                                InstagramUrl = curLoginUser.InstagramUrl,
                                ContactEmail = curLoginUser.ContactEmail,
                                ContactMobile = curLoginUser.ContactMobile,
                                ContactWebsite = curLoginUser.ContactWebsite,
                                LeadRoutingEnabled = curLoginUser.LeadRoutingEnabled,
                                IdWebsite = curLoginUser.Website.IdWebsite,
                                TemplateHeaderLogo = curLoginUser.HeaderLogo,
                                IdNotificationPreference = curLoginUser.IdNotificationPreference
                            };

                        actionResult.Data = new {user = currUserDetailDataObject};
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;
                    }
                #endregion
                #region GetUtilityServiceContext
                case PageAction.GetUtilityServiceContext: 
                    {
                        //TODO: once we need more broad usage we can change the name as well as what we return
                        //TODO: right now we are using it only in upload-protected-manager and upload-manager module only 
                        string fileServiceUrl = LeadManagementHelper.FileServiceUrl;
                        string emailServiceUrl = LeadManagementHelper.EmailServiceUrl;
                        string xcelerateConnectUrl = LeadManagementHelper.XcelerateConnectUrl;
                        string chartingServiceUrl = LeadManagementHelper.ChartingServiceUrl;
                        var uploadsettings =
                            new
                            {
                                Token = curLoginUser.Token,
                                ServiceUrl = fileServiceUrl,
                                EmailServiceUrl = emailServiceUrl,
                                XcelerateConnectUrl = xcelerateConnectUrl,
                                ChartingServiceUrl = chartingServiceUrl

                            };
                        actionResult = new ProcessActionResult
                                           {Status = true, Data = new {utilityServiceSettings = uploadsettings}};
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;
                    }
                #endregion
                #region Files
                case PageAction.GetProtectedFiles:
                    {
                        List<UploadedProtectedFile> result = curLoginUser.GetProtectedFiles(ActionParameters.GetString("idsource"), ActionParameters.GetInt("IdFileType"));
                        actionResult = new ProcessActionResult {Status = true, Data = new {files = result}};
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;
                    }
                case PageAction.GetFileTag:{
                        //TODO:once procedure completed remove the comments and comment out previous line;
                        List<string> tags = curLoginUser.GetFileTag(ActionParameters.GetInt("IdFileType"));
                        actionResult = new ProcessActionResult { Status = true, Data = new {  tags = tags } };
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;
                    }
                case PageAction.GetFiles:
                    {
                        //null - all tags
                        //"" - "default" no-tag tag for "unmarked" file
                        string tag = (ActionParameters.GetString("Tag") == null || ActionParameters.GetString("Tag") == "all") ? null : ActionParameters.GetString("Tag");
                        
                        List<UploadedFile> result = curLoginUser.GetFiles(ActionParameters.GetInt("IdFileType"), tag);
                        
                        foreach (UploadedFile file in result)
                        {
                            file.AllowDelete = curLoginUser.UserType == UserType.Broker || file.IdAgent == curLoginUser.IdUser;
                        }
                        if (!String.IsNullOrEmpty(tag) && tag.ToLower() == "template_studio")
                        {
                            //add to result header logo
                            UploadedFile headerDark = new UploadedFile("Company Logo - Dark", curLoginUser.HeaderLogo.Replace("/bright/", "/dark/"));
                            headerDark.AllowDelete = false;
                            headerDark.Tag = "template_studio";
                            UploadedFile headerBright = new UploadedFile("Company Logo - Bright", curLoginUser.HeaderLogo);
                            headerBright.AllowDelete = false;
                            headerBright.Tag = "template_studio"; 
                            result.Add(headerDark);
                            result.Add(headerBright);
                        }

                        List<string> tags = curLoginUser.GetFileTag(ActionParameters.GetInt("IdFileType"));
                        tags.RemoveAll(String.IsNullOrEmpty);
                        
                        actionResult = new ProcessActionResult { Status = true, Data = new { files = result, tags = tags, root = curLoginUser.Website.WebsiteDisplayName + " Documents" } };
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;
                    }
                case PageAction.DeleteFile:
                case PageAction.UpdateFile:
                case PageAction.UpdateProtectedFile:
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
                #endregion

                #region SendFeedback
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
                                renderData.Add("Name", ActionParameters.GetString("name"));
                                renderData.Add("UserProvidedEmail", ActionParameters.GetString("email"));                                
                            
                            
                                //3 for Support
                                Template dbtemplate = TemplateController.GetNotificationTemplate(3);
                                string message =
                                Nustache.Core.Render.StringToString(dbtemplate.Body, renderData);

                                    SmtpClient smtpClient = MailUtility.GetSmtpClient(BaseConfiguration.SmtpPort, BaseConfiguration.SmtpHost);
                                //TEMPORARY Fix to add CC to support ticket for Warburg REalty so their helpdesk also recieves a copy of the issue - CLM-2615
                                string cc = "";
                                if (!LeadManagementHelper.IsDebugEnabled)
                                {
                                    switch (curLoginUser.Website.IdWebsite)
                                    {
                                        case 533:
                                            cc = "helpdesk@warburgrealty.com";
                                            break;
                                        case 258:
                                            cc = "ashleym@atlantafinehomes.com";
                                            break;
                                        default:
                                            break;
                                    }
                                }
                                
                                    MailMessage mailMessage = MailUtility.GetMailMessage(BaseConfiguration.GTSSupportEmail,
                                                                                     dbtemplate.Subject, message,
                                                                                     ReplyTo:(!String.IsNullOrEmpty(ActionParameters.GetString("email"))? ActionParameters.GetString("email"): ""),
                                                                                     EmailAddressFrom:ActionParameters.GetString("email"),
                                                                                     EmailAddressFromDisplayName:ActionParameters.GetString("name"),
                                                                                     EmailAddressCC:cc);
                                                                                    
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
                #endregion
                #region SendSSOLoginData
                case PageAction.SendSSOLoginData:
                    {
                        
                        //lets send the email with either fileurl or/and comments
                        string ssotype = ActionParameters.GetString("ssotype");
                        try
                        {
                           
                            Dictionary<string, object> renderData = new Dictionary<string, object>();
                            renderData.Add("User", curLoginUser.IdUser);
                            renderData.Add("Email", curLoginUser.Email);
                         
                            renderData.Add("Comments", ActionParameters.GetString("comments"));
                            renderData.Add("Name", ActionParameters.GetString("name"));
                            renderData.Add("UserProvidedEmail", ActionParameters.GetString("email"));
                            renderData.Add("OfficeName", ActionParameters.GetString("officename"));
                            
                            renderData.Add("Feedback", true);
                            //0 For Reassign, 1/2 for Sign Up/Register, 3 for Support
                            Template dbtemplate = TemplateController.GetNotificationTemplate(3);
                            string message =
                            Nustache.Core.Render.StringToString(dbtemplate.Body, renderData);

                            SmtpClient smtpClient = MailUtility.GetSmtpClient(BaseConfiguration.SmtpPort, BaseConfiguration.SmtpHost);
                            MailMessage mailMessage = MailUtility.GetMailMessage(BaseConfiguration.GTSSupportEmail, "Request " + ssotype + " Login Support", message, ReplyTo: ActionParameters.GetString("email"));
                            smtpClient.Send(mailMessage);
                            returnValue =
                                LeadManagementHelper.Serialize(new ProcessActionResult()
                                {
                                    Status = true,
                                    Message = "Your " + ssotype + " login request has been sent!"
                                });

                        }
                        catch (Exception ex)
                        {
                            ExceptionLogger.LogException(new CRMException(String.Format("Send toolkit/xpressdoc login data account: {0} user:{1}, comments:{2}", curLoginUser.IdAccount, curLoginUser.UserType == UserType.Agent ? curLoginUser.IdUser : "", ActionParameters.GetString("comments")), ex));
                            returnValue =
                                LeadManagementHelper.Serialize(new ProcessActionResult()
                                {
                                    Status = false,
                                    Message = "Error sending " + ssotype + " login request."
                                });

                        }

                      
                        break;

                    }
                #endregion


                #region GetCustomerDocumentTypes
                case PageAction.GetCustomerDocumentTypes:
                    {
                        List<KeyValuePair<string, int>> types = curLoginUser.GetCustomerDocumentTypes();
                        returnValue = LeadManagementHelper.Serialize(new ProcessActionResult { Status = true, Data = new { customerDocumentTypes = types.ToArray() } });
                        break;
                    }
                #endregion
                #region GetUserAdminSSOLoginToken
                case PageAction.GetUserAdminSSOLoginToken:
                    {
                        string section = ActionParameters.GetString("section");
                        if (section == "paw.templates" && curLoginUser.UserType == UserType.Broker)
                        {
                            returnValue =
                                    LeadManagementHelper.Serialize(new ProcessActionResult()
                                    {
                                        Status = false,
                                        Message = "Unauthorize to login in paw section.",
                                        Data = null
                                    });
                        }else
                        {
                            string pathRedirect = "/realestate-listings";
                            String postData = "provider=xcelerate" +
                                              "&action=getToken" +
                                              "&section=" + section +
                                              "&username=" + curLoginUser.Email +
                                              //"&email=" + curLoginUser.Email +
                                              //"&idAgent=" + curLoginUser.IdUser +
                                              "&idAccount=" + (curLoginUser.IdAccount==0 ? 1 : curLoginUser.IdAccount) +
                                              "&idAccountGroup=" + curLoginUser.IdAccountGroup +
                                              "&idWebsite=" + curLoginUser.Website.IdWebsite;
                            if (section == "paw.templates")
                            {
                                pathRedirect = "/premium-agent-websites-view-profiles";
                                postData = "provider=xcelerate" +
                                              "&action=getToken" +
                                              "&section=" + section +
                                              "&username=" + curLoginUser.Email +
                                              //"&email=" + curLoginUser.Email +
                                              "&idAgent=" + curLoginUser.IdUser +
                                              "&idWebsite=" + curLoginUser.Website.IdWebsite;
                            }
                            String url = "http://" + LeadManagementHelper.AdminV4SSOUrl + "/SSOProvider.ashx";
                            //String url = "http://admintool.cms-staging.gabriels.net" + "/SSOProvider.ashx";

                            url += "?" + postData;
                            HttpWebRequest httpWReq = (HttpWebRequest)WebRequest.Create(url);

                            httpWReq.UserAgent = "Xcelerate";
                            httpWReq.Timeout = 300000;
                            httpWReq.Method = "GET";

                            try
                            {


                                HttpWebResponse response = (HttpWebResponse)httpWReq.GetResponse();
                                string adminV4SSOToken = response.GetResponseHeader("Token");
                                string adminV4SSOBaseUrl = response.GetResponseHeader("BaseUrl");

                                if (String.IsNullOrEmpty(adminV4SSOToken) || string.IsNullOrEmpty(adminV4SSOBaseUrl))
                                {
                                    returnValue =
                                       LeadManagementHelper.Serialize(new ProcessActionResult()
                                       {
                                           Status = false,
                                           Message = "Error.",
                                           Data = null
                                       });

                                }
                                else
                                {

                                    string ssoredirecturl = adminV4SSOBaseUrl + pathRedirect + "?&SSO=true&SSOProvider=xcelerate&SSOToken=" +
                                                            adminV4SSOToken;
                                    returnValue =
                                        LeadManagementHelper.Serialize(new ProcessActionResult()
                                        {
                                            Status = true,
                                            Message = "",
                                            Data = new { ssoredirecturl = ssoredirecturl }
                                        });
                                }

                            }
                            catch (Exception ex)
                            {
                                ExceptionLogger.LogException(new CRMException(String.Format("AdminV4SSOLogin error {0} for {1}", url, postData), ex));
                                returnValue =
                                        LeadManagementHelper.Serialize(new ProcessActionResult()
                                        {
                                            Status = false,
                                            Message = "Error.",
                                            Data = null
                                        });
                            }
                        }
                        
                        break;

                    }
                #endregion

                #region AgentBlog
                case PageAction.CreateAgentBlog:
                    {
                        int idAppUser = ActionParameters.GetInt("IdAppUser");
                        AgentBlog agentBlog = curLoginUser.GetAgentBlog(idAppUser);
                        if(agentBlog.ProcessStatus==1)
                        {
                            returnValue =
                                LeadManagementHelper.Serialize(new ProcessActionResult
                                                                   {
                                                                       Data = new {agentBlog = agentBlog.ToAgentBlogWrapper()},
                                                                       Message = "",
                                                                       Status = true
                                                                   });
                        }
                        else if(agentBlog.ProcessStatus == -10)
                        {
                            //TODO: I need token by idAppUser
                            string serviceUrl = "http://172.20.3.55:13000/GenerateAgentBlog?token=" + agentBlog.AuthenticationToken;

                            HttpWebRequest httpWReq = (HttpWebRequest)WebRequest.Create(serviceUrl);
                            httpWReq.Timeout = 300000;
                            httpWReq.Method = "GET";
                            try
                            {

                                HttpWebResponse response = (HttpWebResponse)httpWReq.GetResponse();
                                Stream streamTxt = response.GetResponseStream();

                                if (streamTxt != null)
                                {
                                    string responseString = new StreamReader(streamTxt).ReadToEnd();
                                    GenerateAgentStatusResponse obj = (GenerateAgentStatusResponse)LeadManagementHelper.Deserialize(responseString, typeof(GenerateAgentStatusResponse));
                                    if (!obj.Equals(default(GenerateAgentStatusResponse)))
                                    {
                                    
                                        bool createBlogStatus = obj.Status;

                                        bool stat = false;
                                        if(createBlogStatus){

                                            stat = curLoginUser.AppendAgentBlogLog(agentBlog.IdAgent, obj.WebsiteUrl, obj.Username, obj.Password);

                                        }

                                       agentBlog = curLoginUser.GetAgentBlog(idAppUser);

                                       returnValue = LeadManagementHelper.Serialize((createBlogStatus && stat) ?
                                            new ProcessActionResult { Data = new { agentBlog = agentBlog }, Message = "", Status = (agentBlog.ProcessStatus == 1 )} :
                                            new ProcessActionResult { Data = new { agentBlog = new AgentBlog(-1) }, Message = obj.Message + "[" + obj.TimeStamp + "]", Status = false });
                                    }
                                }

                            }
                            catch (Exception ex)
                            {
                                ExceptionLogger.LogException(new CRMException(String.Format("CRM GetHTTPResponse to generate AgentBlog  IdAppUser[ {0} ] Error ", idAppUser), ex));
                                returnValue =
                                LeadManagementHelper.Serialize(new ProcessActionResult { Data = new { agentBlog = new AgentBlog(-1) }, Message = "Service Error Setting Up Agent Blog", Status = false });
                            }
                        }else
                        {
                            returnValue =
                                LeadManagementHelper.Serialize(new ProcessActionResult { Data = new { agentBlog = new AgentBlog(-1) }, Message = "Service Error Setting Up Agent Blog", Status = false });
                        }
                        
                        break;
                    }
                
                case PageAction.GetAgentBlog:
                    {
                        int idAppUser = ActionParameters.GetInt("IdAppUser");
                        AgentBlog agentBlog = curLoginUser.GetAgentBlog(idAppUser);
                        returnValue =
                                LeadManagementHelper.Serialize(new ProcessActionResult
                                {
                                    Data = new { agentBlog = agentBlog.ToAgentBlogWrapper() },
                                    Message = "",
                                    Status = true
                                });

                        break;
                    }
                #endregion



                #region RequestListingSupport
                case PageAction.RequestListingSupport:
                    {
                        try{
                            Dictionary<string, object> renderData = new Dictionary<string, object>();
                            
                            if(!String.IsNullOrEmpty(ActionParameters.GetString("advertising")))
                            {
                                renderData.Add("advertising", ActionParameters.GetString("advertising").Split(';'));
                            }
                            if (!String.IsNullOrEmpty(ActionParameters.GetString("quicklisting")))
                            {
                                renderData.Add("quicklisting", ActionParameters.GetString("quicklisting").Split(';'));
                            }
                            if (!String.IsNullOrEmpty(ActionParameters.GetString("quicklisting")))
                            {
                                renderData.Add("postcard", ActionParameters.GetString("postcard").Split(';'));
                            }
                            if (!String.IsNullOrEmpty(ActionParameters.GetString("bookphotography")))
                            {
                                renderData.Add("bookphotography", ActionParameters.GetString("bookphotography").Split(';'));
                            }
                            if (!String.IsNullOrEmpty(ActionParameters.GetString("templates")))
                            {
                                renderData.Add("templates", ActionParameters.GetString("templates").Split(';'));
                            }
                            if (!String.IsNullOrEmpty(ActionParameters.GetString("copyforeblast")))
                            {
                                renderData.Add("copyforeblast", ActionParameters.GetString("copyforeblast").Split(';'));
                            }
                            if (!String.IsNullOrEmpty(ActionParameters.GetString("allselected")))
                            {
                                renderData.Add("allselected", ActionParameters.GetString("allselected"));
                            }

                            Listing listing = ListingController.GetListingByIdMLS(ActionParameters.GetString("IdMLS"),
                                                                                  curLoginUser.Website);

                            renderData.Add("listing", listing);

                            string template = @"
   <table border='0' cellpadding='0' cellspacing='0' style='color:#707070;font-family:Helvetica,Arial,sans-serif;font-size:12px;line-height:160%' width='680'>
      <tbody>
      {{#listing}}
         <tr>
            <td colspan='2'><span style='color:#1c66c7;font-weight:bold'>{{Address}}, {{AddrCity}}, {{AddrStateAbbr}}, {{AddrZip}}, {{NameCountryISO3}}</span></td>
         </tr>
         <tr>
            <td valign='top' align='left' width='180'>
               <img alt='Property Thumnail' src='{{PropertyThumbnail}}' width='190' />
            </td>
            <td valign='top' width='480' align='left'>
               <p style='margin-bottom:0px;margin-top:0px;'><b>Price: </b> {{Price}}</p>        
               <p style='margin-bottom:0px;margin-top:0px;'><b>Bedrooms: </b> {{Bedroom}}</p>
               <p style='margin-bottom:0px;margin-top:0px;'><b>Bathrooms: </b> {{BathsFull}}</p>
               <p style='margin-bottom:0px;margin-top:0px;'><b>Bathrooms: </b> {{BathsFull}}</p>
               {{#DecodePropertyType}}
               <p style='margin-bottom:0px;margin-top:0px;'><b>Property Type: </b> {{DecodePropertyType}}</p>
               {{/DecodePropertyType}}
               {{#DecodeLifeStyle}}
               <p style='margin-bottom:0px;margin-top:0px;'><b>Life Style: </b> {{DecodeLifeStyle}}</p>
               {{/DecodeLifeStyle}}               
            </td>
         </tr>
         {{/listing}}   
         <tr>
            <td valign='top' colspan='2' style='font-weight:bold;padding-bottom:20px'>
              All: {{allselected}}
            </td>
         </tr>
         {{#advertising.0}}
          <tr>
            <td valign='top' align='left' width='200'  style='font-weight:bold;'>
               Request Digital Advertising 
            </td>
            <td valign='top' width='480' align='left'>
               {{#advertising}}{{.}}<br/>{{/advertising}}
            </td>
         </tr>
         {{/advertising.0}}
         {{#templates.0}}
          <tr>
            <td valign='top' align='left' width='200'  style='font-weight:bold;'>
               Request Digital EBlast Templates
            </td>
            <td valign='top' width='480' align='left'>
               {{#templates}}{{.}}</br>{{/templates}} 
            </td>
         </tr>
         {{/templates.0}}
         {{#copyforeblast}}
          <tr>
            <td valign='top' align='left' width='200'  style='font-weight:bold;'>
               Request Digital EBlast Copy
            </td>
            <td valign='top' width='480' align='left'>
               {{.}}
            </td>
         </tr>
         {{/copyforeblast}}
         {{#bookphotography.0}}
          <tr>
            <td valign='top' align='left' width='200'  style='font-weight:bold;'>
               Book Photography
            </td>
            <td valign='top' width='480' align='left'>
             {{#bookphotography}}{{.}} </br>{{/bookphotography}}
            </td>
         </tr>
         {{/bookphotography.0}}  
        {{#quicklistings.0}}
          <tr>
            <td valign='top' align='left' width='200'  style='font-weight:bold;'>
               QuickListings
            </td>
            <td valign='top' width='480' align='left'>
             {{#quicklistings}}{{.}}<br/>{{/quicklistings}}
            </td>
         </tr>
         {{/quicklistings.0}}  
         {{#postcard.0}}
          <tr>
            <td valign='top' align='left' width='200'  style='font-weight:bold;'>
               PostCard
            </td>
            <td valign='top' width='480' align='left'>
             {{#postcard}}{{.}}<br/>{{/postcard}}
            </td>
         </tr>
         {{/postcard.0}}  
      </tbody>
   </table>
"; 

                            string message =
                                Nustache.Core.Render.StringToString(template, renderData);

                            SmtpClient mailclient = MailUtility.GetSmtpClient(BaseConfiguration.SmtpPort, BaseConfiguration.SmtpHost);
                            MailMessage mailMessage = MailUtility.GetMailMessage(BaseConfiguration.LocalTestEmail,
                                                                                    "Request Listing Support", message);
                            mailclient.Send(mailMessage);
                            returnValue =
                                LeadManagementHelper.Serialize(new ProcessActionResult()
                                {
                                    Status = true,
                                    Message = "Your listing support request has been sent."
                                });

                        }
                        catch (Exception ex)
                        {
                            ExceptionLogger.LogException(new CRMException(String.Format("Send listing support request account: {0} user:{1}, listing:{2}", curLoginUser.IdAccount, curLoginUser.UserType == UserType.Agent ? curLoginUser.IdUser : "", ActionParameters.GetString("listing")), ex));
                            returnValue =
                                LeadManagementHelper.Serialize(new ProcessActionResult()
                                {
                                    Status = false,
                                    Message = "Error sending listing support request."
                                });

                        }

                        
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
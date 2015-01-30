using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;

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
                case PageAction.ViewAll:
                    {
                        List<KeyValuePair<string, string>> myagents = curLoginUser.Agents.Select(A => new KeyValuePair<string, string>(A.AgentId , A.AgentName)).ToList();
                        actionResult = new ProcessActionResult {Status = true, Data = new {agents = myagents.ToArray()}};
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
                                GoogleSyncEnabled = curLoginUser.GoogleSyncEnabled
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
                                LinkedInUrl = curLoginUser.LinkedInUrl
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

            }
            if (!Response.IsClientConnected) return;
            returnValue = returnValue.Trim();
            Response.Write(returnValue);
        }
    }
}
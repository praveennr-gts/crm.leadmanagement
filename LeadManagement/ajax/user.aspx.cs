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
            switch (Action)
            {
                case PageAction.ViewAll:
                    {
                        List<KeyValuePair<string, string>> myagents = curLoginUser.Agents.Select(A => new KeyValuePair<string, string>(A.AgentId , A.AgentName)).ToList();
                        
                        returnValue = LeadManagementHelper.Serialize(myagents.ToArray());
                        break;
                    }
                case PageAction.GetBrokerAgents:
                    {
                        List<KeyValuePair<string, string>> myagents = curLoginUser.BrokerAgents.Select(A => new KeyValuePair<string, string>(A.AgentId, A.AgentName)).ToList();

                        returnValue = LeadManagementHelper.Serialize(myagents.ToArray());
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
                        returnValue = LeadManagementHelper.Serialize(currUserDetailDataObject);
                        break;
                    }

                case PageAction.UpdateProfile:
                    {

                        ProcessActionResult actionResult = curLoginUser.ProcessAction(PageAction.UpdateProfile, ActionParameters);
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

                        actionResult.Data = currUserDetailDataObject;
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;
                    }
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
                                EmailServiceUrl = "http://localhost:9401"//emailServiceUrl
                            };
                        returnValue = LeadManagementHelper.Serialize(uploadsettings);
                        break;
                    }
                case PageAction.GetProtectedFiles:
                    {
                        List<UploadedProtectedFile> result = curLoginUser.GetProtectedFiles(ActionParameters.GetString("idsource"), ActionParameters.GetInt("IdFileType"));
                        returnValue = LeadManagementHelper.Serialize(result);
                        break;
                    }
                case PageAction.GetFiles:
                    {
                        List<UploadedFile> result = curLoginUser.GetFiles(ActionParameters.GetInt("IdFileType"));
                        returnValue = LeadManagementHelper.Serialize(result);
                        break;
                    }
                case PageAction.DeleteFile:
                case PageAction.UpdateFile:
                    {
                        ProcessActionResult result = curLoginUser.ProcessAction(Action, ActionParameters);
                        returnValue = LeadManagementHelper.Serialize(result);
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
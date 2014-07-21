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
                                LinkedInUrl = curLoginUser.LinkedInUrl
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
                case PageAction.GetFileServiceSettings:
                    {
                        var uploadsettings =
                            new
                            {
                                Token = curLoginUser.Token, 
                                ServiceUrl = "http://localhost:3000" //TODO: we should call procedure to return the service url - we have one for tracking
                            };
                        returnValue = LeadManagementHelper.Serialize(uploadsettings);
                        break;
                    }
                case PageAction.GetUploadedFiles:
                    {
                        List<UploadedFile> result = curLoginUser.GetUploadedFiles(ActionParameters.GetString("idlisting"));
                        returnValue = LeadManagementHelper.Serialize(result);
                        break;
                    }
                case PageAction.GetFile:
                    {
                        ProcessActionResult res = curLoginUser.ProcessAction(PageAction.GetFile, ActionParameters);
                        returnValue = LeadManagementHelper.Serialize(res);
                        break;
                    }
            }
            if (!Response.IsClientConnected) return;
            returnValue = returnValue.Trim();
            Response.Write(returnValue);
        }
    }
}
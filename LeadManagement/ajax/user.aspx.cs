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
                case PageAction.GetUploadSettings:
                    {
                        var uploadsettings =
                            new
                            {
                                Token = curLoginUser.Token, 
                                UploadServiceUrl = "http://localhost:3000" //TODO: we should call procedure to return the service url - we have one for tracking
                            };
                        returnValue = LeadManagementHelper.Serialize(uploadsettings);
                        break;
                    }
            }
            if (!Response.IsClientConnected) return;
            returnValue = returnValue.Trim();
            Response.Write(returnValue);
        }
    }
}
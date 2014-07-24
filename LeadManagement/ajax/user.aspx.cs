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
                case PageAction.GetFileManagerContext:
                    {
                        string type = ActionParameters.GetString("type") ;
                        type = type ?? "listing";
                        //TODO:@Brian lets add the url in the procedure that returns all serviceurls...

                        var uploadsettings =
                            new
                            {
                                Token = curLoginUser.Token, 
                                //ServiceUrl = type.ToLower()=="listing" ? "http://localhost:3000" : "http://localhost:5000"
                                ServiceUrl = "http://localhost:3000"
                            };
                        returnValue = LeadManagementHelper.Serialize(uploadsettings);
                        break;
                    }
                case PageAction.GetUploadedFiles:
                    {

                        List<UploadedFile> result = curLoginUser.GetUploadedFiles(ActionParameters.GetString("idlisting"), ActionParameters.GetString("IdLead"));
                        returnValue = LeadManagementHelper.Serialize(result);
                        break;
                    }
                //case PageAction.GetFile:
                //    {
                //        ProcessActionResult res = curLoginUser.ProcessAction(PageAction.GetFile, ActionParameters);
                //        returnValue = LeadManagementHelper.Serialize(res);
                //        break;
                //    }
            }
            if (!Response.IsClientConnected) return;
            returnValue = returnValue.Trim();
            Response.Write(returnValue);
        }
    }
}
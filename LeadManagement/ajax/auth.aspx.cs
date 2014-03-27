using System;
using System.Collections.Generic;
using System.Net.Mail;
using System.Web;
using Gabriels.CRM.LeadCore.Exceptions;
using Gabriels.CRM.LeadManagement;
using Gabriels.CRM.LeadCore.Utilities;

namespace LeadManagement.Includes.ajax
{
    public class auth : BasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            bool result = false;
            string token = "";
            string message = "";

            switch (Action){
               
                case PageAction.Logout:
                    
                    AuthenticationManager.Remove(ActionParameters.GetString("token"));
                    Session.Clear();
                    
                    token = "";
                    result = true;

                    break;
                case PageAction.Login:
                try
                {
                    ILoginUser user = AuthenticationManager.SetLoginUser(ActionParameters);
                    if(user!=null && user.Exists())
                    {
                        token = user.Token;
                        curLoginUser = user;
                        result = true;
                    }
                   
                }
                catch (Exception ex)
                {
                    //handle the error?
                }
                break;

                case PageAction.Signup :
                    KeyValuePair< bool, string> signupStatus = AuthenticationManager.CreateAppUser(ActionParameters);
                    result = signupStatus.Key;
                    message = signupStatus.Value;
                    break;

                case PageAction.ForgotPassword:
                    KeyValuePair<bool, string> found = AuthenticationManager.FindAppUserByEmail(ActionParameters);
                    result = found.Key;
                    message = found.Value;
                    break;
            }


            Response.Write(string.Format("{{ \"success\" : {0}, \"token\" : \"{1}\", \"message\" : \"{2}\" }}", (result) ? "true" : "false", token, message));
        }
    }
}
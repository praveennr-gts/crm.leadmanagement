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
            string id = "";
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
                    KeyValuePair<int, string> signupStatus = AuthenticationManager.CreateAppUser(ActionParameters);

                    result = (signupStatus.Key>-1);
                    message = signupStatus.Value;
                    break;
                case PageAction.RegisterUser:
                    KeyValuePair<int, string> registerStatus = AuthenticationManager.CreateAppUser(ActionParameters);
                    result = (registerStatus.Key > -1);
                    id = Convert.ToString(registerStatus.Key);
                    message = registerStatus.Value;
                    break;

                case PageAction.ForgotPassword:
                    KeyValuePair<bool, string> found = AuthenticationManager.ResetPasswordByEmail(ActionParameters);
                    result = found.Key;
                    message = found.Value;
                    break;
            }


            Response.Write(string.Format("{{ \"id\" : \"{0}\", \"success\" : {1}, \"token\" : \"{2}\", \"message\" : \"{3}\" }}", id, (result) ? "true" : "false", token, message));
        }
    }
}
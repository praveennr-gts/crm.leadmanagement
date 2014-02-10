using System;
using System.Collections.Generic;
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

            switch (Action){
               
                case PageAction.Logout:
                    
                    AuthenticationManager.Remove(ActionParameters.token);
                    Session.Clear();
                    
                    token = "";
                    result = true;

                    break;
                case PageAction.Login:
                try
                {
                    LoginUser user = AuthenticationManager.SetLoginUser(ActionParameters);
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
            }

            Response.Write(string.Format("{{ \"success\" : {0}, \"token\" : \"{1}\" }}", (result) ? "true" : "false", token));
        }
    }
}
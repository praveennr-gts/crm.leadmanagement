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
                    //we will redirect user on site.master in js to home.aspx
                    AuthenticationManager.Remove(ActionParameters.token);
                    token = "";
                    result = true;
                    break;
                case PageAction.Login:
                try
                {
                    token = AuthenticationManager.SetLoginUser(ActionParameters);
                    if (!string.IsNullOrEmpty( token ))
                        result = true;
                }
                catch (Exception ex)
                {
                    //handle the error?
                }
                break;
                #region old code with session
                //try
                    //{
                    //    int idAccountGroup = ActionParameters.account;
                    //    string username = ActionParameters.username.ToLower();
                    //    string password = ActionParameters.username.ToLower();

                    //    int idAccount = int.Parse(username.Split('-')[0]);

                    //    Website website = LeadManagementHelper.GetAccountWebsite(idAccountGroup, idAccount);

                    //    if (website != null)
                    //    {
                    //        if (username.Split('-')[1] == "admin")
                    //        {
                    //            Broker broker = new Broker(idAccount, website);
                    //            if (broker.Exists())
                    //            {
                    //                Session["CRM_LoginUser"] = broker;
                    //                Session["CRM_LoginUser_Agents"] = broker.GetAgents();
                    //                result = true;
                    //            }
                    //        }
                    //        else
                    //        {
                    //            Agent agent = new Agent(username, website);
                    //            if (agent.Exists())
                    //            {
                    //                Session["CRM_LoginUser"] = agent;
                    //                Session["CRM_LoginUser_Agents"] = agent.GetAgents();
                    //                result = true;
                    //            }
                    //        }
                    //    }

                    //}
                    //catch (Exception ex)
                    //{

                    //}
                //break;
                #endregion

            }

            Response.Write(string.Format("{{ \"success\" : {0}, \"token\" : \"{1}\" }}", (result) ? "true" : "false", token));
        }
    }
}
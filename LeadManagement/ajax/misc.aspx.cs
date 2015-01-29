using System;
using System.Collections.Generic;
using System.Net;
using System.Web;
using Gabriels.CRM.LeadManagement;


namespace LeadManagement.Includes.ajax
{
    public  class Misc : BasePage
    {
        protected void Page_Load(object Sender, EventArgs E)
        {
            string returnValue = "";

           #region PageAction
            PageAction pageAction = PageAction.Login;
            try
            {
                if (HttpContext.Current.Request["action"] != null)
                {
                    pageAction = (PageAction)Enum.Parse(typeof(PageAction), HttpContext.Current.Request["action"], true);
                }
                else
                {
                    pageAction = PageAction.Login;
                }
            }
            catch (Exception ex)
            {
                HandleError((int)HttpStatusCode.InternalServerError, "Unauthorized action");
            }
            #endregion
           try
           {
               switch (pageAction)
               {
                   case PageAction.GetAccounts:
                       {
                           string hostName = ActionParameters.GetString("hostname");
                           List<KeyValuePair<int, string>> accounts = LeadManagementHelper.GetActiveAccountGroups(hostName);
                           ProcessActionResult resultAction = new ProcessActionResult
                                                                  {
                                                                      Status = true,
                                                                      Data = new {accounts = accounts.ToArray()}
                                                                  };
                           returnValue = LeadManagementHelper.Serialize(resultAction);
                           break;
                       }
               }
           }
           catch(Exception ex)
           {
               HandleError((int)HttpStatusCode.InternalServerError, "Error Getting Account");
           }

            

            Response.Write(returnValue);

        }
    }
}
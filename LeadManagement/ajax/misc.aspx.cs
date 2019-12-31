using Gabriels.CRM.LeadManagement;
using System;
using System.Net;
using System.Web;

namespace LeadManagement.Includes.ajax
{
    public class Misc : BasePage
    {

        protected void Page_Load(object Sender, EventArgs E)
        {
            var returnValue = string.Empty;
            var pageAction = PageAction.Login;
            try
            {
                if (HttpContext.Current.Request["action"] != null)
                {
                    pageAction = (PageAction) Enum.Parse(typeof(PageAction),
                        HttpContext.Current.Request["action"], true);
                }
                else
                {
                    pageAction = PageAction.Login;
                }
            }
            catch (Exception)
            {
                HandleError((int) HttpStatusCode.InternalServerError, "Unauthorized action");
            }

            try
            {
                if (pageAction == PageAction.GetAccounts)
                {
                    var hostName = ActionParameters.GetString("hostname");
                    var accounts = LeadManagementHelper.GetActiveAccountGroups(hostName);
                    var resultAction = new ProcessActionResult
                    {
                        Status = true,
                        Data = new {accounts = accounts.ToArray()}
                    };
                    returnValue = LeadManagementHelper.Serialize(resultAction);
                }
            }
            catch (Exception)
            {
                HandleError((int) HttpStatusCode.InternalServerError, "Error Getting Account");
            }

            Response.Write(returnValue);
        }
    }
}
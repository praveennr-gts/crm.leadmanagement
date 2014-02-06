using System;
using Gabriels.CRM.LeadManagement;

namespace LeadManagement.ajax
{
    public class Mobile : BaseAjaxPage
    {
        protected void Page_Load(object Sender, EventArgs E)
        {
            string returnValue = "";
            
            switch (Action)
            {
                case PageAction.RegisterPushNotification:
                    {
                        ProcessActionResult result = LeadManagementHelper.RegisterPushNotification(curLoginUser, ActionParameters);
                        returnValue = LeadManagementHelper.Serialize(result);
                        break;
                }

                case PageAction.UnRegisterPushNotification:
                    {
                        ProcessActionResult result = LeadManagementHelper.UnRegisterPushNotification(curLoginUser, ActionParameters);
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
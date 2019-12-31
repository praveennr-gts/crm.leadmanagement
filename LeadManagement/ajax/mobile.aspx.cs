using Gabriels.CRM.LeadManagement;
using System;

namespace LeadManagement.ajax
{
    public class Mobile : BaseAjaxPage
    {
        protected void Page_Load(object Sender, EventArgs E)
        {
            var currentUser = AuthenticationManager.CurrentUser;
            var returnValue = string.Empty;

            switch (Action)
            {
                case PageAction.RegisterPushNotification:
                {
                    var result = LeadManagementHelper.RegisterPushNotification(currentUser, ActionParameters);
                    returnValue = LeadManagementHelper.Serialize(result);
                    break;
                }

                case PageAction.UnRegisterPushNotification:
                {
                    var result = LeadManagementHelper.UnRegisterPushNotification(currentUser, ActionParameters);
                    returnValue = LeadManagementHelper.Serialize(result);
                    break;
                }
            }

            if (!Response.IsClientConnected)
            {
                return;
            }

            returnValue = returnValue.Trim();
            Response.Write(returnValue);
        }
    }
}
using System;
using Gabriels.CRM.LeadManagement;
using LeadManagement.Utilities;

namespace LeadManagement.ajax
{
    public class Mobile : BaseAjaxPage
    {
        protected void Page_Load(object Sender, EventArgs E)
        {
			var currentUser = AuthenticationManager.CurrentUser;

			string returnValue = "";
            
            switch (Action)
            {
                case PageAction.RegisterPushNotification:
                    {
                        ProcessActionResult result = LeadManagementHelper.RegisterPushNotification(currentUser, ActionParameters);
                        returnValue = LeadManagementHelper.Serialize(result);
                        break;
                }

                case PageAction.UnRegisterPushNotification:
                    {
                        ProcessActionResult result = LeadManagementHelper.UnRegisterPushNotification(currentUser, ActionParameters);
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
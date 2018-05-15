using System;
using System.Net;
using Gabriels.CRM.BusinessLayer.Entities.Enums;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.LeadManagement;
using Gabriels.CRM.LeadCore;
using AuthenticationManager = Gabriels.CRM.LeadManagement.AuthenticationManager;


namespace LeadManagement.Includes.ajax{
   
    public class Notifications : BaseAjaxPage 
    {
        
        protected void Page_Load(object Sender, EventArgs E)
        {
	        var currentUser = AuthenticationManager.CurrentUser;

            String returnValue = "";
            bool result = false;
            switch (Action)
            {
                case PageAction.ViewAllNotifications:
                    {
						if (!AuthorizationManager.IsUserAuthorized(PermissionKey.RouteLead))
                        {
                           HandleError((int)HttpStatusCode.InternalServerError, "Not supported");
                        }
                        Notification notification = NotificationController.GetLeadRoutingList();
                        returnValue = LeadManagementHelper.Serialize(new ProcessActionResult{Status=notification.Status, Message="", Data=new{notification=notification}});
                        break;
                    }
          
               #region Case AcknowledgeLeadRouting

                case PageAction.AcknowledgeLeadRouting:
                    {
						if (!AuthorizationManager.IsUserAuthorized(PermissionKey.RouteLead))
                        {
                            HandleError((int)HttpStatusCode.InternalServerError, "Not supported");
                        }                       
                        var idlead = NotificationController.AcknowledgeLeadRouting(ActionParameters.GetString("verificationcode"));

                        result = idlead > -1;
                        ProcessActionResult actionResult  = new ProcessActionResult
                            {
                                Status = result,
                                Message = result ? "" : "Error Acknowledging LeadRouting",
                                Data = new { IdLead = idlead }
                            };
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;
                    }
                    #endregion

            }

            if (!Response.IsClientConnected) return;
            returnValue = returnValue.Trim();
            Response.Write(returnValue);

        }
    }
}
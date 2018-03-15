using System;
using System.Collections.Generic;
using System.Net;
using Gabriels.CRM.LeadManagement;
using Gabriels.CRM.LeadCore;
using LeadManagement.Utilities;

namespace LeadManagement.Includes.ajax{
   
    public class Notifications : BaseAjaxPage 
    {
        
        protected void Page_Load(object Sender, EventArgs E)
        {
	        var currentUser = ApplicationUser.Current;

            String returnValue = "";
            bool result = false;
            switch (Action)
            {
                case PageAction.ViewAllNotifications:
                    {
                        if (currentUser.RecordType != RecordType.Agent)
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
                        if (currentUser.RecordType != RecordType.Agent)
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
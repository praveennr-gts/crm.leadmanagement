using System;
using System.Collections.Generic;
using System.Net;
using Gabriels.CRM.LeadManagement;
using Gabriels.CRM.LeadCore;

namespace LeadManagement.Includes.ajax{
   
    public class Notifications : BaseAjaxPage 
    {
        
        protected void Page_Load(object Sender, EventArgs E)
        {
            String returnValue = "";
            bool result = false;
            switch (Action)
            {
                case PageAction.ViewAllNotifications:
                    {
                        if (curLoginUser.RecordType != RecordType.Agent)
                        {
                           HandleError((int)HttpStatusCode.InternalServerError, "Not supported");
                        }
                        Notification notification = NotificationController.GetLeadRoutingList();
                        returnValue = LeadManagementHelper.Serialize(new ProcessActionResult{Status=notification.Status, Message="", Data=new{notification=notification}});
                        break;
                    }
               case PageAction.AcknowledgeLeadRouting:
                    {
                        if (curLoginUser.RecordType != RecordType.Agent)
                        {
                            HandleError((int)HttpStatusCode.InternalServerError, "Not supported");
                        }
                        returnValue = LeadManagementHelper.Serialize(curLoginUser.ProcessAction(PageAction.AcknowledgeLeadRouting, ActionParameters));
                        break;
                    }
               
            }

            if (!Response.IsClientConnected) return;
            returnValue = returnValue.Trim();
            Response.Write(returnValue);

        }
    }
}
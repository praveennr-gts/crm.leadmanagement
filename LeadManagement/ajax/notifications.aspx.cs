using System;
using System.Net;
using Gabriels.CRM.BusinessLayer.Entities.Enums;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.LeadManagement;
using Gabriels.CRM.LeadCore;
using AuthenticationManager = Gabriels.CRM.LeadManagement.AuthenticationManager;

namespace LeadManagement.Includes.ajax
{
    public class Notifications : BaseAjaxPage
    {
        protected void Page_Load(object Sender, EventArgs E)
        {
            var returnValue = string.Empty;
            switch (Action)
            {
                case PageAction.ViewAllNotifications:
                {
                    if (!AuthorizationManager.IsUserAuthorized(PermissionKey.RouteLead))
                    {
                        HandleError((int) HttpStatusCode.InternalServerError, "Not supported");
                    }

                    var notification = NotificationController.GetLeadRoutingList();
                    returnValue = LeadManagementHelper.Serialize(new ProcessActionResult
                    {
                        Status = notification.Status, Message = string.Empty, Data = new {notification = notification}
                    });
                    break;
                }

                case PageAction.AcknowledgeLeadRouting:
                {
                    if (!AuthorizationManager.IsUserAuthorized(PermissionKey.RouteLead))
                    {
                        HandleError((int) HttpStatusCode.InternalServerError, "Not supported");
                    }

                    var idLead = NotificationController.AcknowledgeLeadRouting(ActionParameters.GetString("verificationcode"));
                    var result = idLead > -1;

                    var actionResult = new ProcessActionResult
                    {
                        Status = result,
                        Message = result ? string.Empty : "Error Acknowledging LeadRouting",
                        Data = new {IdLead = idLead}
                    };

                    returnValue = LeadManagementHelper.Serialize(actionResult);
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
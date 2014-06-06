using System;
using System.Collections.Generic;
using System.Net;
using Gabriels.CRM.LeadManagement;

namespace LeadManagement.Includes.ajax{
   
    public class Notifications : BaseAjaxPage 
    {
        
        protected void Page_Load(object Sender, EventArgs E)
        {
            String returnValue = "";
            bool result = false;
            switch (Action)
            {
                case PageAction.ViewAll:
                    {
                        if (curLoginUser.UserType == UserType.Broker)
                        {
                           HandleError((int)HttpStatusCode.InternalServerError, "Not supported");
                        }
                        returnValue = LeadManagementHelper.Serialize(curLoginUser.GetLeadRoutingList());
                        break;
                    }
               case PageAction.AcknowledgeLeadRouting:
                    {
                        if (curLoginUser.UserType == UserType.Broker)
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
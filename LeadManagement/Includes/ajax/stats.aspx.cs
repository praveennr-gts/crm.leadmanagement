using System;
using System.Collections.Generic;
using Gabriels.CRM.LeadManagement;

namespace LeadManagement.Includes.ajax
{
    public class Stats : BaseAjaxPage
    {
        
        protected void Page_Load(object Sender, EventArgs E)
        {
            String returnValue = "";
            switch (Action)
            {
                case PageAction.ViewAll:
                    {
                        List<LatestLeadMessage> latestLeadMessage = curLoginUser.GetLatestLeadMessage();
                        returnValue = LeadManagementHelper.Serialize(latestLeadMessage.ToArray());
                        break;
                    }
             
            }
            if (!Response.IsClientConnected) return;
            returnValue = returnValue.Trim();
            Response.Write(returnValue);
        }
    }
}



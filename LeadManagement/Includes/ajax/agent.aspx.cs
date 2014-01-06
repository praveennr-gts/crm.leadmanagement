using System;
using System.Collections.Generic;
using System.Net;

using Gabriels.CRM.LeadManagement;

namespace LeadManagement.Includes.ajax
{
    public partial class agent : BaseAjaxPage
    {
        protected void Page_Load(object Sender, EventArgs E)
        {
            String returnValue = "";
            switch (Action)
            {
                case PageAction.ViewAll:
                    {
                        List<KeyValuePair<string, string>> myagents = curLoginUserAgents;
                        //List<KeyValuePair<string, string>> myagents = curLoginUser.GetAgents();
                        returnValue = LeadManagementHelper.Serialize(myagents.ToArray());
                        break;
                    }
                case PageAction.Detail:
                    {
                       break;
                    }
            }
            if (!Response.IsClientConnected) return;
            returnValue = returnValue.Trim();
            Response.Write(returnValue);
        }
    }
}
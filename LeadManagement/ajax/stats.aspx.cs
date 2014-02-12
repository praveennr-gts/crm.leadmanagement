using System;
using System.Collections.Generic;
using System.Linq;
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
                case PageAction.GetLeadMessage:
                    {
                        List<LatestLeadMessage> latestLeadMessage = curLoginUser.GetLatestLeadMessage();
                        returnValue = LeadManagementHelper.Serialize(latestLeadMessage.ToArray());
                        break;
                    }
                    case PageAction.GetLeadCount:
                    {
                        List<int> latestLeadCount = curLoginUser.GetLatestLeadCount();
                        returnValue = LeadManagementHelper.Serialize(latestLeadCount.ToArray());
                        break;
                    }
                case PageAction.GetLeadStatusCount:
                    {
                        List<KeyValuePair<Status, int>> leadStatusCount = curLoginUser.GetLeadStatusCount();
                        var result = leadStatusCount.Select(Kvp => new
                                                                                {
                                                                                    IdLeadStatus = (int) Kvp.Key, Name = Enum.GetName(typeof (Status), Kvp.Key), CNT = Kvp.Value
                                                                                }).ToList();
                        returnValue = LeadManagementHelper.Serialize(result.ToArray());
                        break;
                    }
            }
            if (!Response.IsClientConnected) return;
            returnValue = returnValue.Trim();
            Response.Write(returnValue);
        }
    }
}



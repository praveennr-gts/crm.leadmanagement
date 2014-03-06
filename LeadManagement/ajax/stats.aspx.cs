using System;
using System.Collections.Generic;
using System.Linq;
using Gabriels.CRM.LeadCore.Utilities;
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
                        List<KeyValuePair<string,int>> latestLeadCount = curLoginUser.GetLatestLeadCount();
                        returnValue = LeadManagementHelper.Serialize(latestLeadCount.ToArray());
                        break;
                    }
                case PageAction.GetLeadStatusCount:
                    {
                        List<KeyValuePair<string, int>> leadStatusCount = curLoginUser.GetLeadStatusCount();
                        var result = leadStatusCount.Select(Kvp => new
                                                                                {
                                                                                    name = Kvp.Key, count = Kvp.Value
                                                                                }).ToList();
                        returnValue = LeadManagementHelper.Serialize(result.ToArray());
                        break;
                    }
                case PageAction.GetSuggest:
                    {
                        //we are going to add logic here

                        //List<object> suggest = new List<object>();
                        //suggest.Add(new { Name = "NEW HAMPSHIRE,USA", Id = 130 });
                        //suggest.Add(new { Name = "NEW JERSEY,USA", Id = 131 });
                        //suggest.Add(new { Name = "DYKER PARK,NEW YORK,NY,USA", Id = 109785 });
                        //returnValue = LeadManagementHelper.Serialize(suggest.ToArray());

                        EndecaUtility.SetConnection(curLoginUser.Website.IdWebsite);
                        List<KeyValuePair< string, long> > suggest =  EndecaUtility.GetSuggestList(ActionParameters.keyword, new List<int>{1, 2, 3, 4}, curLoginUser.Country.Value);
                        returnValue = LeadManagementHelper.Serialize(suggest.ToArray());

                        break;

                    }
            }
            if (!Response.IsClientConnected) return;
            returnValue = returnValue.Trim();
            Response.Write(returnValue);
        }
    }
}



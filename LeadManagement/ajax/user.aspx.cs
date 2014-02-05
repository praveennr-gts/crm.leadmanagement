using System;
using System.Collections.Generic;
using System.Net;

using Gabriels.CRM.LeadManagement;

namespace LeadManagement.Includes.ajax
{
    public class user : BaseAjaxPage
    {
        protected void Page_Load(object Sender, EventArgs E)
        {
            String returnValue = "";
            switch (Action)
            {
                case PageAction.ViewAll:
                    {
                        List<KeyValuePair<string, string>> myagents = curLoginUser.Agents;
                        returnValue = LeadManagementHelper.Serialize(myagents.ToArray());
                        break;
                    }
              
                case PageAction.Detail:
                    {
                        //IdAccount: IdAccount
                        //IdUser: IdAgent / IdBroker
                        //UserType: 0 - Agent / 1 - Broker
                        //Name: Agent Name / Broker Name

                        var currUserDetailDataObject =
                            new
                                {
                                    IdAccount = curLoginUser.IdAccount,
                                    IdUser = curLoginUser.IdUser,
                                    UserType = Enum.GetName(typeof(UserType), curLoginUser.UserType),
                                    Name = curLoginUser.Name
                                };
                        returnValue = LeadManagementHelper.Serialize(currUserDetailDataObject);
                        break;
                    }
            }
            if (!Response.IsClientConnected) return;
            returnValue = returnValue.Trim();
            Response.Write(returnValue);
        }
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Gabriels.CRM.LeadCore.Exceptions;
using Gabriels.CRM.LeadManagement;

namespace LeadManagement.Includes.ajax
{
   
    public class CurrentUserLeads : BaseAjaxPage
    {
        protected void Page_Load(object Sender, EventArgs E)
        {
            String returnValue = "";
            switch (Action)
                {
                    case PageAction.ViewAll:
                        {
                             List<Lead> myleads = curLoginUser.GetLeads();
                             returnValue = LeadManagementHelper.Serialize(myleads.ToArray());
                             break;
                        }
                        case PageAction.Detail:
                        {
                            if (ActionParameters.idlead > 0)
                            {
                                Lead lead = curLoginUser.GetLead(ActionParameters.idlead);
                                if (!lead.Valid)
                                {
                                    //set error 500
                                    HandleError((int)HttpStatusCode.InternalServerError, "Unauthorized lead");
                                }
                                lead.SetContactListings();
                                lead.SetSavedEntries(EntryType.Listing, curLoginUser.WebsiteUrl);
                                lead.SetSavedEntries(EntryType.Search, curLoginUser.WebsiteUrl);
                
                                returnValue = LeadManagementHelper.Serialize(lead);
                            }
                            else
                            {
                                HandleError((int)HttpStatusCode.InternalServerError, "Invalid parameters for action");
                            }
                            break;
                        }
                    case PageAction.Reassign:
                        {
                            Lead lead = curLoginUser.GetLead(ActionParameters.idlead);
                            if (!lead.Valid)
                            {
                                //set error 500
                                HandleError((int)HttpStatusCode.InternalServerError, "Unauthorized lead");
                            }
                            bool result = curLoginUser.ProcessAction(PageAction.Reassign, ActionParameters);
                            returnValue = LeadManagementHelper.Serialize(result);
                            break;
                        }


            }
            if (!Response.IsClientConnected) return;
            returnValue = returnValue.Trim();
            Response.Write(returnValue);
        }
        
    }
}
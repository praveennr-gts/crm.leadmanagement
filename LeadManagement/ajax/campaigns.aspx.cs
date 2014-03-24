using System;
using System.Collections.Generic;
using Gabriels.CRM.LeadManagement;

namespace LeadManagement.Includes.ajax
{


    public class Campaigns : BaseAjaxPage
    {
        protected void Page_Load(object Sender, EventArgs E)
        {
            String returnValue = "";
            bool result = false;
            switch (Action)
            {
                case PageAction.ViewAll:
                    {
                       List<Campaign> campaigns = curLoginUser.GetCampaigns();
                       returnValue = LeadManagementHelper.Serialize(campaigns);
                       break;
                    }
               
                case PageAction.Detail:
                    {
                       break;
                    }
                case PageAction.AddLeadCampaign:
                case PageAction.UpdateCampaignFilters:
                case PageAction.UpdateCampaignStatus:
                case PageAction.UpdateCampaignFreequency:
                case PageAction.UpdateCampaignName:
                    {
                        ProcessActionResult actionResult = curLoginUser.ProcessAction(Action, ActionParameters);
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;
                    }
             
            }

            if (!Response.IsClientConnected) return;
            // TODO: enable for loader testing and then remove it!
            // Thread.Sleep((int)TimeSpan.FromSeconds(3).TotalMilliseconds);
            returnValue = returnValue.Trim();
            Response.Write(returnValue);
        }
    }

}
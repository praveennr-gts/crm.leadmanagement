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
            CampaignType type = CampaignType.ListingSearch;
            
            try
            {
                type = (CampaignType) ActionParameters.campaigntype;
            }
            catch (Exception ex)
            {
                //let type be listingsearch
            }

            if(type==CampaignType.ListingSearch)
            {
                switch (Action)
                {
                    case PageAction.ViewAll:
                        {

                            List<ListingSearch> searches = curLoginUser.GetListingSearches();
                            returnValue = LeadManagementHelper.Serialize(searches);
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
                
            }
            else if(type==CampaignType.Workflow)
            {
                switch (Action)
                {
                    case PageAction.ViewAll:
                        {

                            List<Workflow> workflow = curLoginUser.GetWorkflows();
                            returnValue = LeadManagementHelper.Serialize(workflow);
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
                
            }

            if (!Response.IsClientConnected) return;
            // TODO: enable for loader testing and then remove it!
            // Thread.Sleep((int)TimeSpan.FromSeconds(3).TotalMilliseconds);
            returnValue = returnValue.Trim();
            Response.Write(returnValue);
        }
    }

}
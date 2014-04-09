using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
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
                type = (CampaignType)ActionParameters.GetInt("campaigntype");
            }
            catch (Exception ex)
            {
                //let type be listingsearch
            }

            switch (Action)
            {
                case PageAction.ViewAll:
                    {
                        if(type == CampaignType.ListingSearch)
                        {
                            List<ListingSearch> searches = curLoginUser.GetListingSearches();
                            returnValue = LeadManagementHelper.Serialize(searches);
                                
                        }
                        else
                        {
                            List<Workflow> workflows = curLoginUser.GetWorkflows();
                            returnValue = LeadManagementHelper.Serialize(workflows);
                        }
                            
                        break;
                    }

                case PageAction.Detail:
                    {
                        Campaign campaign = curLoginUser.GetCampaign(ActionParameters.GetInt("idcampaign"));
                        if(campaign!=null && campaign.Valid)
                        {

                            returnValue = LeadManagementHelper.Serialize(campaign);
                        }
                        break;
                    }
                case PageAction.AddLeadCampaign:
                case PageAction.UpdateCampaignFilters:
                case PageAction.UpdateCampaignStatus:
                case PageAction.UpdateCampaignFrequency:
                case PageAction.UpdateCampaignName:
                    {
                        ProcessActionResult actionResult = curLoginUser.ProcessAction(Action, ActionParameters);
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;
                    }
                case PageAction.GetCampaignEmails:
                    {
                        int id = ActionParameters.GetInt("idcampaign");
                        Campaign campaign = curLoginUser.GetCampaign(ActionParameters.GetInt("idcampaign"));
                        if(campaign.Valid )
                        {
                            DataRowCollection data = CampaignController.GetCampaignEmails(id);
                            List<Object> campaignEmails = new List<object>();
                            foreach(DataRow dr in data)
                            {
                                List<Listing> listings = new List<Listing>();
                                List<object> records = new List<object>();
                                if(dr.Table.Columns.Contains("IdRecords"))
                                {
                                    listings = curLoginUser.GetListingsByIds(Convert.ToString(dr["IdRecords"]));
                                    records.AddRange(listings.Select(L => new {IdRecord = L.IdListing, Address = L.AddressDisplay, SEOUrl = L.SeoURL, Thumbnail = L.PropertyThumbnail}).Cast<object>());
                                }


                                var campaignEmail = new
                                {
                                    DateCreated = dr.Table.Columns.Contains("DateCreated")? Convert.ToString(dr["DateCreated"]):"",
                                    IdRecords = dr.Table.Columns.Contains("IdRecords") ? Convert.ToString(dr["IdRecords"]) : "",
                                    Status = dr.Table.Columns.Contains("ValidationStatus") ? Enum.GetName(typeof(ValidationStatus), Convert.ToInt32(dr["ValidationStatus"])) : "",
                                    DateValidated = dr.Table.Columns.Contains("DateValidated") ? Convert.ToString(dr["DateValidated"]) : "",
                                    ValidationGuid = dr.Table.Columns.Contains("ValidationGuid") ? Convert.ToString(dr["ValidationGuid"]) : "",
                                    Listings = records.ToArray()
                                    
                                };
                                
                                campaignEmails.Add(campaignEmail);
                            }
                            returnValue = LeadManagementHelper.Serialize(campaignEmails.ToArray());
                        }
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
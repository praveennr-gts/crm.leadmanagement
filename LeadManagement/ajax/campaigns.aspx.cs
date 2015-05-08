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
            ProcessActionResult actionResult;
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
                #region ViewAll
                case PageAction.ViewAll:
                    {
                        if(type == CampaignType.ListingSearch)
                        {
                            List<ListingSearchCampaign> searches = curLoginUser.GetListingSearches();
                            actionResult = new ProcessActionResult
                                               {Status = true, Data = new  {campaigns = searches}};
                            returnValue = LeadManagementHelper.Serialize(actionResult);
                        }
                        else if(type== CampaignType.MassEmail)
                        {
                            List<MassEmailCampaign> massEmails = curLoginUser.GetMassEmails();
                            actionResult = new ProcessActionResult 
                                                { Status = true, Data = new { campaigns = massEmails } };
                            returnValue = LeadManagementHelper.Serialize(actionResult); 
                        }
                        else if(type == CampaignType.DripMarketing)
                        {
                            List<DripMarketingCampaign> dripMarkCampaigns = curLoginUser.GetDripMarketingCampaigns();
                            actionResult = new ProcessActionResult
                                                { Status = true, Data = new { campaigns = dripMarkCampaigns } };
                            returnValue = LeadManagementHelper.Serialize(actionResult); 
                        }
                        break;
                    }
                #endregion
                #region GetWorkflowData
                case PageAction.GetWorkflowData:
                    {
                        List<WorkflowTask> tasks = curLoginUser.GetDripMarketingCampaignById(ActionParameters.GetInt("idcampaign"));
                        actionResult = new ProcessActionResult { Status = true, Data = new { workflowdata = tasks.ToArray() } };
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;
                    }
                #endregion
                #region GetWorkflows
                case PageAction.GetWorkflows:
                    {
                        
                        List<DripMarketingWorkflow> workflows = curLoginUser.GetDripMarketingWorkflows();
                        actionResult = new ProcessActionResult {Status = true, Data = new {workflows = workflows}};
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                         break;
                    }
                #endregion
                #region Detail
                case PageAction.Detail:
                    {
                        ListingSearchCampaign lSearch = curLoginUser.GetListingSearch(ActionParameters.GetInt("idcampaign"));
                        if (lSearch != null)
                        {
                            actionResult = new ProcessActionResult {Status = true, Data = new {campaign=lSearch}};
                            returnValue = LeadManagementHelper.Serialize(actionResult);
                        }
                        else
                        {
                            returnValue = LeadManagementHelper.Serialize(new ProcessActionResult { Status = false, Data = null});
                        }
                        break;
                    }
                #endregion
                #region GetCampaignEmails
                case PageAction.GetCampaignEmails: //TODO:refactor to return ProcessActionResult
                    {
                        int id = ActionParameters.GetInt("idcampaign");
                        ListingSearchCampaign campaign = curLoginUser.GetListingSearch(ActionParameters.GetInt("idcampaign"));
                        if (campaign != null)
                        {
                            DataRowCollection data = CampaignController.GetCampaignEmails(id);
                            List<Object> campaignEmails = new List<object>();
                            List<DataRow> lstRows = data.OfType<DataRow>().ToList();
                            List<int> ids =
                                lstRows.Select(Row => Convert.ToInt32(Row["IdCampaignEmail"])).Distinct().ToList();


                            foreach (int i in ids)
                            {
                                List<DataRow> rows = lstRows.Where(R => Convert.ToInt32(R["IdCampaignEmail"]) == i).ToList();

                                var campaignEmail = new
                                {
                                    IdCampaignEmail = i,
                                    DateCreated =
                                        rows[0].Table.Columns.Contains("DateCreated")
                                            ? Convert.ToString(rows[0]["DateCreated"])
                                            : "",
                                    IdRecords =
                                        rows[0].Table.Columns.Contains("IdRecords")
                                            ? Convert.ToString(rows[0]["IdRecords"])
                                            : "",
                                    Status =
                                        rows[0].Table.Columns.Contains("ValidationStatus")
                                            ? Enum.GetName(typeof(ValidationStatus),
                                                           Convert.ToInt32(
                                                               rows[0]["ValidationStatus"]))
                                            : "",
                                    DateValidated =
                                        rows[0].Table.Columns.Contains("DateValidated")
                                            ? Convert.ToString(rows[0]["DateValidated"])
                                            : "",
                                    ValidationGuid =
                                        rows[0].Table.Columns.Contains("ValidationGuid")
                                            ? Convert.ToString(rows[0]["ValidationGuid"])
                                            : "",
                                    Listings = new List<object>()

                                };

                                var listing =
                                    rows.Select(
                                        L =>
                                        new
                                        {
                                            IdRecord = Convert.ToString(L["IdRecord"]),
                                            Title = Convert.ToString(L["Title"]),
                                            SEOUrl =
                                        String.Format("http://{0}/id/{1}", curLoginUser.Website.WebsiteUrl,
                                                      Convert.ToString(L["IdRecord"])),
                                            Thumbnail = Convert.ToString(L["PropertyThumbnail"])
                                        }).Cast<object>();
                                campaignEmail.Listings.AddRange(listing);
                                campaignEmails.Add(campaignEmail);
                            }
                            actionResult = new ProcessActionResult
                                               {Status = true, Data = new {campaignEmails = campaignEmails.ToArray()}};
                            returnValue = LeadManagementHelper.Serialize(actionResult);
                        }
                        else
                        {
                            returnValue = LeadManagementHelper.Serialize(new ProcessActionResult
                                               {Status = false, Data = null});
                        }
                        break;
                    }
                #endregion

                case PageAction.AddLeadCampaign:
                case PageAction.AddDripMarketingCampaign:
                case PageAction.UpdateLeadCampaign:
                case PageAction.UpdateCampaignFilters:
                case PageAction.UpdateCampaignStatus:
                case PageAction.UpdateCampaignFrequency:
                case PageAction.UpdateCampaignName:
                    {
                        actionResult = curLoginUser.ProcessAction(Action, ActionParameters);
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
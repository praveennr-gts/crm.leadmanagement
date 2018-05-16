using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.LeadManagement;
using Gabriels.CRM.ModuleContainer;
using LeadManagement.InternalClasses;

namespace LeadManagement.Includes.ajax

{
    public class Campaigns : BaseAjaxPage
    {
        protected void Page_Load(object Sender, EventArgs E)
        {
	        var currentUser = AuthenticationManager.CurrentUser;

			String returnValue = "";
            bool status = false;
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
                #region ApproveReject
                case PageAction.UpdateDripEmailStatus:
                    {
                        int processStatus = Convert.ToInt32(ActionParameters.GetInt("ProcessStatus"));
                        bool statusApproved = CampaignController.UpdateDripEmailStatus(ActionParameters.GetInt("IdDripEmail"), processStatus);
                        actionResult = new ProcessActionResult { Status = statusApproved };
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;
                    }

                #endregion
                #region GetQueueDripEmailPending
                case PageAction.GetQueueDripEmailPending:
                    {
                        int id = ActionParameters.GetInt("idcampaign");
                        QueueDripEmailPending queueDripEmail = CampaignController.GetQueueDripEmailPending(id);
                        actionResult = new ProcessActionResult { Status = (queueDripEmail!=null), Data = new { queueDripEmail = queueDripEmail } };
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;
                    }
                #endregion
                #region ViewAll

                case PageAction.ViewAll:
                    {
                        if(type == CampaignType.ListingSearch)
                        {
                            List<ListingSearchCampaign> searches = CampaignController.GetListingSearches();
                            actionResult = new ProcessActionResult
                                               {Status = true, Data = new  {campaigns = searches}};
                            returnValue = LeadManagementHelper.Serialize(actionResult);
                        }
                        else if(type== CampaignType.MassEmail)
                        {
                            List<MassEmailCampaign> massEmails = CampaignController.GetMassEmailCampaign();
                            
                            actionResult = new ProcessActionResult 
                                                { Status = true, Data = new { campaigns = massEmails } };
                            returnValue = LeadManagementHelper.Serialize(actionResult); 
                        }
                        else if(type == CampaignType.DripMarketing)
                        {
                            List<DripMarketingCampaign> dripMarkCampaigns = CampaignController.GetDripMarketingCampaigns();
                            actionResult = new ProcessActionResult
                                                { Status = true, Data = new { campaigns = dripMarkCampaigns } };
                            returnValue = LeadManagementHelper.Serialize(actionResult); 
                        }
                        break;
                    }
                #endregion
                #region GetWorkflows
                case PageAction.GetWorkflows:
                    {

                        int idCampaignType = ActionParameters.GetInt("type") > 0
                                                              ? ActionParameters.GetInt("type")
                                                              : (int)CampaignType.DripMarketing;
                        List<DripMarketingWorkflow> workflows = CampaignController.GetDripMarketingWorkflows(idCampaignType);

                        actionResult = new ProcessActionResult {Status = true, Data = new {workflows = workflows}};
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                         break;
                    }
                #endregion
                #region GetWorkflowById
                case PageAction.GetWorkflowById:
                    {

                        int idDripMarketingWorkflow = ActionParameters.GetInt("id");
                        DripMarketingWorkflow workflow =
                           CampaignController.GetDripMarketingWorkflowById(idDripMarketingWorkflow);
                        status = (workflow != null);
                        actionResult = new ProcessActionResult { Status = status, Data = new { workflow = workflow } };
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;
                    }
                #endregion
                #region GetWorkflowTasks
                case PageAction.GetWorkflowTasks:
                    {
                        int idDripMarketingWorkflow = ActionParameters.GetInt("id");
                        List<WorkflowTask> workflowTasks = CampaignController.GetDripMarketingWorkflowTasks(idDripMarketingWorkflow);
                        actionResult = new ProcessActionResult { Status = true, Data = new { workflowTasks = workflowTasks } };
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;
                    }
                #endregion
                #region Detail
                case PageAction.Detail:
                    {
                        ListingSearchCampaign lSearch = CampaignController.GetListingSearchById(ActionParameters.GetInt("idcampaign"));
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
                #region GetMassEmailReciepientGroups
                case PageAction.GetMassEmailReciepientGroups:
                    {
                        CampaignReciepientGroups campaign = CampaignController.GetMassEmailReciepientGroups(ActionParameters.GetInt("idcampaign"));
                        List<KeyValuePair<int, string>> contactsInfo = new List<KeyValuePair<int, string>>();
                        if (campaign != null){
                            
                            if(!String.IsNullOrEmpty(campaign.IdContacts) )
                            {
                                var contactsResult = ContactController.GetContacts(IdContacts:campaign.IdContacts, IncludeCompanyDetails: ActionParameters.GetBoolorNull("includeCompanyDetails"), IncludeLeadDetails: ActionParameters.GetBoolorNull("IncludeLeadDetails"));
                                List<Contact> contacts = (List<Contact>)contactsResult.Data;
                                contactsInfo = contacts.Where(
                                    A => campaign.IdContacts.Split(',').Contains(Convert.ToString(A.IdContact))).Select(
                                        C => !String.IsNullOrEmpty(C.Name)? new KeyValuePair<int, string>(C.IdContact, C.Name): new KeyValuePair<int, string>(C.IdContact, "Email")).ToList();
                                campaign.ContactsInfo = contactsInfo;
                            }
                            actionResult = new ProcessActionResult { Status = true, Data = new { groups = campaign } };
                            returnValue = LeadManagementHelper.Serialize(actionResult);
                        }
                        else
                        {
                            returnValue = LeadManagementHelper.Serialize(new ProcessActionResult { Status = false, Data = null });
                        }
                        break;
                    }
                #endregion
                #region GetCampaignEmails
                case PageAction.GetCampaignEmails: //TODO:refactor to return ProcessActionResult
                    {
                        int id = ActionParameters.GetInt("idcampaign");
                        ListingSearchCampaign campaign = CampaignController.GetListingSearchById(ActionParameters.GetInt("idcampaign"));
                        if (campaign != null)
                        {
                            DataRowCollection data = CampaignController.GetCampaignEmails(id);
                            DataRowCollection impressions = CampaignController.GetCampaignEmailImpressions(id);

                            List<DataRow> impressionsData = impressions.OfType<DataRow>().ToList();
                            List<Object> campaignEmails = new List<object>();
                            List<DataRow> lstRows = data.OfType<DataRow>().ToList();
                            List<int> ids =
                                lstRows.Select(Row => Convert.ToInt32(Row["IdCampaignEmail"])).Distinct().ToList();


                            foreach (int i in ids)
                            {
                                try
                                {

                                
                                List<ListingImpressions> campaignListingImpressions = new List<ListingImpressions>();
                                List<DataRow> rows = lstRows.Where(R => Convert.ToInt32(R["IdCampaignEmail"]) == i).ToList();
								var timezoneBL = Container.Resolve<ITimeZoneBL>();

                                    try
                                    {
                                
                                        campaignListingImpressions = impressionsData
                                            .Where(R => Convert.ToInt32(R["IdCampaignEmail"]) == i && Convert.ToInt32(R["ValidationStatus"]) == 10 && Convert.ToString(R["ClickThroughURL"]).IndexOf("/id/")>-1) //take only records for corresponding IdCampaignEmail
                                            .Select(M => new ListingImpressions{IdRecord = Convert.ToString(M["ClickThroughURL"]).Split(new string[] {"/id/"}, StringSplitOptions.None)[1],
                                                                                DateLogged  = timezoneBL.ConvertDateTimeToString(timezoneBL.ConvertToLocalDateTime(M["DateLogged"], AuthenticationManager.CurrentUser.UTCOffsetMinutes))}) //create listingImpressions object
                                            .GroupBy(I => I.IdRecord) //group same objects by IdRecord
                                            .Select(G => new ListingImpressions
                                                             {
                                                                 IdRecord = G.Key,
                                                                 DateLogged = String.Join(",", G.Select(D => D.DateLogged).ToArray()) //join the dates each listing was clicked by ,
                                                             }).ToList();

                                    }
                                    catch (Exception ex)
                                    {
                                        //
                                    }
                                
                                    var campaignEmail = new
                                    {
                                        IdCampaignEmail = i,
                                        DateCreated = timezoneBL.ConvertDateTimeToString(timezoneBL.ConvertToLocalDateTime(rows[0]["DateCreated"], AuthenticationManager.CurrentUser.UTCOffsetMinutes)) ?? String.Empty,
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
										DateValidated = timezoneBL.ConvertDateTimeToString(timezoneBL.ConvertToLocalDateTime(rows[0]["DateValidated"], AuthenticationManager.CurrentUser.UTCOffsetMinutes)) ?? String.Empty,
                                        ValidationGuid =
                                            rows[0].Table.Columns.Contains("ValidationGuid")
                                                ? Convert.ToString(rows[0]["ValidationGuid"])
                                                : "",
                                        Listings = new List<object>()

                                    };

                                    var listing =
                                        rows.Select(
                                            L =>
                                            new CampaignEmailListing
                                            {
                                                IdRecord = Convert.ToString(L["IdRecord"]),
                                                Title = Convert.ToString(L["Title"]),
                                                SEOUrl =
                                            String.Format("http://{0}/id/{1}", currentUser.Website.WebsiteUrl,
                                                          Convert.ToString(L["IdRecord"])),
                                                Thumbnail = Convert.ToString(L["PropertyThumbnail"]),
                                                DateLogged = campaignListingImpressions
                                                .Where(R => R.IdRecord == Convert.ToString(L["IdRecord"]))
                                                .Select(M => String.IsNullOrEmpty(M.DateLogged) ? new string[]{""} : M.DateLogged.Split(','))
                                                .FirstOrDefault()
                                            
                                           
                                            });

                                    campaignEmail.Listings.AddRange(listing);
                                    campaignEmails.Add(campaignEmail);
                                }
                                catch (Exception ex)
                                {
                                    //
                                }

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
                #region AddLeadCampaign
                case PageAction.AddLeadCampaign:
                    {
                        int IdCampaign = -1;
                        bool stat = false; 
                        var serializedFilters = string.IsNullOrEmpty(ActionParameters.GetString("filters"))
                           ? "{}"
                           : ActionParameters.GetString("filters");

                        KeyValuePair<string, string> temp  = ListingAlertSearchParametersConverter.ToXml(serializedFilters);

                        if(temp.Key == "") //no errors
                        {
                            IdCampaign = CampaignController.AddLeadCampaign(
                            currentUser.IdAppUser,
                            currentUser.IdAccountGroup,
                            currentUser.IdUser,
                            ActionParameters.GetString("Name"),
                            ActionParameters.GetInt("IdLead"),
                            ActionParameters.GetInt("Frequency"),
                            temp.Value,
                            ActionParameters.GetBoolorNull("active"));
                        }
                        stat = IdCampaign > 0;
                        actionResult =  new ProcessActionResult
                        {
                            Status = stat,
                            Message =
                                stat ? "" : "Error Adding Campaign",
                            Data = new { IdCampaign}
                        };

                        returnValue = LeadManagementHelper.Serialize(actionResult);                        
                        break;
                    }
                #endregion
                #region AddDripMarketingCampaign
                case PageAction.AddDripMarketingCampaign:
                    {
                        var driptype = ActionParameters.Exists("type")
                            ? ActionParameters.GetInt("type")
                            : (int)CampaignType.DripMarketing;

                         status = CampaignController.AddDripMarketingCampaign(ActionParameters.GetInt("idlead"),
                            ActionParameters.GetInt("dripmarketingworkflow"),
                            ActionParameters.GetString("StartDate"),
                            ActionParameters.GetString("IdListing"),                           
                            driptype);

                        List<DripMarketingCampaign> dripMarketing = null;
                        if (status)
                        {
                            if (driptype == (int)CampaignType.DripMarketing)
                            {
                                dripMarketing = CampaignController.GetDripMarketingCampaignsByIdLead(ActionParameters.GetInt("idlead"));
                            }
                            else if (driptype == (int)CampaignType.ListingDripWorkflow)
                            {
                                dripMarketing =
                                    CampaignController.GetDripMarketingCampaignsByIdListing(
                                        ActionParameters.GetString("IdListing"));
                            }
                        }

                        actionResult =  new ProcessActionResult
                        {
                            Status = status,
                            Message =
                                status ? "" : "Error Adding Campaign",
                            Data = new { DripCampaigns = status ? dripMarketing : null }
                        };
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;
                    }
                #endregion
                #region AddDripMarketingCampaignRecipients
                case PageAction.AddDripMarketingCampaignRecipients:
                    {
                        var dtype = ActionParameters.Exists("type")
                            ? ActionParameters.GetInt("type")
                            : (int)CampaignType.DripMarketing;
                         status = false;
                        var idleads = ActionParameters.GetString("idleads");

                        if (!string.IsNullOrEmpty(idleads))
                        {
                            var leads = idleads.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
                            foreach (var idlead in leads)
                            {
                                status = CampaignController.AddDripMarketingCampaign(Convert.ToInt32(idlead),
                                    ActionParameters.GetInt("dripmarketingworkflow"),                                    
                                    ActionParameters.GetString("StartDate"),
                                    ActionParameters.GetString("IdListing"),                                   
                                    dtype);
                            }

                            actionResult = new ProcessActionResult
                            {
                                Status = status,
                                Message =
                                    status ? "" : "Error Adding Some of the selected recipients"
                            };
                        }
                        else
                        {
                            actionResult = new ProcessActionResult
                            {
                                Status = false,
                                Message = "Error Adding Recipients"
                            };
                        }
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;
                    }
                #endregion
                #region UpdateDripMarketingCampaign
                case PageAction.UpdateDripMarketingCampaign:
                    {
                         status = CampaignController.UpdateDripMarketingCampaign(
                            ActionParameters.GetInt("IdDripEmail"),
                            ActionParameters.GetString("Subject"),
                            ActionParameters.GetString("Body"),
                            ActionParameters.GetString("ProcessStatus"));

                        actionResult = new ProcessActionResult
                        {
                            Status = status,
                            Message = status ? "" : "Error Updating Campaign"
                        };
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;
                    }
                #endregion
                #region CreateDripMarketingWorkflow
                case PageAction.CreateDripMarketingWorkflow:
                    {
                        var iddripmarketingworkflow =
                            CampaignController.CreateDripMarketingWorkflow(ActionParameters.GetString("Name"),
                                ActionParameters.GetString("Description"),
                                ActionParameters.GetIntOrNull(
                                    "IdDripMarketingWorkflow"),
                                FixedDate: ActionParameters.Exists("FixedDate") ? ActionParameters.GetString("FixedDate") : "N");
                        var success = iddripmarketingworkflow > 0;

                        actionResult =  new ProcessActionResult
                        {
                            Status = success,
                            Data = new { id = iddripmarketingworkflow },
                            Message = success ? "Success Creating Drip Workflow" : "Error Creating Drip Workflow"
                        };
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;
                    }
                #endregion
                #region UpdateDripMarketingWorkflow
                case PageAction.UpdateDripMarketingWorkflow:
                    {
                        var updateDripWorkflowStatus =
                            CampaignController.UpdateDripMarketingWorkflow(ActionParameters.GetInt("IdDripMarketingWorkflow"),
                                ActionParameters.GetString("Name"),
                                ActionParameters.GetString("Description"),                              
                                ActionParameters.Exists("FixedDate") ? (ActionParameters.GetString("FixedDate") == "Y" ? 'Y' : 'N') : 'N');

                        actionResult = new ProcessActionResult
                        {
                            Status = updateDripWorkflowStatus,
                            Message = updateDripWorkflowStatus ? "Success Updating Drip Workflow" : "Error Updating Drip Workflow"
                        };
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;
                    }
                #endregion
                #region UpdateCampaignStatus
                case PageAction.UpdateCampaignStatus:
                    {
                        var campaignTypeId = ActionParameters.GetInt("campaigntype");
                        var campaignType = Enum.IsDefined(typeof(CampaignType), campaignTypeId) ? 
                            (CampaignType)campaignTypeId : CampaignType.ListingSearch;

                         status = CampaignController.UpdateCampaignStatus(
                            ActionParameters.GetInt("idcampaign"), 
                            campaignType,
                            ActionParameters.GetBool("status"));
                        actionResult = new ProcessActionResult
                        {
                            Status = status,
                            Message =
                                status
                                    ? "Campaign status has been updated successfully"
                                    : "Error Updating Campaign Status"
                        };
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;
                    }
                #endregion
                #region RemoveWorkflowTask

                case PageAction.RemoveWorkflowTask:
                    {
                        status = CampaignController.RemoveWorkflowTask(ActionParameters.GetInt("idTask"), ActionParameters.GetInt("idWorkflow"));
                        actionResult = new ProcessActionResult { Status = status, Message = status ? "" : "Error removing task", Data = null };
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;
                    }

                #endregion
                #region RemoveWorkflow
                
                case PageAction.RemoveWorkflow:
                    {
                        status = CampaignController.RemoveWorkflow(ActionParameters.GetInt("idWorkflow"));
                        actionResult = new ProcessActionResult { Status = status, Message = status ? "" : "Error removing workflow", Data = null };
                        
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;
                    }
                #endregion
                #region DeleteListingSearchCampaign
                case PageAction.DeleteListingSearchCampaign:
                    {
                         status = CampaignController.DeleteListingSearchCampaign(
                            currentUser.IdAppUser,
                            ActionParameters.GetInt("idcampaign"),
                            currentUser.IdUser //question what is the meaning of IdAgent and CreatedBy???
                            );

                        actionResult = new ProcessActionResult
                        {
                            Status = status,
                            Message =
                                status
                                    ? "Campaign  have been deleted successfully"
                                    : "Error Deleting Campaign"
                        };
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;                        
                    }
                #endregion
                #region UpdateListingSearchCampaign
                case PageAction.UpdateListingSearchCampaign:
                    {
                        string filters = ActionParameters.GetString("filters");
                        if (!String.IsNullOrEmpty(filters))
                        {
                            KeyValuePair<string, string> temp = ListingAlertSearchParametersConverter.ToXml(ActionParameters.GetString("filters"));
                            if (temp.Key == String.Empty) //no error
                                filters = temp.Value;
                            else
                                ExceptionLogger.LogException(new CRMException(String.Format("UpdateListingSearchCampaign - convert filters to XML Error -  IdCampaign {0}, [{1}] ", ActionParameters.GetInt("idcampaign"), ActionParameters.GetString("filters"))));
                        }
                         status = CampaignController.UpdateListingSearchCampaign(
                            currentUser.IdAppUser, 
                            currentUser.IdAccountGroup, 
                            ActionParameters.GetInt("idcampaign"),
                            filters,
                            currentUser.IdUser, //question what is the meaning of IdAgent and CreatedBy???
                            ActionParameters.GetString("Name"),
                            ActionParameters.GetIntOrNull("Frequency"),
                            ActionParameters.GetBoolorNull("active"),
                            ActionParameters.GetBoolorNull("reset"));

                        actionResult = new ProcessActionResult
                        {
                            Status = status,
                            Message =
                                status
                                    ? "Campaign  have been updated successfully"
                                    : "Error Updating Campaign"
                        };
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;
                    }
                    #endregion

            }

            if (!Response.IsClientConnected) return;
            // TODO: enable for loader testing and then remove it!
            // Thread.Sleep((int)TimeSpan.FromSeconds(3).TotalMilliseconds);
            returnValue = returnValue.Trim();
            Response.Write(returnValue);
        }
    }

    public class CampaignEmailListing
    {
        public string IdRecord { get; set; }
        public string Title { get; set; }
        public string SEOUrl { get; set; }
        public string Thumbnail { get; set; }
        public string[] DateLogged { get; set; }
    }

    public class ListingImpressions
    {
        public string IdRecord { get; set; }
        public string DateLogged { get; set; }
    }


}
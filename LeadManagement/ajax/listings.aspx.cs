using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Net;
using System.Xml;
using Gabriels.CRM.LeadCore.Exceptions;
using Gabriels.CRM.LeadCore.Utilities;
using Gabriels.CRM.LeadManagement;
using Newtonsoft.Json;

namespace LeadManagement.Includes.ajax
{
    public class Listings : BaseAjaxPage
    {
        protected void Page_Load(object Sender, EventArgs E)
        {
            String returnValue = "";
            ProcessActionResult result;
            switch (Action)
            {
                //ajax/listings.aspx?action=ToCSV&filters=location=&pricemin=0&pricemax=500000&keyword=&beds=2&baths=3&channel=119604&openhouse=&datasourcetype=119212
                //The list of agents for filtered listings - if listings are to be downloaded as CSV then we will need more spec. page action definitions
                
                #region FilteredAgents and FilteredAgentsToCSV
                //case PageAction.FilteredAgentsToCSV :
                //case PageAction.FilteredAgents:
                //    {
                //        List<CSVAgentInfo> agents = curLoginUser.GetFitleredAgents(ActionParameters.GetString("agentfilter"));
                //        if (Action == PageAction.FilteredAgents)
                //        {
                //            result = new ProcessActionResult {Status = true, Data = new {filteredAgents = agents}};
                //            returnValue = LeadManagementHelper.Serialize(result);
                //        }
                //        else
                //        {
                //            returnValue = LeadManagementHelper.ToCsv<CSVAgentInfo>(",", agents,
                //                                   new List<string> { "AdvertiserName", 
                //                "AgentName", 
                //                "AgentEmail1",
                //                "AgentPhone1",
                //                "AgentPhone2"
                //            });
                //        }
                       
                //        break;
                //    }
                #endregion
                #region ViewAll
                case PageAction.ViewAll:
                    {
                        int type = ActionParameters.GetInt("type");
                        KeyValuePair<Int64, List<Listing>> listingWithCount = new KeyValuePair<long, List<Listing>>();
                        List<Listing> mylistings = new List<Listing>();
                        Int64 totalListingCount = 0;
                        if (type == 1) //active listing
                        {
                            listingWithCount = curLoginUser.GetFilteredListings(ActionParameters);
                            
                            mylistings = listingWithCount.Value;
                            totalListingCount = listingWithCount.Key;
                            //reset comments long - we dont need them on frontend 

                            foreach (Listing listing in mylistings)
                            {
                                listing.CommentsLong = "";
                            }  
                        }
                        else if(type == 2) //expired listings
                        {
                            listingWithCount = curLoginUser.GetExpiredListings(ActionParameters);
                            mylistings = listingWithCount.Value;
                            totalListingCount = listingWithCount.Key;

                        }
                        else if(type==3) //pocket listings
                        {
                            mylistings = curLoginUser.GetPocketListings();
                            totalListingCount = mylistings.Count;
                        }
                        else if(type==4)
                        {
                            KeyValuePair<Int64, List<Listing>> offlinelistingsResult = curLoginUser.GetFilteredListings(ActionParameters, Pipeline:Pipeline.OfflineListings);
                            totalListingCount = offlinelistingsResult.Key;
                            mylistings = offlinelistingsResult.Value;
                        }

                        if (ActionParameters.GetInt("count") > 0)
                            mylistings = mylistings.Take(ActionParameters.GetInt("count")).ToList();

                        result = new ProcessActionResult { Status = true, Data = new { totalListingCount = totalListingCount, listings = mylistings.ToArray() } };
                        returnValue = LeadManagementHelper.Serialize(result);
                        break;
                    }
                #endregion
                #region ViewMyListings
                case PageAction.ViewMyListings:
                    {
                        int type = ActionParameters.GetInt("type");
                        List<Listing> mylistings = new List<Listing>();
                        Int64 totalListingCount = 0;
                        if (type == 1) //active listing
                        {
                            KeyValuePair<Int64, List<Listing>> listingWithCount = curLoginUser.GetFilteredListings(ActionParameters, ListingFilterType.AgentListings);
                            
                            mylistings = listingWithCount.Value;
                            totalListingCount = listingWithCount.Key;
                            //reset comments long - we dont need them on frontend 

                            foreach (Listing listing in mylistings)
                            {
                                listing.CommentsLong = "";
                            }  
                        }else if(type==4)
                        {
                            //offline listings?
                            KeyValuePair<Int64, List<Listing>> offlinelistingsResult = curLoginUser.GetFilteredListings(ActionParameters, ListingFilterType.AgentListings, Pipeline.OfflineListings);
                            totalListingCount = offlinelistingsResult.Key;
                            mylistings = offlinelistingsResult.Value;

                        }
                        if (ActionParameters.GetInt("count") > 0)
                            mylistings = mylistings.Take(ActionParameters.GetInt("count")).ToList();

                        result = new ProcessActionResult { Status = true, Data = new { totalListingCount = totalListingCount, listings = mylistings.ToArray() } };
                        returnValue = LeadManagementHelper.Serialize(result);
                        break;
                    }
                #endregion
                #region ViewCompanyListings
                case PageAction.ViewCompanyListings:
                    {
                        int type = ActionParameters.GetInt("type");
                           
                        List<Listing> mylistings = new List<Listing>();
                        Int64 totalListingCount = 0;
                        if (type == 1) //active listing
                        {
                            KeyValuePair<Int64, List<Listing>> listingWithCount = curLoginUser.GetFilteredListings(ActionParameters, ListingFilterType.CompanyListings);
                            
                            mylistings = listingWithCount.Value;
                            totalListingCount = listingWithCount.Key;
                            //reset comments long - we dont need them on frontend 

                            foreach (Listing listing in mylistings)
                            {
                                listing.CommentsLong = "";
                                
                            }  

                        }
                        
                        if (ActionParameters.GetInt("count") > 0)
                            mylistings = mylistings.Take(ActionParameters.GetInt("count")).ToList();

                        result = new ProcessActionResult { Status = true, Data = new { totalListingCount = totalListingCount, listings = mylistings.ToArray() } };
                        returnValue = LeadManagementHelper.Serialize(result);
                        break;
                    }
                #endregion
                #region GetListingsByIds
                case PageAction.GetListingsByIds:
                    {
                        string Ids = ActionParameters.GetString("Ids");
                        List<Listing> mylistings = curLoginUser.GetListingsByIds(Ids);
                        List<string> arrIds = String.Join("^", mylistings.Select(L => L.IdAgents).ToArray()).Split(new [] { "^" }, StringSplitOptions.RemoveEmptyEntries).ToList();
                        arrIds = arrIds.Select(A => A.Split(new string[] { "-a-" }, StringSplitOptions.None)[1]).ToList();
                        List<ListingAgent> agents = curLoginUser.GetContactListingAgentInfo(arrIds.ToArray());

                        foreach (Listing listing in mylistings)
                        {
                            string[] temp = listing.IdAgents.Contains("^") ? listing.IdAgents.Split(new[] { "^" }, StringSplitOptions.RemoveEmptyEntries) : new string[] { listing.IdAgents };
                            temp = temp.ToList().Select(A => A.Split(new string[] { "-a-" }, StringSplitOptions.None)[1]).ToArray();
                            listing.ContactListingAgentInfo = agents.Where(C => temp.Contains(C.AgentId.ToString())).ToList();
                        }
                        result = new ProcessActionResult { Status = true, Data = new {listings = mylistings.ToArray() } };
                        returnValue = LeadManagementHelper.Serialize(result);
                        break;
                    }
                #endregion
                #region ViewSoldListings
                case PageAction.ViewSoldListings:
                    {
                        Int64 totalListingCount = 0;
                        
                        KeyValuePair<Int64, List<Listing>> listingWithCount = curLoginUser.GetFilteredListings(ActionParameters, ListingFilterType.AgentSoldListings);

                        List<Listing> soldListings = listingWithCount.Value;
                        totalListingCount = listingWithCount.Key;

                        foreach (Listing listing in soldListings)
                        {
                            listing.CommentsLong = "";
                        }


                        result = new ProcessActionResult { Status = true, Data = new { totalListingCount = totalListingCount, listings = soldListings.ToArray() } };
                        returnValue = LeadManagementHelper.Serialize(result);
                        break;
                    }
                #endregion
                #region PocketListingDetail
                case PageAction.PocketListingDetail:
                    {
                        Listing l = curLoginUser.GetPocketListing(ActionParameters.GetInt("idlisting"));
                        Dictionary<string, string> source = null;
                        if (l != null)
                        {
                            source = l.GetSource();
                        }
                        
                        Dictionary<string, List<KeyValuePair<string, string>>> filters = curLoginUser.GetSearchFilters();
                        string fileServiceUrl = LeadManagementHelper.FileServiceUrl;

                        if (filters.Count > 0)
                        {
                            result = new ProcessActionResult
                                         {
                                             Status = true,
                                             Data = new
                                                        {
                                                            Listing = source,
                                                            Filters = filters,
                                                            ServiceUrl = fileServiceUrl,
                                                            ContactInfo = new { ContactName = curLoginUser.RenderContext["AgentName"], 
                                                                                ContactPhone = curLoginUser.RenderContext["AgentPhonePrimary"],
                                                                                ContactEmail = curLoginUser.RenderContext["AgentEmail"],
                                                            }
                                                        }
                                         };

                           
                        }
                        else
                        {
                            result = new ProcessActionResult{Status=false};
                        }
                        returnValue = LeadManagementHelper.Serialize(result);
                        break;
                    }
                #endregion
                #region ListingNotes
                case PageAction.UpdateListingNote:
                    {
                        if (ActionParameters.GetInt("IdNote") != 0)
                        {

                            bool status = ListingController.UpdateListingNote(ActionParameters.GetInt("IdNote"), 
                                ActionParameters.GetString("Note"), curLoginUser.IdUser);
                            result = new ProcessActionResult { Status = status, Data = null };
                            returnValue = LeadManagementHelper.Serialize(result);
                        }
                        break;
                    }
                case PageAction.DeleteListingNote:
                    {
                        if (ActionParameters.GetInt("IdNote") != 0)
                        {

                            bool status = curLoginUser.DeleteListingNote(ActionParameters.GetInt("IdNote"));
                            result = new ProcessActionResult { Status = status, Data = null };
                            returnValue = LeadManagementHelper.Serialize(result);
                        }
                        break;
                    }
                case PageAction.GetListingNotes:
                    {
                        if (!String.IsNullOrEmpty(ActionParameters.GetString("idlisting")))
                        {

                            List<ListingNote> notes =
                                ListingController.GetListingNotes(ActionParameters.GetString("idlisting"));
                            //for each note lookup agent name


                            result = new ProcessActionResult { Status = (notes != null), Data = new { listingNotes = notes.ToArray()} };
                            returnValue = LeadManagementHelper.Serialize(result);
                        }
                        break;
                    }

                case PageAction.AddListingNote:
                    {
                        bool noteCreated =
                            ListingController.AddListingNote(ActionParameters.GetString("idlisting"), ActionParameters.GetString("Note"), curLoginUser.IdUser);
                        
                        result = new ProcessActionResult { Status = noteCreated};
                        returnValue = LeadManagementHelper.Serialize(result);
                        break;
                    }


                    #endregion
                #region ListingExpense
                case PageAction.DeleteListingExpense:
                    {
                        if (ActionParameters.GetInt("idlistingexpense")!=0)
                        {

                            bool status = ListingController.DeleteListingExpense(ActionParameters.GetInt("idlistingexpense"));

                            result = new ProcessActionResult { Status = status, Data = null  };
                            returnValue = LeadManagementHelper.Serialize(result);
                        }
                        break;
                    }
                case PageAction.AddListingExpense:
                    {
                        ListingExpense listingExpense =
                            ListingController.AddListingExpense(ActionParameters.GetString("idlisting"),
                                                           ActionParameters.GetString("Date"),
                                                           ActionParameters.GetString("Category"),
                                                           ActionParameters.GetDouble("Amount"),
                                                           ActionParameters.GetString("Comments"),
                                                           ActionParameters.GetString("Attachments"));
                        result = new ProcessActionResult { Status = (listingExpense!=null), Data = new { listingExpense = listingExpense } };
                        returnValue = LeadManagementHelper.Serialize(result);
                        break;
                    }
                case PageAction.GetListingExpense:
                    {
                        if (!String.IsNullOrEmpty(ActionParameters.GetString("idlisting")))
                        {

                            List<ListingExpense> expenses =
                                ListingController.GetListingExpenses(ActionParameters.GetString("idlisting"));

                            result = new ProcessActionResult { Status = (expenses != null), Data = new { listingExpense = expenses, categories = expenses != null ? expenses.Select(X => X.Category).Distinct() : null } };
                             returnValue = LeadManagementHelper.Serialize(result);
                        }
                        break;
                    }
                #endregion

                #region Detail, GetContactListingAgentInfo
                case PageAction.GetContactListingAgentInfo:
                    {
                       
                        try
                        {
                            var selectedlistings = (List<Dictionary<string, object>>)LeadManagementHelper.Deserialize(ActionParameters.GetString("listings"), typeof(List<Dictionary<string, object>>));

                            List<string> arrIds = String.Join("^", selectedlistings.Select(L => Convert.ToString(L["IdAgents"])).ToArray()).Split('^').ToList();
                            arrIds = arrIds.Select(A => A.Split(new string[] { "-a-" }, StringSplitOptions.None)[1]).ToList();                                                       
                            List<ListingAgent> agents = curLoginUser.GetContactListingAgentInfo(arrIds.ToArray());
                            
                            foreach (Dictionary<string, object> listing in selectedlistings)
                            {
                                string[] temp = Convert.ToString(listing["IdAgents"]).Contains("^") ? Convert.ToString(listing["IdAgents"]).Split('^') : new string[] { Convert.ToString(listing["IdAgents"]) };
                                temp = temp.ToList().Select(A => A.Split(new string[] { "-a-" }, StringSplitOptions.None)[1]).ToArray();
                                listing["ContactListingAgentInfo"] = agents.Where(C => temp.Contains(C.AgentId.ToString())).ToList();
                               
                            }
                            //string test = LeadManagementHelper.Serialize<List<Dictionary<string, object>>>(selectedlistings);
                            result = new ProcessActionResult { Status = true, Data = new { listings = selectedlistings }, Message="" };                           

                        }
                        catch (Exception ex)
                        {
                            result = new ProcessActionResult { Status = false, Data = ActionParameters.GetString("listings"), Message = "Error deserializing selected listings" };
                        }
                        
                        returnValue = LeadManagementHelper.Serialize(result);
                        break;

                    }
                case PageAction.Detail:
                    {
                        if (!String.IsNullOrEmpty(ActionParameters.GetString("idlisting"))){
                            int type = ActionParameters.GetInt("type");
                            Listing listing;
                            if (type == 3)
                            {
                                listing = curLoginUser.GetPocketListing(ActionParameters.GetInt("idlisting"));
                            }
                            else if (type == 4)
                            {
                                listing = curLoginUser.GetOfflineListing(ActionParameters.GetString("idlisting"));
                                if (String.IsNullOrEmpty(listing.CommentsLong))
                                {
                                    listing.CommentsLong = "";
                                }
                            }
                            else if (type == 2)
                            {
                                listing = curLoginUser.GetExpiredListing(ActionParameters.GetString("idlisting"));
                            }
                            else
                            {
                                listing = curLoginUser.GetListing(ActionParameters.GetString("idlisting"));
                            }

                            //DEPRECATED Listing Drip Marketing Campaign
                            //listing.DripMarketingCampaigns = CampaignController.GetDripMarketingCampaignsByIdListing(ActionParameters.GetString("idlisting"), curLoginUser.Token);
                            int IdAccountListing = listing.IdAccount == 0 ? curLoginUser.IdAccount : listing.IdAccount;
                            if (!curLoginUser.Configuration.GetBool("enableSingleAccount"))
                            {
                                //we should only pass IdAccount = 0 if “enableSingleAccount” feature is disabled.
                                IdAccountListing = 0;
                            }
                            listing.ContactListingAgentInfo = curLoginUser.GetContactListingAgentInfo(listing.IdAgents, IdAccountListing);
                            result = new ProcessActionResult { Status = (listing != null), Data = new { listing = listing, ServiceUrl= LeadManagementHelper.FileServiceUrl } };
                            returnValue = LeadManagementHelper.Serialize(result);
                        }

                        break;
                    }
                #endregion
                #region GetListingCalendarEvents
                case PageAction.GetListingCalendarEvents:
                    {
                        if (!String.IsNullOrEmpty(ActionParameters.GetString("idlisting")))
                        {
                            List<CalendarEvent> dripCalendarEvents =
                                curLoginUser.GetCalendarEvents(ActionParameters.GetString("idlisting"));
                            result = new ProcessActionResult { Status = true, Data = new {DripCalendarEvents = dripCalendarEvents } };
                            returnValue = LeadManagementHelper.Serialize(result);
                        }
                        break;
                    }

                #endregion
                #region GetListingByMLSId
                case PageAction.GetListingByMLSId:
                    {
                        if (!String.IsNullOrEmpty(ActionParameters.GetString("idmls")))
                        {
                            Listing listing = curLoginUser.GetListingByIdMLS(ActionParameters.GetString("idmls"), (Pipeline)ActionParameters.GetInt("pipeline"));
                            result = new ProcessActionResult {Status = (listing != null), Data = new {listing=listing}};
                            returnValue = LeadManagementHelper.Serialize(result);
                        }

                        break;
                    }
                #endregion
                    
                #region GetSearchFilters
                case PageAction.GetSearchFilters:
                    {
                        Dictionary<string, List<KeyValuePair<string, string>>> filters = curLoginUser.GetSearchFilters();
                        returnValue = LeadManagementHelper.Serialize(new ProcessActionResult{Data=new {filters=filters}, Status = (filters.Count!=0)});
                        break;
                    }
                #endregion
                #region GetInstructions
                case PageAction.GetInstructions:
                    {
                        Instructions instruct = curLoginUser.GetInstructions(ActionParameters.GetString("idlisting"));
                        result = new ProcessActionResult {Status = true, Data = new {instructions = instruct}};
                        returnValue = LeadManagementHelper.Serialize(result);
                        break;
                    }
                #endregion
                #region GetShowings
                case PageAction.GetShowings:
                    {
                        List<Showing> listingShowings = curLoginUser.GetShowings(ActionParameters.GetString("idlisting"));
                        result = new ProcessActionResult {Status = true, Data = new {showings = listingShowings}};
                        returnValue = LeadManagementHelper.Serialize(result);
                        break;
                    }
                #endregion
                #region GetAllShowings
                case PageAction.GetAllShowings:
                    {
                        List<Showing> listingShowings = curLoginUser.GetAllShowings();
                        result = new ProcessActionResult { Status = true, Data = new { showings = listingShowings } };
                        returnValue = LeadManagementHelper.Serialize(result);
                        break;
                    }
                #endregion
                #region UpdateInstructions,UpdateShowing,AddShowing,DeleteShowing,AddPocketListing,DeletePocketListing,UpdatePocketListing,AppendRecordLookup,RequestMarketPackage
                case PageAction.UpdateInstructions:
                case PageAction.UpdateShowing:
                case PageAction.AddShowing:
                case PageAction.DeleteShowing:
                case PageAction.AddPocketListing:
                case PageAction.DeletePocketListing:
                case PageAction.UpdatePocketListing:
                case PageAction.AppendRecordLookup:
                case PageAction.RequestMarketingPackage:
                    {
                        result = curLoginUser.ProcessAction(Action, ActionParameters);
                        returnValue = LeadManagementHelper.Serialize(result);
                        break;
                    }
                #endregion
                #region GetListingMarketingRequest
                case PageAction.GetListingMarketingRequest:
                    {
                        if (!String.IsNullOrEmpty(ActionParameters.GetString("IdListing")))
                        {
                            MarketingRequest marketingrequest = curLoginUser.GetListingMarketingRequest(ActionParameters.GetString("IdListing"));
                            result = new ProcessActionResult { Status = (marketingrequest != null), Data = new { marketingRequest = marketingrequest } };
                            returnValue = LeadManagementHelper.Serialize(result);
                        }

                        break;
                    }
                #endregion
                #region GetShowingAgents
                case PageAction.GetShowingAgents:
                    {
                        List<AgentInfo> myagents = curLoginUser.Agents;

                        List<Contact> showingAgents = curLoginUser.GetShowingAgents().OrderBy(C => C.Name).ToList();
                        returnValue =
                            LeadManagementHelper.Serialize(new ProcessActionResult
                                                               {Data = new {contacts=showingAgents}, Message = "", Status = true});
                        break;
                    }
                    

                    #endregion
                #region Property Website Logic
                    
                case PageAction.GetPropertyWebsite:
                    {
                        //ListingTypeEnum = { ACTIVE: 1, EXPIRED: 2, POCKET: 3, OFFLINE:4 };
                        string idListing = ActionParameters.GetString("idlisting");
                        if (!String.IsNullOrEmpty(idListing))
                        {
                            //idListing = idListing.Replace("-offline", "").Replace("-expired", "");
                            PropertyWebsite propertWebsite = curLoginUser.GetPropertyWebsite(idListing);
                            List<KeyValuePair<int, string>> themes = curLoginUser.GetPropertyWebsiteThemes();
                                returnValue =
                            LeadManagementHelper.Serialize(new ProcessActionResult { Data = new {themes=themes.ToArray(),  propertyWebsite = propertWebsite }, Message = "", Status = (propertWebsite.ProcessStatus != -1) });
                        }
                        
                        break;
                    }

                case PageAction.UpdatePropertyWebsiteSettings:
                    {
                        //ListingTypeEnum = { ACTIVE: 1, EXPIRED: 2, POCKET: 3, OFFLINE:4 };
                        
                        string siteSettings = ActionParameters.GetString("siteSettings");
                        int IdPropertyWebsite = ActionParameters.GetInt("IdPropertyWEbsite");
                        int ProcessStatus = ActionParameters.GetInt("ProcessStatus");

                        bool propertywebsitesettingsstatus = ListingController.UpdatePropertyWebsite(IdPropertyWebsite, ProcessStatus, SiteSettings: siteSettings);
                            returnValue =
                        LeadManagementHelper.Serialize(new ProcessActionResult {Status = propertywebsitesettingsstatus });                       

                        break;
                    }

                #endregion

                #region GetListingImperssions
                case PageAction.GetlistingImpressionsReportData:
                    {
                        ListingImpressionsReportData listingImpressions = curLoginUser.GetListingImpressions(ActionParameters.GetString("idlisting"), ActionParameters.GetInt("Mode"));
                        //only when listing impression data is available.
                       
                        result = new ProcessActionResult { Status = (listingImpressions.Impressions.Count > 0 || listingImpressions.LeadData.Count > 0), Data = new { listingImpressionsReportData = listingImpressions } };
                        returnValue = LeadManagementHelper.Serialize(result);
                        break;
                    }
                #endregion

                #region GetListingRawDataById
                case PageAction.GetListingRawDataById:
                    {
                       
                        returnValue = ListingController.GetListingRawDataById(ActionParameters.GetString("idlisting"));
                        break;
                    }

                    #endregion

                #region GetRecommendedListings
                case PageAction.GetRecommendedListings:
                    {
                        if (!String.IsNullOrEmpty(ActionParameters.GetString("RecommendedLeadToken")))
                        {
                            List<RecommendedListing> recommendedListings =
                                curLoginUser.GetRecommendedListings(ActionParameters.GetString("RecommendedLeadToken"));

                            result = new ProcessActionResult { Status = (recommendedListings!=null), Data = new { recommendedListings = recommendedListings } };
                            returnValue = LeadManagementHelper.Serialize(result);
                        }

                        break;
                    }
                #endregion

                #region EnhanceListing
                case PageAction.EnhanceListing:
                    {
                        string idListing = ActionParameters.GetString("idlisting");
                      
                        if (!String.IsNullOrEmpty(idListing))
                        {
                            if (ActionParameters.Exists("listingtype") && ActionParameters.GetInt("listingtype") == 4)
                            {
                                idListing += "-offline";
                            }
                            var status = curLoginUser.EnhanceListing(idListing, Request.UserHostAddress, ActionParameters);
                            
                            result = new ProcessActionResult { Status = status,Message = (status?"Success updating listing multimedia":"Error updating listing multimedia") };
                            returnValue = LeadManagementHelper.Serialize(result);
                        }

                        break;
                    }
                #endregion
                    
                #region SubmitListingDocumentForReview
                case PageAction.SubmitListingDocumentForReview:
                    {
                        int id = ActionParameters.GetInt("IdDocument");

                        if (id > 0)
                        {
                            bool status = ListingDocumentController.SubmitListingDocumentForReview(id);

                            result = new ProcessActionResult { Status = status, Message = status ? "Success submitting listing document for review": "Error submitting listing document for review"  };
                            returnValue = LeadManagementHelper.Serialize(result);
                        }

                        break;
                    }
                #endregion

                #region UpdateListingDocumentPrintApprovalStatus
                case PageAction.UpdateListingDocumentPrintApprovalStatus:
                    {
                        int id = ActionParameters.GetInt("IdDocument");
                        int idAppUser = ActionParameters.GetInt("IdAppUser");
                        int printApprovalStatus = ActionParameters.GetInt("PrintApprovalStatus");
                        

                        if (id > 0)
                        {
                            bool status = ListingDocumentController.UpdateListingDocumentPrintApprovalStatus(idAppUser, id, printApprovalStatus);

                            result = new ProcessActionResult { Status = status, Message = status ? "Success updating approval status of listing document" : "Error updating approval status of listing document" };
                            returnValue = LeadManagementHelper.Serialize(result);
                        }

                        break;
                    }
                #endregion

            }
            if (!Response.IsClientConnected) return;
            //Thread.Sleep((int)TimeSpan.FromSeconds(5).TotalMilliseconds);
            returnValue = returnValue.Trim();
            if (Action == PageAction.FilteredAgentsToCSV)
            {
                string attachment = String.Format("attachment; filename=SelectedListingsAgentInfo-{0}.csv", DateTime.Now.ToShortDateString());
                Response.Clear();
                Response.ClearHeaders();
                Response.ClearContent();
                Response.AddHeader("content-disposition", attachment);
                Response.ContentType = "text/csv";
                Response.AddHeader("Pragma", "public");
            }
            Response.Write(returnValue);
        }
    }

    
}
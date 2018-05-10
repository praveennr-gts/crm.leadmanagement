using System;
using System.Collections.Generic;
using System.Linq;
using Gabriels.CRM.BusinessLayer.Account;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.LeadCore.Utilities;
using Gabriels.CRM.LeadManagement;
using Gabriels.CRM.ModuleContainer;
using LeadManagement.InternalClasses;
using LeadManagement.Utilities;

namespace LeadManagement.Includes.ajax
{
    public class Listings : BaseAjaxPage
    {
		#region Account

	    public IAccountBL AccountBL { get; set; }

	    #endregion

        protected void Page_Load(object Sender, EventArgs E)
        {
			var currentUser = AuthenticationManager.CurrentUser;

			String returnValue = "";
            ProcessActionResult result;
            bool status = false;

            switch (Action)
            {
                //ajax/listings.aspx?action=ToCSV&filters=location=&pricemin=0&pricemax=500000&keyword=&beds=2&baths=3&channel=119604&openhouse=&datasourcetype=119212
                //The list of agents for filtered listings - if listings are to be downloaded as CSV then we will need more spec. page action definitions
                
                #region FilteredAgents and FilteredAgentsToCSV
                //case PageAction.FilteredAgentsToCSV :
                //case PageAction.FilteredAgents:
                //    {
                //        List<CSVAgentInfo> agents = currentUser.GetFitleredAgents(ActionParameters.GetString("agentfilter"));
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
                            listingWithCount = ListingController.GetFilteredListings(ActionParameters);
                            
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

                            string addressDisplay = ActionParameters.GetString("addressDisplay");
                            int loadedDaysAgo = 0;
                            bool showExclusive = ActionParameters.Exists("showExclusive") && ActionParameters.GetBool("showExclusive");
                            if (ActionParameters.Exists("loadedDaysAgo") && ActionParameters.GetInt("loadedDaysAgo") >= 0)
                            {
                                loadedDaysAgo = ActionParameters.GetInt("loadedDaysAgo");
                            }

                            listingWithCount = ListingController.GetExpiredListings(addressDisplay, showExclusive, loadedDaysAgo);
                            mylistings = listingWithCount.Value;
                            totalListingCount = listingWithCount.Key;

                            if (string.IsNullOrEmpty(addressDisplay) && !FeatureConfiguration.IsFeatureEnabled("enableExpiredListingsOnLoad"))
                            {
                                listingWithCount= new KeyValuePair<long, List<Listing>>(0, new List<Listing>());
                                mylistings = listingWithCount.Value;
                                totalListingCount = listingWithCount.Key;
                            }else
                            {
                                
                            }
                        }
                        else if(type==3) //pocket listings
                        {
                            mylistings = ListingController.GetPocketListings();
                            totalListingCount = mylistings.Count;
                        }
                        else if(type==4)
                        {
                            KeyValuePair<Int64, List<Listing>> offlinelistingsResult = ListingController.GetFilteredListings(ActionParameters, Pipeline:Pipeline.OfflineListings);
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
                            KeyValuePair<Int64, List<Listing>> listingWithCount = ListingController.GetFilteredListings(ActionParameters, ListingFilterType.AgentListings);
                            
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
                            KeyValuePair<Int64, List<Listing>> offlinelistingsResult = ListingController.GetFilteredListings(ActionParameters, ListingFilterType.AgentListings, Pipeline.OfflineListings);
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
                            KeyValuePair<Int64, List<Listing>> listingWithCount = ListingController.GetFilteredListings(ActionParameters, ListingFilterType.CompanyListings);
                            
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
                
                #region ViewSoldListings
                case PageAction.ViewSoldListings:
                    {
                        Int64 totalListingCount = 0;
                        
                        KeyValuePair<Int64, List<Listing>> listingWithCount = ListingController.GetFilteredListings(ActionParameters, ListingFilterType.AgentSoldListings);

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
                        Listing l = ListingController.GetPocketListing(ActionParameters.GetInt("idlisting"));
                        Dictionary<string, string> source = null;
                        if (l != null)
                        {
                            source = l.GetSource();
                        }
                        
                        Dictionary<string, List<KeyValuePair<string, string>>> filters = UserController.GetSearchFilters();
                        string fileServiceUrl = LeadManagementHelper.FileServiceUrl;

                        if (filters.Count > 0)
                        {
                            var context = UserController.GetRenderContext();
                            result = new ProcessActionResult
                                         {
                                             Status = true,
                                             Data = new
                                                        {
                                                            Listing = source,
                                                            Filters = filters,
                                                            ServiceUrl = fileServiceUrl,
                                                            ContactInfo = new { ContactName = context["AgentName"], 
                                                                                ContactPhone = context["AgentPhonePrimary"],
                                                                                ContactEmail = context["AgentEmail"],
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

                            status = ListingController.UpdateListingNote(ActionParameters.GetInt("IdNote"), 
                                ActionParameters.GetString("Note"), currentUser.IdUser);
                            result = new ProcessActionResult { Status = status, Data = null };
                            returnValue = LeadManagementHelper.Serialize(result);
                        }
                        break;
                    }
                case PageAction.DeleteListingNote:
                    {
                        if (ActionParameters.GetInt("IdNote") != 0)
                        {

                            status = ListingController.DeleteListingNote(ActionParameters.GetInt("IdNote"));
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
                            ListingController.AddListingNote(ActionParameters.GetString("idlisting"), ActionParameters.GetString("Note"), currentUser.IdUser);
                        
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

                            status = ListingController.DeleteListingExpense(ActionParameters.GetInt("idlistingexpense"));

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
                #region GetListingCalendarEvents
                case PageAction.GetListingCalendarEvents:
                    {
                        if (!String.IsNullOrEmpty(ActionParameters.GetString("idlisting")))
                        {
                            List<CalendarEvent> dripCalendarEvents =
                                CalendarController.GetCalendarEvents(ActionParameters.GetString("idlisting"));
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
                            Listing listing = ListingController.GetListingByIdMLS(ActionParameters.GetString("idmls"), (Pipeline)ActionParameters.GetInt("pipeline"));
                            result = new ProcessActionResult {Status = (listing != null), Data = new {listing=listing}};
                            returnValue = LeadManagementHelper.Serialize(result);
                        }

                        break;
                    }
                #endregion
                    
                #region GetSearchFilters
                case PageAction.GetSearchFilters:
                    {
                        Dictionary<string, List<KeyValuePair<string, string>>> filters = UserController.GetSearchFilters();
                        returnValue = LeadManagementHelper.Serialize(new ProcessActionResult{Data=new {filters=filters}, Status = (filters.Count!=0)});
                        break;
                    }
                #endregion
                #region GetInstructions
                case PageAction.GetInstructions:
                    {
                        Instructions instruct = ListingController.GetInstructions(ActionParameters.GetString("idlisting"));
                        result = new ProcessActionResult {Status = true, Data = new {instructions = instruct}};
                        returnValue = LeadManagementHelper.Serialize(result);
                        break;
                    }
                #endregion
                #region GetShowings
                case PageAction.GetShowings:
                    {
                        List<Showing> listingShowings = ListingController.GetShowings(ActionParameters.GetString("idlisting"));
                        result = new ProcessActionResult {Status = true, Data = new {showings = listingShowings}};
                        returnValue = LeadManagementHelper.Serialize(result);
                        break;
                    }
                #endregion
                #region GetAllShowings
                case PageAction.GetAllShowings:
                    {
                        List<Showing> listingShowings = ListingController.GetAllShowings();
                        result = new ProcessActionResult { Status = true, Data = new { showings = listingShowings } };
                        returnValue = LeadManagementHelper.Serialize(result);
                        break;
                    }
                #endregion

                #region Case UpdateInstructions

                case PageAction.UpdateInstructions:
                    {
                        status = ListingController.UpdateInstructions(ActionParameters.GetString("idlisting"),
                            ActionParameters.GetString("ifActive") == "No"
                                ? 'N'
                                : 'Y',
                            ActionParameters.GetString("ifVacant") == "No"
                                ? 'N'
                                : 'Y',
                            ActionParameters.GetInt("showingInstruct"),
                            ActionParameters.GetInt("entryInstruct"),
                            ActionParameters.GetString("instructDetails"),
                            ActionParameters.GetString("Note"));

                        result =  new ProcessActionResult
                        {
                            Status = status,
                            Message =
                                status
                                    ? "Success updating showing instructions"
                                    : "Error updating showing instructions"
                        };
                        returnValue = LeadManagementHelper.Serialize(result);
                        break;
                    }

                #endregion


                #region Case UpdateShowings

                case PageAction.UpdateShowing:
                    {
                        var idContct = ActionParameters.GetInt("agentName");
                        //create a new contact first and pass the id of a new contact 
                                          

                        if (idContct == -1)
                        {
                            Contact showingAgent = new Contact();
                            showingAgent.IdContactGroup = 1;
                            showingAgent.Tag = "Showing Agent";
                            showingAgent.Name = ActionParameters.GetString("Name");
                            showingAgent.Emails = new List<ContactEmail> { new ContactEmail(ActionParameters.GetString("Email")) };
                            showingAgent.Phones = new List<ContactPhone> { new ContactPhone(ActionParameters.GetString("Phone")) };
                            showingAgent.Company = new ContactCompany(ActionParameters.GetString("Company"));

                            
                            idContct = ContactController.ProcessAddContact(LeadManagementHelper.Serialize(showingAgent));
                        }

                        if (idContct > 0)
                        {
                            status = ListingController.UpdateShowing(ActionParameters.GetInt("IdShowing"),
                                ActionParameters.GetString("startDate"),
                                ActionParameters.GetString("endDate"),
                                idContct,
                                ActionParameters.GetInt("status"),
                                ActionParameters.GetString("note"),
                                ActionParameters.GetString("Buyer"));
                        }
                        else
                            status = false;

                        result =  new ProcessActionResult
                        {
                            Status = status,
                            Message = status ? "Success updating showing " : "Error updating showing"
                        };
                        returnValue = LeadManagementHelper.Serialize(result);
                        break;
                    }

                #endregion

                #region DeleteShowing

                case PageAction.DeleteShowing:
                    {
                        status = ListingController.DeleteShowing(ActionParameters.GetInt("idshowing"));
                        result= new ProcessActionResult
                        {
                            Status = status,
                            Message = status ? "Showing has been deleted" : "Error deleting showing"
                        };
                        returnValue = LeadManagementHelper.Serialize(result);
                        break;
                    }

                #endregion

                #region AddShowing

                case PageAction.AddShowing:
	            {
					var idAccountGroup = ActionParameters.GetInt("IdAccountGroup");
					var idAccount = ActionParameters.GetInt("IdAccount");
					var idAgents = ActionParameters.GetString("IdAgents");

					if ((AccountBL.IsAccountDataMatchedByCurrentContext(idAccountGroup, idAccount, idAgents) && AuthorizationManager.IsUserAuthorized(PermissionKey.ScheduleShowings))
						|| AuthorizationManager.IsUserAuthorized(PermissionKey.ScheduleShowingsForExternalListings))
	                {
		                var idContact = ActionParameters.GetInt("agentName");
                            if (idContact == -1)
                            {
                                //create a new contact first and pass the id of a new contact 
                                Contact showingAgent = new Contact();
                                showingAgent.IdContactGroup = 1;
                                showingAgent.Tag = "Showing Agent";
                                showingAgent.Name = ActionParameters.GetString("Name");
                                showingAgent.Emails = new List<ContactEmail> { new ContactEmail(ActionParameters.GetString("Email")) };
                                showingAgent.Phones = new List<ContactPhone> { new ContactPhone(ActionParameters.GetString("Phone")) };
                                showingAgent.Company = new ContactCompany(ActionParameters.GetString("Company"));
                                idContact = ContactController.ProcessAddContact(LeadManagementHelper.Serialize(showingAgent), LeadMode:false);
                            }

                            if (idContact > 0)
                            {
                                status = ListingController.AddShowing(ActionParameters.GetString("idlisting"),
                                    ActionParameters.GetString("startDate"),
                                    ActionParameters.GetString("endDate"),
                                    idContact,
                                    ActionParameters.GetInt("status"),
                                    ActionParameters.GetString("note"),
                                    ActionParameters.GetString("IdListingAgent"),
                                    ActionParameters.GetString("Buyer"));
                            }
                            else
                                status = false;
                        }

	                result =  new ProcessActionResult
                    {
                        Status = status,
                        Message = status ? "Success adding showing" : "Error adding showing"
                    };
                    returnValue = LeadManagementHelper.Serialize(result);
                    break;
                }

                #endregion
                        
                case PageAction.AddPocketListing:
                    {
                        var idListing = ListingController.AddPocketListing(ActionParameters.GetString("listinginfo"));
                        status = idListing != -1;

                        result =  new ProcessActionResult
                        {
                            Status = status,
                            Data = idListing,
                            Message = status ? "" : "Error Adding Pocket Listing"
                        };
                        returnValue = LeadManagementHelper.Serialize(result);
                        break;
                    }
                case PageAction.DeletePocketListing:
                    {
                        status = ListingController.DeletePocketListing(ActionParameters.GetInt("idlisting"));
                        result =  new ProcessActionResult
                        {
                            Status = status,
                            Message = status ? "" : "Error Deleting Listing"
                        };
                        returnValue = LeadManagementHelper.Serialize(result);
                        break;
                    }
                case PageAction.UpdatePocketListing:
                    {
                        status = ListingController.UpdatePocketListing(ActionParameters.GetInt("idlisting"), 
                            ActionParameters.GetString("listinginfo"), ActionParameters.GetString("active"));

                        result = new ProcessActionResult
                        {
                            Status = status,
                            Message =
                                status ? "" : "Error Updating Pocket Listing"
                        };
                        returnValue = LeadManagementHelper.Serialize(result);
                        break;
                    }

                #region AppendRecordLookup

                case PageAction.AppendRecordLookup:
                    {
                        status = ListingController.AppendRecordLookup(ActionParameters.GetString("idlisting"),
                            ActionParameters.GetString("thumbnail"),
                            ActionParameters.GetString("channel"),
                            ActionParameters.GetString("title"));

                        result= new ProcessActionResult
                        {
                            Status = status,
                            Message = status ? "Success" : "Error"
                        };
                        
                        returnValue = LeadManagementHelper.Serialize(result);
                        break;
                    }

                #endregion

                #region RequestMarketPackage

                case PageAction.RequestMarketingPackage:
                    {
                        status = ListingController.CreateListingMarketingRequest(ActionParameters.GetString("IdListing"),
                            ActionParameters.GetString("MarketingRequestData"),
                            ActionParameters.GetInt("Designer"),
                            ActionParameters.GetString("Comments"));

                        result= new ProcessActionResult
                        {
                            Status = status,
                            Message = status ? "Success" : "Error"
                        };
                        
                        returnValue = LeadManagementHelper.Serialize(result);
                        break;
                    }
                #endregion


                #region GetListingMarketingRequest
                case PageAction.GetListingMarketingRequest:
                    {
                        if (!String.IsNullOrEmpty(ActionParameters.GetString("IdListing")))
                        {
							MarketingRequest marketingrequest = ListingController.GetListingMarketingRequest(ActionParameters.GetString("IdListing"));
                            result = new ProcessActionResult { Status = (marketingrequest != null), Data = new { marketingRequest = marketingrequest } };
                            returnValue = LeadManagementHelper.Serialize(result);
                        }

                        break;
                    }
                #endregion
                #region GetShowingAgents
                case PageAction.GetShowingAgents:
                    {
                        List<AgentInfo> myagents = UserController.GetAgents();

                        List<Contact> showingAgents = ContactController.GetShowingAgents().OrderBy(C => C.Name).ToList();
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
                            PropertyWebsite propertWebsite = ListingController.GetPropertyWebsite(idListing);
                            List<KeyValuePair<int, string>> themes = UserController.GetPropertyWebsiteThemes();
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
                        ListingImpressionsReportData listingImpressions = ListingController.GetListingImpressions(ActionParameters.GetString("idlisting"), ActionParameters.GetInt("Mode"));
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
                                ListingController.GetRecommendedListings(ActionParameters.GetString("RecommendedLeadToken"));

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
                            status = ListingController.EnhanceListing(idListing, Request.UserHostAddress, ActionParameters);
                            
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
                            status = ListingDocumentController.SubmitListingDocumentForReview(id);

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
                            status = ListingDocumentController.UpdateListingDocumentPrintApprovalStatus(idAppUser, id, printApprovalStatus);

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
				var timezoneBL = Container.Resolve<ITimeZoneBL>();
				string attachment = String.Format("attachment; filename=SelectedListingsAgentInfo-{0}.csv", timezoneBL.ConvertDateTimeToString(timezoneBL.ConvertToLocalDateTime(DateTime.Now, AuthenticationManager.CurrentUser.UTCOffsetMinutes), "M/d/yyyy"));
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
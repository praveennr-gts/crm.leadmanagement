using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using Gabriels.CRM.LeadManagement;

namespace LeadManagement.Includes.ajax
{
    public class Listings : BaseAjaxPage
    {
        protected void Page_Load(object Sender, EventArgs E)
        {
            String returnValue = "";
            switch (Action)
            {
                #region GetOpenHouseListings
                case PageAction.GetOpenHouseListings:
                    {
                        returnValue = LeadManagementHelper.Serialize(curLoginUser.GetOpenHouseListings());
                        break;
                    }
                #endregion
                //ajax/listings.aspx?action=ToCSV&filters=location=&pricemin=0&pricemax=500000&keyword=&beds=2&baths=3&channel=119604&openhouse=&datasourcetype=119212
                //The list of agents for filtered listings - if listings are to be downloaded as CSV then we will need more spec. page action definitions
                #region FilteredAgents and FilteredAgentsToCSV
                case PageAction.FilteredAgentsToCSV :
                case PageAction.FilteredAgents:
                    {
                        List<CSVAgentInfo> agents = curLoginUser.GetFitleredAgents(ActionParameters.GetString("agentfilter"));
                        if (Action == PageAction.FilteredAgents)
                        {
                            returnValue = LeadManagementHelper.Serialize(agents);
                        }
                        else
                        {
                            returnValue = LeadManagementHelper.ToCsv<CSVAgentInfo>(",", agents,
                                                   new List<string> { "AdvertiserName", 
                                "AgentName", 
                                "AgentEmail1",
                                "AgentPhone1",
                                "AgentPhone2"
                            });
                        }
                       
                        break;
                    }
                #endregion
                #region ViewAll
                case PageAction.ViewAll:
                    {
                        int type = ActionParameters.GetInt("type");
                        List<Listing> mylistings = new List<Listing>();
                        if (type == 1) //active listing
                        {
                            mylistings = curLoginUser.GetFilteredListings(ActionParameters);
                            //reset comments long - we dont need them on frontend 

                            foreach (Listing listing in mylistings)
                            {
                                listing.CommentsLong = "";
                            }  
                        }
                        else if(type == 2) //offline
                        {
                            mylistings = curLoginUser.GetOfflineListings(ActionParameters);
                        }
                        else if(type==3) //pocket listings
                        {
                            mylistings = curLoginUser.GetPocketListings();
                        }

                        if (ActionParameters.GetInt("count") > 0)
                            mylistings = mylistings.Take(ActionParameters.GetInt("count")).ToList();

                        returnValue = LeadManagementHelper.Serialize(mylistings.ToArray());
                        break;
                    }
                #endregion
                #region PocketListingDetail
                case PageAction.PocketListingDetail:
                    {
                        Dictionary<string, string> source = (ActionParameters.GetInt("idlisting")>0)?curLoginUser.GetPocketListing(ActionParameters.GetInt("idlisting")).GetSource():null;
                        
                        ProcessActionResult filters = curLoginUser.ProcessAction(PageAction.GetSearchFilters, null);
                        string fileServiceUrl = curLoginUser.FileServiceUrl;

                        if (filters.Status == true)
                        {
                            var pocketListingContext = new
                            {
                                Listing = source,
                                Filters = filters.Data,
                                ServiceUrl = "http://localhost:9411"
                                //ServiceUrl = fileServiceUrl
                            };
                            returnValue = LeadManagementHelper.Serialize(pocketListingContext);
                        }
                        break;
                    }
                #endregion
                #region Detail
                case PageAction.Detail:
                    {
                        Listing listing = null;
                        if (!String.IsNullOrEmpty(ActionParameters.GetString("idlisting")))
                        {
                            if (ActionParameters.GetInt("type") == 3)
                            {
                                listing = curLoginUser.GetPocketListing(ActionParameters.GetInt("idlisting"));
                                }
                            else
                            {
                                listing = curLoginUser.GetListing(ActionParameters.GetString("idlisting"));
                            }
                            returnValue = LeadManagementHelper.Serialize(listing);
                        }
                        
                        break;
                    }
                #endregion
                #region GetSearchFilters
                case PageAction.GetSearchFilters:
                    {
                        ProcessActionResult filters = curLoginUser.ProcessAction(PageAction.GetSearchFilters, null);
                        returnValue = LeadManagementHelper.Serialize(filters);
                        break;
                    }
                #endregion
                #region GetInstructions
                case PageAction.GetInstructions:
                    {
                        Instructions instruct = curLoginUser.GetInstructions(ActionParameters.GetString("idlisting"));
                        returnValue = LeadManagementHelper.Serialize(instruct);
                        break;
                    }
                #endregion
                #region GetShowings
                case PageAction.GetShowings:
                    {
                        List<Showing> listingShowings = curLoginUser.GetShowings(ActionParameters.GetString("idlisting"));
                        returnValue = LeadManagementHelper.Serialize(listingShowings);
                        break;
                    }
                #endregion
                #region UpdateInstructions,UpdateShowing,AddShowing,DeleteShowing
                case PageAction.UpdateInstructions:
                case PageAction.UpdateShowing:
                case PageAction.AddShowing:
                case PageAction.DeleteShowing:
                case PageAction.AddPocketListing:
                case PageAction.UpdatePocketListing:
                    {
                        ProcessActionResult result = curLoginUser.ProcessAction(Action, ActionParameters);
                        returnValue = LeadManagementHelper.Serialize(result);
                        break;
                    }
                #endregion
                #region GetShowingAgents
                case PageAction.GetShowingAgents:
                    {
                        List<Contact> showingAgents = curLoginUser.GetShowingAgents();
                        returnValue =
                            LeadManagementHelper.Serialize(new ProcessActionResult
                                                               {Data = new {contacts=showingAgents}, Message = "", Status = true});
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
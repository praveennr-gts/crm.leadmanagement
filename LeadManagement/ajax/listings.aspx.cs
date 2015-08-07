using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Net;
using Gabriels.CRM.LeadCore.Exceptions;
using Gabriels.CRM.LeadCore.Utilities;
using Gabriels.CRM.LeadManagement;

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
                        List<Listing> mylistings = new List<Listing>();
                        Int64 totalListingCount = 0;
                        if (type == 1) //active listing
                        {
                            KeyValuePair<Int64, List<Listing>> listingWithCount = curLoginUser.GetFilteredListings(ActionParameters);
                            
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
                            mylistings = curLoginUser.GetExpiredListings(ActionParameters);
                            
                        }
                        else if(type==3) //pocket listings
                        {
                            mylistings = curLoginUser.GetPocketListings();
                            totalListingCount = mylistings.Count;
                        }
                        else if(type==4)
                        {
                            KeyValuePair<Int64, List<Listing>> offlinelistingsResult = curLoginUser.GetOfflineListings();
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
                            KeyValuePair<Int64, List<Listing>> listingWithCount = curLoginUser.GetFilteredListings(ActionParameters, true);
                            
                            mylistings = listingWithCount.Value;
                            totalListingCount = listingWithCount.Key;
                            //reset comments long - we dont need them on frontend 

                            foreach (Listing listing in mylistings)
                            {
                                listing.CommentsLong = "";
                            }  
                        }
                        /*else if(type == 2) //expired listings
                        {
                            mylistings = curLoginUser.GetExpiredListings(ActionParameters);
                            
                        }
                        else if(type==3) //pocket listings
                        {
                            mylistings = curLoginUser.GetPocketListings();
                            totalListingCount = mylistings.Count;
                        }*/

                        if (ActionParameters.GetInt("count") > 0)
                            mylistings = mylistings.Take(ActionParameters.GetInt("count")).ToList();

                        result = new ProcessActionResult { Status = true, Data = new { totalListingCount = totalListingCount, listings = mylistings.ToArray() } };
                        returnValue = LeadManagementHelper.Serialize(result);
                        break;
                    }
                #endregion
                    
                #region PocketListingDetail
                case PageAction.PocketListingDetail:
                    {
                        Dictionary<string, string> source = (ActionParameters.GetInt("idlisting")>0)?curLoginUser.GetPocketListing(ActionParameters.GetInt("idlisting")).GetSource():null;
                        
                        //ProcessActionResult filters = curLoginUser.ProcessAction(PageAction.GetSearchFilters, null);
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
                                                            ServiceUrl = fileServiceUrl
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
                #region Detail
                case PageAction.Detail:
                    {
                        if (!String.IsNullOrEmpty(ActionParameters.GetString("idlisting"))){
                            int type = ActionParameters.GetInt("type");
                            Listing listing;
                            if(type==3)
                            {
                                listing = curLoginUser.GetPocketListing(ActionParameters.GetInt("idlisting"));
                            }else if(type==4)
                            {
                                listing = curLoginUser.GetOfflineListing(ActionParameters.GetString("idlisting"));
                            }else
                            {
                                listing = curLoginUser.GetListing(ActionParameters.GetString("idlisting"));
                            }


                            listing.ContactListingAgentInfo =  curLoginUser.GetContactListingAgentInfo(listing.IdAgents);
                            result = new ProcessActionResult {Status = (listing != null), Data = new {listing=listing}};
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
                #region UpdateInstructions,UpdateShowing,AddShowing,DeleteShowing
                case PageAction.UpdateInstructions:
                case PageAction.UpdateShowing:
                case PageAction.AddShowing:
                case PageAction.DeleteShowing:
                case PageAction.AddPocketListing:
                case PageAction.UpdatePocketListing:
                    {
                        result = curLoginUser.ProcessAction(Action, ActionParameters);
                        returnValue = LeadManagementHelper.Serialize(result);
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
                        if (!String.IsNullOrEmpty(ActionParameters.GetString("idlisting")))
                        {
                            PropertyWebsite propertWebsite = curLoginUser.GetPropertyWebsite(ActionParameters.GetString("idlisting"));
                            
                            returnValue =
                            LeadManagementHelper.Serialize(new ProcessActionResult { Data = new { propertyWebsite = propertWebsite }, Message = "", Status = (propertWebsite.ProcessStatus != -1) });
                        }
                        
                        break;
                    }
                
                case PageAction.CreatePropertyWebsite:
                    {
                        string idListing = ActionParameters.GetString("idlisting");
                        int processStatus = ActionParameters.GetInt("ProcessStatus");
                        
                        if (!String.IsNullOrEmpty(idListing))
                        {
                            int idPropertyWebsite = ActionParameters.GetInt("IdPropertyWebsite") > 0 ? 
                                ActionParameters.GetInt("IdPropertyWebsite") : 
                                curLoginUser.CreatePropertyWebsite(idListing);
                            //IdPropertyWebsite

                            if (idPropertyWebsite > 0)
                            {
                                //create webrequest http://172.20.5.50:13000/GeneratePropertyWebsite?IdListing=[IdListing]&recreate=1
                                //TODO: get the url base on a client
                                string propertyWebsiteUrl = "http://172.20.5.50:13001/GeneratePropertyWebsite?IdListing=";//curLoginUser.PropertyWebsiteURL;
                                string url = propertyWebsiteUrl + idListing;
                                if(!string.IsNullOrEmpty(propertyWebsiteUrl))
                                {
                                   if(processStatus==1) //already exists and no error status allow recreate...
                                   {
                                       url += "&recreate=1";
                                   }
                                   HttpWebRequest httpWReq = (HttpWebRequest)WebRequest.Create(url);
                                   httpWReq.Method = "GET";
                                   try
                                   {

                                       HttpWebResponse response = (HttpWebResponse)httpWReq.GetResponse();
                                       Stream streamTxt = response.GetResponseStream();

                                       if (streamTxt != null)
                                       {
                                           string responseString = new StreamReader(streamTxt).ReadToEnd();
                                           GenerateWebsiteStatusResponse obj = (GenerateWebsiteStatusResponse)LeadManagementHelper.Deserialize(responseString, typeof(GenerateWebsiteStatusResponse));
                                           if (!obj.Equals(default(GenerateWebsiteStatusResponse)))
                                           {
                                               bool dbStatus = curLoginUser.UpdatePropertyWebsite(idPropertyWebsite, obj.Status ? 1 : -1, responseString, obj.WebsiteUrl, obj.Username, obj.Password);
                                               returnValue = LeadManagementHelper.Serialize(obj.Status ? new ProcessActionResult { Data = new { propertyWebsite = curLoginUser.GetPropertyWebsite(idListing) }, Message = "", Status = true } :
                                                   new ProcessActionResult { Data = new { propertyWebsite = new PropertyWebsite(-1) }, Message = obj.Message + "[" + obj.TimeStamp + "]", Status = false });
                                           }
                                       }

                                   }
                                   catch (Exception ex)
                                   {
                                       ExceptionLogger.LogException(new CRMException(String.Format("CRM GetHTTPResponse to generate PropertyWebsite  IdListing[ {0} ] Error ", idListing), ex));
                                       returnValue =
                                       LeadManagementHelper.Serialize(new ProcessActionResult { Data = new { propertyWebsite = new PropertyWebsite(-1) }, Message = "Service Error Setting Up Website", Status = false });
                                   }
                               }
                               else
                               {
                                   returnValue =
                                   LeadManagementHelper.Serialize(new ProcessActionResult { Data = new { propertyWebsite = new PropertyWebsite(-1) }, Message = "Error retriving Property Website api url ", Status = false });
                               }
                                

                            }
                            else
                            {
                                returnValue =
                                   LeadManagementHelper.Serialize(new ProcessActionResult { Data = new { propertyWebsite = new PropertyWebsite(-1) }, Message = "Service Error Setting Up Website", Status = false });
                            }
                        }
                        else
                        returnValue =
                                   LeadManagementHelper.Serialize(new ProcessActionResult { Data = new { propertyWebsite = new PropertyWebsite(-1) }, Message = "IdListing is expected", Status = false });
                   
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
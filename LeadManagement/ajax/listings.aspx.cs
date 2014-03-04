using System;
using System.Collections.Generic;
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
                case PageAction.ViewAll:
                    {
                        List<Listing> mylistings = curLoginUser.GetListings();
                        //reset comments long - we dont need them on frontend 
                       
                        foreach(Listing listing in mylistings )
                        {
                            listing.CommentsLong = "";
                        }
                        returnValue = LeadManagementHelper.Serialize(mylistings.ToArray());
                        break;
                    }
                    case PageAction.ViewFiltered:
                    {
                        List<Listing> mylistings = curLoginUser.GetFilteredListings(ActionParameters);
                        //reset comments long - we dont need them on frontend 

                        foreach (Listing listing in mylistings)
                        {
                            listing.CommentsLong = "";
                        }
                        returnValue = LeadManagementHelper.Serialize(mylistings.ToArray());
                        break;
                    }
                case PageAction.Detail:
                    {
                        Listing listing = curLoginUser.GetListing(ActionParameters.idlisting);
                        returnValue = LeadManagementHelper.Serialize(listing);
                        break;
                    }
                case PageAction.GetSearchFilters:
                    {
                        ProcessActionResult filters = curLoginUser.ProcessAction(PageAction.GetSearchFilters, null);
                        returnValue = LeadManagementHelper.Serialize(filters);
                        break;
                    }

            }
            if (!Response.IsClientConnected) return;
            returnValue = returnValue.Trim();
            Response.Write(returnValue);
        }
    }
}
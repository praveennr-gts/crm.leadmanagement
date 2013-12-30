using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Gabriels.CRM.LeadManagement;

namespace LeadManagement.Includes.ajax
{
    public class Listings : BaseAjaxPage
    {
        protected void Page_Load(object Sender, EventArgs E)
        {
            String returnValue = "";

            //the listings ajax page will return serialized listing or listings object for current logged user(agent or broker)
            if (HttpContext.Current.Request["id"] != null)
            {
                Listing listing = ListingController.GetListing(Convert.ToString(HttpContext.Current.Request["id"]), curLoginUser.WebsiteUrl);
                List<Listing> activeListings = curLoginUser.GetListings();
                if (!activeListings.Contains(listing))
                {
                    Context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                    Context.Response.ContentType = "text/plain";
                    Context.Response.Write("Unauthorized listing");
                    Context.Response.End();
                }
                returnValue = LeadManagementHelper.Serialize(listing);

            }
            else
            {
                List<Listing> activeListings = curLoginUser.GetListings();
                returnValue = LeadManagementHelper.Serialize(activeListings.ToArray());
            }
            if (Response.IsClientConnected)
            {

                returnValue = returnValue.Trim();
                Response.Write(returnValue);
            }
        }
    }
}
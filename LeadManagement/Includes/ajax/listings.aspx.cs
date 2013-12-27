using System;
using System.Collections.Generic;
using System.Linq;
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
            
            List<Listing> activeListings = curLoginUser.GetListings();
            returnValue = LeadManagementHelper.Serialize(activeListings.ToArray());
          
            if (Response.IsClientConnected)
            {
                returnValue = returnValue.Trim();
                Response.Write(returnValue);
            }
        }
    }
}
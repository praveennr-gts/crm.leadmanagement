using System;
using System.Collections.Generic;
using System.Web.Script.Serialization;
using Gabriels.CRM.LeadManagement;

namespace LeadManagement.Billing.ajax
{
    public  class Billing : System.Web.UI.Page
    {
        protected void Page_Load(object Sender, EventArgs E)
        {
            
            bool success = false;
            List<BillingItem> items = (List<BillingItem>)new JavaScriptSerializer().Deserialize(Request["params"], typeof(List<BillingItem>));
            ProcessActionResult result = new ProcessActionResult() { Status = BillingController.AppendBillingItems(items) };
            
            //we will return serialized result 

            if (!Response.IsClientConnected) return;
            string returnValue = LeadManagementHelper.Serialize(result);
            returnValue = returnValue.Trim();
            Response.Write(returnValue);
        }
    }

    
}
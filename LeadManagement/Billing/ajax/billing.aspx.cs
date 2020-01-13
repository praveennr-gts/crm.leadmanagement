using Gabriels.CRM.LeadManagement;
using System;
using System.Collections.Generic;
using System.Web.Script.Serialization;

namespace LeadManagement.Billing.ajax
{
    public class Billing : System.Web.UI.Page
    {
        protected void Page_Load(object Sender, EventArgs E)
        {
            var items = (List<BillingItem>) new JavaScriptSerializer().Deserialize(
                Request["params"], typeof(List<BillingItem>));
            var result = new ProcessActionResult() {Status = BillingController.AppendBillingItems(items)};

            //we will return serialized result 

            if (!Response.IsClientConnected)
            {
                return;
            }

            var returnValue = LeadManagementHelper.Serialize(result);
            returnValue = returnValue.Trim();
            Response.Write(returnValue);
        }
    }
}
using System;
using System.Collections.Generic;
using System.Net;
using Gabriels.CRM.LeadManagement;

namespace LeadManagement.Includes.ajax
{

    public class PrintOrders : BaseAjaxPage
    {

        protected void Page_Load(object Sender, EventArgs E)
        {
            String returnValue = "";
            bool result = false;
            switch (Action)
            {
                case PageAction.ViewAll:
                    {
                        List<PrintOrder> printOrders = PrintController.GetPrintOrders();
                        ProcessActionResult orders = new ProcessActionResult {Status=true, Message="", Data = new {printOrders = printOrders}};
                        returnValue = LeadManagementHelper.Serialize(orders);
                        break;
                    }
                case PageAction.UpdatePrintOrderStatus:
                    {
                        returnValue = LeadManagementHelper.Serialize(curLoginUser.ProcessAction(PageAction.UpdatePrintOrderStatus, ActionParameters));
                        break;
                    }

            }

            if (!Response.IsClientConnected) return;
            returnValue = returnValue.Trim();
            Response.Write(returnValue);

        }
    }
}
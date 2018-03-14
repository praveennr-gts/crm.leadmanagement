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
            bool status = false;
            switch (Action)
            {
                case PageAction.ViewAll:
                    {
                        List<PrintOrder> printOrders = PrintController.GetPrintOrders();
                        ProcessActionResult orders = new ProcessActionResult {Status=true, Message="", Data = new {printOrders = printOrders}};
                        returnValue = LeadManagementHelper.Serialize(orders);
                        break;
                    }
                
                #region UpdatePrintOrderStatus

                case PageAction.UpdatePrintOrderStatus:
                    {
                        status = PrintController.UpdatePrintOrderStatus(ActionParameters.GetInt("IdPrintOrder"));
                        ProcessActionResult result =  new ProcessActionResult
                        {
                            Status = status,
                            Message = status ? "Print order was resent" : "Error resending print order"
                        };
                        returnValue = LeadManagementHelper.Serialize(result);
                        break;
                    }

                    #endregion

            }

            if (!Response.IsClientConnected) return;
            returnValue = returnValue.Trim();
            Response.Write(returnValue);

        }
    }
}
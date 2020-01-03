using Gabriels.CRM.LeadManagement;
using System;

namespace LeadManagement.Includes.ajax
{
    public class PrintOrders : BaseAjaxPage
    {
        protected void Page_Load(object Sender, EventArgs E)
        {
            var returnValue = string.Empty;
            switch (Action)
            {
                case PageAction.ViewAll:
                {
                    var printOrders = PrintController.GetPrintOrders();
                    var orders = new ProcessActionResult
                    {
                        Status = true, Message = string.Empty, Data = new {printOrders}
                    };
                    returnValue = LeadManagementHelper.Serialize(orders);
                    break;
                }

                case PageAction.UpdatePrintOrderStatus:
                {
                    var status = PrintController.UpdatePrintOrderStatus(ActionParameters.GetInt("IdPrintOrder"));
                    var result = new ProcessActionResult
                    {
                        Status = status,
                        Message = status ? "Print order was resent" : "Error resending print order"
                    };
                    returnValue = LeadManagementHelper.Serialize(result);
                    break;
                }
            }

            if (!Response.IsClientConnected)
            {
                return;
            }

            returnValue = returnValue.Trim();
            Response.Write(returnValue);
        }
    }
}
using Gabriels.CRM.LeadManagement;
using System;
using System.Net;

namespace LeadManagement.ajax
{
    public class Widget : BaseAjaxPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            var returnValue = string.Empty;
            ProcessActionResult actionResult;
            switch (Action)
            {
                case PageAction.ViewAll:
                {
                    var widgets = CustomWidgetController.GetCustomWidgetConfigurations();
                    actionResult = new ProcessActionResult
                    {
                        Status = true,
                        Data = new
                        {
                            widgets = widgets?.ToArray(),
                            ServiceUrl = LeadManagementHelper.FileServiceUrl
                        }
                    };
                    returnValue = LeadManagementHelper.Serialize(actionResult);
                    break;
                }

                case PageAction.Detail:
                {
                    if (ActionParameters.GetInt("IdCustomWidgetTemplate") == 0)
                    {
                        HandleError((int) HttpStatusCode.InternalServerError, "Invalid parameters");
                        break;
                    }

                    var widget = CustomWidgetController.GetCustomWidgetByIdWidgetTemplate(
                        ActionParameters.GetInt("IdCustomWidgetTemplate"));

                    actionResult = new ProcessActionResult
                    {
                        Status = (widget != null), Data = new {widget = widget}
                    };
                    returnValue = LeadManagementHelper.Serialize(actionResult);
                    break;
                }

                case PageAction.UpdateWidget:
                {
                    if (ActionParameters.GetInt("IdCustomWidget") == 0)
                    {
                        HandleError((int) HttpStatusCode.InternalServerError, "Invalid parameters");
                        break;
                    }

                    var status = CustomWidgetController.UpdateCustomWidgetbyId(
                        ActionParameters.GetInt("IdCustomWidget"),
                        ActionParameters.GetString("WidgetConfiguration"));

                    actionResult = new ProcessActionResult
                    {
                        Status = status,
                        Message = status ? string.Empty : "Success updating widget configuration",
                        Data = null
                    };
                    returnValue = LeadManagementHelper.Serialize(actionResult);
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